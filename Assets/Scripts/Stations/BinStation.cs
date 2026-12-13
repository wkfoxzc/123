using UnityEngine;

/// <summary>Thùng nguyên liệu: lấy nguyên liệu, hoặc vứt đồ cháy.</summary>
public class BinStation : StationBase
{
    public Ingredient ingredient;
    public override float InteractRange => 2.4f;

    public override string Prompt(PlayerController p)
    {
        if (p.Carried == null) return "[E] Lấy " + RecipeBook.IngredientName(ingredient);
        if (p.Carried.Burnt) return "[E] Vứt đồ cháy";
        return null;
    }

    public override void Interact(PlayerController p)
    {
        if (p.Carried == null)
        {
            p.Carried = new Item(ingredient);
        }
        else if (p.Carried.Burnt)
        {
            p.Carried = null;
            Say("Đã vứt đồ cháy");
        }
    }
}
