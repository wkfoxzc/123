using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Chạy animation idle / walk cho nhân vật lấy từ sheet Minifolks
/// (32x32, hàng 0 = idle, hàng 1 = walk).
/// Gắn vào root của nhân vật, trỏ target tới SpriteRenderer của body.
/// </summary>
public class CharacterAnimator : MonoBehaviour
{
    public SpriteRenderer target;
    public Sprite[] idle;
    public Sprite[] walk;
    public float walkFps = 10f;
    public float idleFps = 5f;

    bool moving;
    bool wasMoving;
    float timer;
    int frame;

    public bool IsMoving => moving;

    /// <summary>Bật/tắt trạng thái đi bộ (gọi mỗi frame từ controller).</summary>
    public void SetMoving(bool value) => moving = value;

    /// <summary>Gán bộ frame mới (khi biết loại nhân vật).</summary>
    public void Play(Sprite[] idleFrames, Sprite[] walkFrames)
    {
        idle = idleFrames;
        walk = walkFrames;
        frame = 0;
        timer = 0f;
        wasMoving = moving;
        Apply();
    }

    void Update()
    {
        if (target == null) return;

        if (moving != wasMoving)
        {
            wasMoving = moving;
            frame = 0;
            timer = 0f;
        }

        Apply();

        var set = moving ? walk : idle;
        if (set == null || set.Length == 0) return;

        timer += Time.deltaTime * (moving ? walkFps : idleFps);
        while (timer >= 1f)
        {
            timer -= 1f;
            frame = (frame + 1) % set.Length;
        }
    }

    void Apply()
    {
        if (target == null) return;
        var set = moving ? walk : idle;
        if (set == null || set.Length == 0) return;
        if (frame >= set.Length) frame = 0;
        if (target.sprite != set[frame]) target.sprite = set[frame];
    }

    /// <summary>Nạp chuỗi Sprite "prefix_0", "prefix_1"... từ Resources/Art.</summary>
    public static Sprite[] LoadFrames(string prefix)
    {
        var list = new List<Sprite>();
        for (int i = 0; i < 32; i++)
        {
            var s = Art.Get(prefix + "_" + i);
            if (s == null) break;
            list.Add(s);
        }
        return list.ToArray();
    }
}
