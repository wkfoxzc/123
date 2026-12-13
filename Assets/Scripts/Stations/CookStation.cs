using UnityEngine;

/// <summary>Bếp nấu: chảo / nồi / lò. Nấu chín rồi để lâu sẽ cháy.</summary>
public class CookStation : StationBase
{
    public StepKind kind = StepKind.Pan;
    public string stationName = "Bếp";
    public float cookTime = 4f;
    public float burnGrace = 7f;

    Item item;
    float timer;
    int state; // 0 trống | 1 đang nấu | 2 chín | 3 cháy

    void Start()
    {
        BuildViews(0.55f, 1.5f);
    }

    void Update()
    {
        if (item == null) return;

        if (state == 1)
        {
            timer += Time.deltaTime;
            if (timer >= cookTime)
            {
                state = 2;
                Say(item.DisplayName + " đã chín!");
            }
        }
        else if (state == 2)
        {
            timer += Time.deltaTime;
            if (timer >= cookTime + burnGrace)
            {
                state = 3;
                item.Burnt = true;
                Say("Cháy rồi! Lấy ra và vứt đi");
            }
        }

        UpdateVisual();
    }

    public override string Prompt(PlayerController p)
    {
        if (item == null)
        {
            if (p.Carried == null || p.Carried.Burnt) return null;
            return "[E] Cho vào " + stationName;
        }

        if (state == 2) return "[E] Lấy " + item.DisplayName;
        if (state == 3) return "[E] Lấy đồ cháy";
        return null;
    }

    public override void Interact(PlayerController p)
    {
        if (item == null)
        {
            if (p.Carried == null) return;

            if (p.Carried.Apply(kind))
            {
                item = p.Carried;
                p.Carried = null;
                timer = 0f;
                state = 1;
                UpdateVisual();
            }
            else Say("Không cho được món này vào " + stationName);

            return;
        }

        if (state >= 2 && p.Carried == null)
        {
            p.Carried = item;
            item = null;
            state = 0;
            timer = 0f;
            UpdateVisual();
        }
    }

    void UpdateVisual()
    {
        if (itemView == null) return;

        ShowItem(item);
        barBg.enabled = barFill.enabled = false;

        if (item == null || state == 3)
        {
            SetBar(0f);
            if (fxView != null) fxView.enabled = state == 3;
        }
        else if (state == 1)
        {
            SetBar(timer / cookTime);
            if (fxView != null)
            {
                fxView.sprite = Art.Get("fx_flame");
                fxView.enabled = true;
                float s = 0.85f + Mathf.Sin(Time.time * 18f) * 0.15f;
                fxView.transform.localScale = new Vector3(s, s, 1f);
            }
        }
        else
        {
            SetBar(1f);
            if (fxView != null) fxView.enabled = false;
        }
    }
}
