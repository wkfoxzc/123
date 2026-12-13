using System.Collections.Generic;
using UnityEngine;

/// <summary>Mọi thứ người chơi bấm E để tương tác.</summary>
public abstract class Interactable : MonoBehaviour
{
    public static readonly List<Interactable> All = new List<Interactable>();

    /// <summary>Khoảng cách tối đa để tương tác (unit).</summary>
    public virtual float InteractRange => 1.9f;

    protected virtual void OnEnable() { if (!All.Contains(this)) All.Add(this); }
    protected virtual void OnDisable() { All.Remove(this); }

    /// <summary>Câu gợi ý hiện trên HUD; null = không tương tác được lúc này.</summary>
    public abstract string Prompt(PlayerController player);

    public abstract void Interact(PlayerController player);

    protected static void Say(string msg)
    {
        if (Hud.I != null) Hud.I.Toast(msg);
    }
}
