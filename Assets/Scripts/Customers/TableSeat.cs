using UnityEngine;

/// <summary>Ghế khách ngồi (con của bàn ăn).</summary>
public class TableSeat : MonoBehaviour
{
    public bool Taken;
    public SpriteRenderer chairRenderer;

    /// <summary>Ẩn/hiện ghế — chỉ ẩn khi có khách đang ngồi để khách che trọn ghế.</summary>
    public void SetChairVisible(bool visible)
    {
        if (chairRenderer != null) chairRenderer.enabled = visible;
    }

    public Vector2 SitPosition => new Vector2(
        transform.position.x,
        transform.position.y - 0.05f);

    /// <summary>
    /// Điểm đứng cạnh ghế trước khi ngồi / sau khi đứng dậy.
    /// Luôn là ô bên phải ghế để khách không cắt chéo qua bàn.
    /// </summary>
    public Vector2 ApproachPosition => new Vector2(
        SitPosition.x + 1.0f,
        SitPosition.y);
}
