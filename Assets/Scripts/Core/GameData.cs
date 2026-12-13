using System;
using System.Collections.Generic;

/// <summary>Nguyên liệu thô lấy từ thùng.</summary>
public enum Ingredient { Meat = 0, Mushroom = 1, Bread = 2, Apple = 3 }

/// <summary>Các bước chế biến (tương ứng với trạm trong bếp).</summary>
public enum StepKind { Chop = 0, Pan = 1, Pot = 2, Oven = 3, Plate = 4 }

/// <summary>Một công thức: nguyên liệu + chuỗi bước chế biến -> món ăn.</summary>
[Serializable]
public class Recipe
{
    public string id;
    public string dishName;
    public Ingredient ingredient;
    public StepKind[] steps;
    public int price;

    public string DishSprite => "dish_" + id;

    public string StepHint
    {
        get
        {
            var parts = new List<string>();
            foreach (var s in steps) parts.Add(StepName(s));
            return string.Join(" → ", parts);
        }
    }

    public static string StepName(StepKind s)
    {
        switch (s)
        {
            case StepKind.Chop: return "thớt";
            case StepKind.Pan: return "chảo";
            case StepKind.Pot: return "nồi";
            case StepKind.Oven: return "lò";
            case StepKind.Plate: return "bày món";
            default: return "?";
        }
    }
}

/// <summary>Sổ công thức của quán.</summary>
public static class RecipeBook
{
    public static readonly Recipe[] All =
    {
        new Recipe { id = "grilled_meat",    dishName = "Thịt nướng xiên",  ingredient = Ingredient.Meat,     steps = new[] { StepKind.Pan, StepKind.Plate },              price = 12 },
        new Recipe { id = "mushroom_soup",   dishName = "Súp nấm rừng",     ingredient = Ingredient.Mushroom, steps = new[] { StepKind.Chop, StepKind.Pot, StepKind.Plate }, price = 14 },
        new Recipe { id = "toast",           dishName = "Bánh mì nướng",    ingredient = Ingredient.Bread,    steps = new[] { StepKind.Oven, StepKind.Plate },              price = 8  },
        new Recipe { id = "roast_mushroom",  dishName = "Nấm nướng",        ingredient = Ingredient.Mushroom, steps = new[] { StepKind.Chop, StepKind.Oven, StepKind.Plate },price = 10 },
        new Recipe { id = "baked_apple",     dishName = "Táo mật ong",      ingredient = Ingredient.Apple,    steps = new[] { StepKind.Oven, StepKind.Plate },              price = 9  },
        new Recipe { id = "stew",            dishName = "Món hầm rừng",     ingredient = Ingredient.Meat,     steps = new[] { StepKind.Chop, StepKind.Pot, StepKind.Plate }, price = 16 },
    };

    public static List<Recipe> ForIngredient(Ingredient ing)
    {
        var list = new List<Recipe>();
        foreach (var r in All)
            if (r.ingredient == ing) list.Add(r);
        return list;
    }

    public static string IngredientName(Ingredient ing)
    {
        switch (ing)
        {
            case Ingredient.Meat: return "Thịt";
            case Ingredient.Mushroom: return "Nấm";
            case Ingredient.Bread: return "Bánh mì";
            case Ingredient.Apple: return "Táo";
            default: return "?";
        }
    }
}

/// <summary>Một món đồ đang được cầm / nằm trên trạm.</summary>
public class Item
{
    public Ingredient Ingredient;
    public List<Recipe> Candidates;
    public int Step;
    public bool Burnt;
    public StepKind LastStep = (StepKind)(-1);

    public Item(Ingredient ing)
    {
        Ingredient = ing;
        Candidates = RecipeBook.ForIngredient(ing);
    }

    public bool IsComplete => !Burnt && Candidates.Count == 1 && Step >= Candidates[0].steps.Length;

    public Recipe Dish => IsComplete ? Candidates[0] : null;

    /// <summary>Các bước có thể làm tiếp (để gợi ý).</summary>
    public List<StepKind> PossibleNextSteps()
    {
        var result = new List<StepKind>();
        if (Burnt || IsComplete) return result;
        foreach (var r in Candidates)
        {
            if (Step < r.steps.Length)
            {
                var s = r.steps[Step];
                if (!result.Contains(s)) result.Add(s);
            }
        }
        return result;
    }

    public bool CanApply(StepKind kind)
    {
        if (Burnt || IsComplete) return false;
        foreach (var r in Candidates)
            if (Step < r.steps.Length && r.steps[Step] == kind) return true;
        return false;
    }

    /// <summary>Áp dụng 1 bước; trả về false nếu bước không hợp lệ.</summary>
    public bool Apply(StepKind kind)
    {
        if (!CanApply(kind)) return false;

        var next = new List<Recipe>();
        foreach (var r in Candidates)
            if (Step < r.steps.Length && r.steps[Step] == kind) next.Add(r);

        Candidates = next;
        Step++;
        LastStep = kind;
        return true;
    }

    /// <summary>Tên sprite đang dùng (Resources/Art/...).</summary>
    public string SpriteName
    {
        get
        {
            if (Burnt) return "food_burnt";
            if (IsComplete) return Dish.DishSprite;

            string state = "raw";
            switch (LastStep)
            {
                case StepKind.Chop: state = "chop"; break;
                case StepKind.Pan:
                case StepKind.Pot:
                case StepKind.Oven: state = "cook"; break;
            }

            switch (Ingredient)
            {
                case Ingredient.Meat: return "food_meat_" + state;
                case Ingredient.Mushroom: return "food_mushroom_" + state;
                case Ingredient.Bread: return "food_bread_" + state;
                default: return "food_apple_" + state;
            }
        }
    }

    public string DisplayName
    {
        get
        {
            if (Burnt) return "Đồ cháy";
            if (IsComplete) return Dish.dishName;
            return RecipeBook.IngredientName(Ingredient);
        }
    }
}
