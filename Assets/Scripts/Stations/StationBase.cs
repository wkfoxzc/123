using UnityEngine;

/// <summary>Trạm cơ bản: tự tạo các view (món đang để, thanh tiến trình, lửa).</summary>
public abstract class StationBase : Interactable
{
    public SpriteRenderer body;

    protected SpriteRenderer itemView;
    protected SpriteRenderer barBg;
    protected SpriteRenderer barFill;
    protected SpriteRenderer fxView;

    SpriteRenderer NewRenderer(string name, Vector3 localPos, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = localPos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingLayerName = "Default";
        sr.sortingOrder = order;
        return sr;
    }

    protected float barWidth = 1.6f;
    protected float barHeight = 1.5f;

    protected void BuildViews(float itemY, float barY)
    {
        if (itemView != null) return;

        itemView = NewRenderer("ItemView", new Vector3(0f, itemY, 0f), 9);
        itemView.enabled = false;

        barBg = NewRenderer("BarBg", new Vector3(0f, barY, 0f), 20);
        barBg.sprite = Art.Get("ui_bar_bg");
        barBg.enabled = false;
        barBg.transform.localScale = new Vector3(barWidth, barHeight, 1f);

        barFill = NewRenderer("BarFill", new Vector3(-barWidth * 0.5f, barY, 0f), 21);
        barFill.sprite = Art.Get("ui_bar_fill");
        barFill.enabled = false;

        fxView = NewRenderer("Fx", new Vector3(0f, itemY - 0.35f, 0f), 8);
        fxView.sprite = Art.Get("fx_flame");
        fxView.enabled = false;
    }

    protected void SetBar(float progress)
    {
        if (barFill == null) return;
        bool show = progress > 0.001f;
        barBg.enabled = show;
        barFill.enabled = show;
        barFill.transform.localScale = new Vector3(Mathf.Clamp01(progress) * barWidth, barHeight, 1f);
    }

    protected void ShowItem(Item item)
    {
        if (itemView == null) return;
        itemView.enabled = item != null;
        itemView.sprite = item != null ? Art.Get(item.SpriteName) : null;
    }
}
