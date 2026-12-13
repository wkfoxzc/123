using UnityEngine;

/// <summary>
/// Thùng rác: vứt món đang cầm (đồ cháy, nguyên liệu thừa, đĩa hỏng).
/// Đặt ngay giữa khu bếp để chạy tới vứt là tiện nhất.
/// </summary>
public class TrashStation : StationBase
{
    public override float InteractRange => 2.4f;

    public override string Prompt(PlayerController p)
    {
        if (p.Carried == null) return null;
        return p.Carried.Burnt ? "[E] Vứt đồ cháy" : "[E] Vứt " + p.Carried.DisplayName;
    }

    public override void Interact(PlayerController p)
    {
        if (p.Carried == null) return;

        string name = p.Carried.DisplayName;
        p.Carried = null;
        Say("Đã vứt " + name.ToLower());
    }
}
