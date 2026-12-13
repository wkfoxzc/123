using UnityEngine;

/// <summary>Thớt: thái nguyên liệu.</summary>
public class ChopStation : StationBase
{
    public override float InteractRange => 2.2f;

    public override string Prompt(PlayerController p)
    {
        if (p.Carried == null || p.Carried.Burnt) return null;
        return "[E] Thái " + p.Carried.DisplayName;
    }

    public override void Interact(PlayerController p)
    {
        if (p.Carried == null) return;

        if (p.Carried.Apply(StepKind.Chop))
        {
            Say("Đã thái " + RecipeBook.IngredientName(p.Carried.Ingredient));
            if (fxView != null)
            {
                fxView.sprite = Art.Get("fx_spark");
                fxView.enabled = true;
                StartCoroutine(HideFxSoon());
            }
        }
        else Say("Món này không cần thái");
    }

    System.Collections.IEnumerator HideFxSoon()
    {
        yield return new WaitForSeconds(0.35f);
        if (fxView != null) fxView.enabled = false;
    }
}
