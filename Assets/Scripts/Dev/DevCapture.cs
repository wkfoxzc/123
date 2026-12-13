using System.Collections;
using System.IO;
using UnityEngine;

/// <summary>
/// Công cụ dev: tự chơi thử 1 vòng (lấy nguyên liệu → nấu → bày → đặt quầy),
/// chụp ảnh từng bước vào thư mục Captures/. F12 = chụp ảnh bất kỳ lúc nào.
/// </summary>
public class DevCapture : MonoBehaviour
{
    public bool autoStart = true;
    public bool autoTest = true;
    public bool autoCookFirstOrder = true;

    static readonly string ShotDir = Path.Combine(Application.dataPath, "../Captures");

    PlayerController player;
    int shotIndex;

    void Awake()
    {
        Directory.CreateDirectory(ShotDir);
        player = FindAnyObjectByType<PlayerController>();
    }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(1.0f);
        yield return Shot("title");

        if (autoStart && GameManager.I != null && GameManager.I.State == GameState.Title)
            GameManager.I.BeginDay(1);

        yield return new WaitForSeconds(0.6f);
        yield return Shot("day_start");

        if (autoTest)
        {
            StartCoroutine(AutoTest());
            StartCoroutine(PeriodicShots());
        }
    }

    void Update()
    {
        bool shot = false;
#if ENABLE_INPUT_SYSTEM
        shot = UnityEngine.InputSystem.Keyboard.current != null &&
               UnityEngine.InputSystem.Keyboard.current.f12Key.wasPressedThisFrame;
#else
        shot = Input.GetKeyDown(KeyCode.F12);
#endif
        if (shot)
            StartCoroutine(Shot("manual"));
    }

    IEnumerator PeriodicShots()
    {
        while (true)
        {
            yield return new WaitForSeconds(6f);
            yield return Shot("tick");
        }
    }

    IEnumerator AutoTest()
    {
        // đợi khách đầu tiên gọi món
        float t = 0f;
        while (t < 25f && (GameManager.I == null || GameManager.I.Orders.Count == 0))
        {
            t += Time.deltaTime;
            yield return null;
        }

        yield return Shot("customer_arrived");

        if (GameManager.I == null || GameManager.I.Orders.Count == 0)
        {
            Debug.LogWarning("[DevCapture] Không có đơn nào để test.");
            yield break;
        }

        if (!autoCookFirstOrder) yield break;

        var order = GameManager.I.Orders[0];
        var recipe = order.Recipe;
        Debug.Log("[DevCapture] Auto cook: " + recipe.dishName);

        // 1) lấy nguyên liệu
        yield return MoveTo(BinPos(recipe.ingredient));
        InteractNearest();
        yield return new WaitForSeconds(0.3f);
        yield return Shot("take_" + recipe.ingredient);

        // 2) từng bước chế biến
        foreach (var step in recipe.steps)
        {
            yield return MoveTo(StationPos(step));
            InteractNearest();
            yield return new WaitForSeconds(0.25f);

            if (step == StepKind.Pan || step == StepKind.Pot || step == StepKind.Oven)
            {
                yield return Shot("cooking_" + step);
                yield return new WaitForSeconds(CookTime(step) + 0.6f);
                InteractNearest(); // lấy món đã chín
                yield return new WaitForSeconds(0.25f);
            }
        }

        yield return Shot("plated");

        // 3) bày ra quầy đúng ô khách đang chờ (ô trống đầu tiên)
        var slot = FreeSlot();
        if (slot != null)
        {
            yield return MoveTo(new Vector2(slot.transform.position.x, 15.4f));
            InteractNearest();
            yield return new WaitForSeconds(0.3f);
            yield return Shot("served");

            // 4) đợi khách ra lấy + ăn + trả tiền
            yield return new WaitForSeconds(14f);
            yield return Shot("after_meal");

            // 5) kết thúc ngày để xem màn tổng kết
            yield return new WaitForSeconds(1f);
            GameManager.I.EndDay();
            yield return new WaitForSeconds(0.6f);
            yield return Shot("day_over");
        }
    }

    // ------------------------------------------------------------
    IEnumerator Shot(string label)
    {
        yield return new WaitForEndOfFrame();

        if (player != null)
        {
            var b = player.GetComponentInChildren<SpriteRenderer>();
            Debug.Log("[DevCapture] shot " + label + " player=" + player.transform.position
                + " visible=" + (b != null && b.enabled && b.sprite != null)
                + " sprite=" + (b != null && b.sprite != null ? b.sprite.name : "NULL")
                + " order=" + (b != null ? b.sortingOrder.ToString() : "-"));
        }

        var tex = ScreenCapture.CaptureScreenshotAsTexture();
        shotIndex++;
        var name = string.Format("{0:00}_{1}.png", shotIndex, label);
        File.WriteAllBytes(Path.Combine(ShotDir, name), tex.EncodeToPNG());
        Destroy(tex);
        Debug.Log("[DevCapture] " + name);
    }

    IEnumerator MoveTo(Vector2 target)
    {
        if (player == null) yield break;

        var rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.position = target;
        }
        player.transform.position = new Vector3(target.x, target.y, 0f);

        yield return new WaitForSeconds(0.25f);
    }

    void InteractNearest()
    {
        Interactable best = null;
        float bd = float.MaxValue;

        foreach (var it in Interactable.All)
        {
            if (it == null) continue;
            float d = Vector2.Distance(player.transform.position, it.transform.position);
            if (d > it.InteractRange || d >= bd) continue;
            if (string.IsNullOrEmpty(it.Prompt(player))) continue;
            bd = d;
            best = it;
        }

        if (best != null)
        {
            Debug.Log("[DevCapture] Interact: " + best.name + " (" + best.Prompt(player) + ")");
            best.Interact(player);
        }
        else
        {
            Debug.LogWarning("[DevCapture] Không có gì để tương tác tại " + player.transform.position);
        }
    }

    static Vector2 BinPos(Ingredient ing)
    {
        // hàng sau (sát tường): Thịt (7.5) · Nấm (10.5) — đứng phía trước ở y 18.2
        // hàng trước (trên thảm): Bánh mì (7.5) · Táo (10.5) — đứng ở y 15.4
        switch (ing)
        {
            case Ingredient.Meat: return new Vector2(7.5f, 18.2f);
            case Ingredient.Mushroom: return new Vector2(10.5f, 18.2f);
            case Ingredient.Bread: return new Vector2(7.5f, 15.4f);
            default: return new Vector2(10.5f, 15.4f);
        }
    }

    static Vector2 StationPos(StepKind step)
    {
        switch (step)
        {
            case StepKind.Chop: return new Vector2(17.5f, 17.8f);
            case StepKind.Pan: return new Vector2(20.5f, 17.8f);
            case StepKind.Pot: return new Vector2(23.5f, 17.8f);
            case StepKind.Oven: return new Vector2(26.5f, 17.8f);
            default: return new Vector2(29.5f, 17.8f);
        }
    }

    static float CookTime(StepKind step)
    {
        switch (step)
        {
            case StepKind.Pan: return 4.5f;
            case StepKind.Pot: return 6f;
            case StepKind.Oven: return 5f;
            default: return 0f;
        }
    }

    static ServiceSlot FreeSlot()
    {
        foreach (var s in ServiceSlot.Slots)
            if (s != null && s.Dish == null) return s;
        return null;
    }
}
