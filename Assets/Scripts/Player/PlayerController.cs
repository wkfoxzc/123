using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>Đầu bếp: di chuyển WASD, mang 1 món, bấm E để tương tác.</summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController I;

    public float speed = 4.4f;
    public SpriteRenderer body;

    public Item Carried { get; set; }

    Rigidbody2D rb;
    SpriteRenderer carryRenderer;
    CharacterAnimator anim;
    Vector2 move;
    bool interactPressed;
    Interactable nearby;

    void Awake()
    {
        I = this;
        rb = GetComponent<Rigidbody2D>();
        if (body == null) body = GetComponentInChildren<SpriteRenderer>();

        anim = GetComponent<CharacterAnimator>();
        if (anim == null) anim = gameObject.AddComponent<CharacterAnimator>();
        anim.target = body;
        anim.Play(CharacterAnimator.LoadFrames("chef_idle"), CharacterAnimator.LoadFrames("chef_walk"));

        var anchor = new GameObject("CarryItem");
        anchor.transform.SetParent(transform, false);
        anchor.transform.localPosition = new Vector3(0f, 1.16f, 0f);
        carryRenderer = anchor.AddComponent<SpriteRenderer>();
        carryRenderer.sortingLayerName = "Default";
        carryRenderer.sortingOrder = 6;
    }

    void Update()
    {
        ReadInput();
        UpdateVisual();
        UpdateInteract();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = move * speed;
    }

    void ReadInput()
    {
        Vector2 v = Vector2.zero;
        interactPressed = false;

#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) v.x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) v.x += 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) v.y += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) v.y -= 1f;
            interactPressed = kb.eKey.wasPressedThisFrame;
        }
#else
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) v.x -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) v.x += 1f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v.y += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v.y -= 1f;
        interactPressed = Input.GetKeyDown(KeyCode.E);
#endif

        move = v.sqrMagnitude > 0.01f ? v.normalized : Vector2.zero;
    }

    void UpdateVisual()
    {
        if (body != null)
        {
            if (Mathf.Abs(move.x) > 0.1f) body.flipX = move.x < 0f;

            if (anim != null) anim.SetMoving(move.sqrMagnitude > 0.01f);
        }

        if (carryRenderer != null)
        {
            if (Carried == null)
            {
                carryRenderer.sprite = null;
                carryRenderer.enabled = false;
            }
            else
            {
                carryRenderer.enabled = true;
                carryRenderer.sprite = Art.Get(Carried.SpriteName);
            }
        }
    }

    void UpdateInteract()
    {
        nearby = null;
        float best = float.MaxValue;

        for (int i = 0; i < Interactable.All.Count; i++)
        {
            var it = Interactable.All[i];
            if (it == null) continue;

            float d = Vector2.Distance(transform.position, it.transform.position);
            if (d > it.InteractRange || d >= best) continue;
            if (string.IsNullOrEmpty(it.Prompt(this))) continue;

            best = d;
            nearby = it;
        }

        if (Hud.I != null)
            Hud.I.SetPrompt(nearby != null ? nearby.Prompt(this) : null);

        if (nearby != null && interactPressed)
            nearby.Interact(this);
    }
}
