using System.Collections.Generic;
using UnityEngine;

/// <summary>Ô phục vụ trên quầy — khách tự tới lấy món.</summary>
public class ServiceSlot : StationBase
{
    public static readonly List<ServiceSlot> Slots = new List<ServiceSlot>();

    public Item Dish { get; private set; }
    public Transform CustomerPoint;
    public int Index;
    public string Label;

    public override float InteractRange => 2.7f;

    protected override void OnEnable()
    {
        base.OnEnable();
        if (!Slots.Contains(this)) Slots.Add(this);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        Slots.Remove(this);
    }

    void Start()
    {
        BuildViews(0.12f, 0.95f);
        ShowItem(null);
        SetBar(0f);
    }

    public override string Prompt(PlayerController p)
    {
        if (Dish == null)
        {
            if (p.Carried == null || !p.Carried.IsComplete) return null;
            return "[E] Đặt " + p.Carried.DisplayName + " lên " + Label;
        }

        if (p.Carried == null) return "[E] Lấy lại " + Dish.DisplayName;
        return null;
    }

    public override void Interact(PlayerController p)
    {
        if (Dish == null)
        {
            if (p.Carried == null || !p.Carried.IsComplete) return;
            Dish = p.Carried;
            p.Carried = null;
            ShowItem(Dish);
            Say("Đã đặt " + Dish.DisplayName + " lên quầy");
        }
        else if (p.Carried == null)
        {
            p.Carried = Dish;
            Dish = null;
            ShowItem(null);
        }
    }

    /// <summary>Khách lấy món (nếu khớp đơn).</summary>
    public Item TakeDish()
    {
        var d = Dish;
        Dish = null;
        ShowItem(null);
        return d;
    }

    void Update()
    {
        if (barFill != null) barFill.enabled = false;
        if (barBg != null) barBg.enabled = false;
    }
}
