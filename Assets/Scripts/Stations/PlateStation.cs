using UnityEngine;

/// <summary>Bàn bày món: biến món đã chín thành đĩa hoàn chỉnh.</summary>
public class PlateStation : StationBase
{
    public override float InteractRange => 2.2f;

    public override string Prompt(PlayerController p)
    {
        if (p.Carried == null || p.Carried.Burnt) return null;
        return "[E] Bày món";
    }

    public override void Interact(PlayerController p)
    {
        if (p.Carried == null) return;

        if (p.Carried.Apply(StepKind.Plate))
            Say("Đã bày " + p.Carried.DisplayName);
        else
            Say("Món này chưa chín hoặc không cần bày");
    }
}
