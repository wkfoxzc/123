using UnityEngine;

/// <summary>Animation lửa code-driven: 3 frame lửa + 3 hạt khói bay lên.</summary>
public class FireFx : MonoBehaviour
{
    SpriteRenderer flame;
    Sprite[] frames;
    SpriteRenderer[] smoke;
    float frameTimer;
    float phase;
    int frame;
    bool intense;

    public void Configure(Sprite[] flameFrames, Sprite smokeSprite)
    {
        flame = GetComponent<SpriteRenderer>();
        frames = flameFrames;

        smoke = new SpriteRenderer[3];
        for (int i = 0; i < smoke.Length; i++)
        {
            var go = new GameObject("Smoke_" + i);
            go.transform.SetParent(transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = smokeSprite;
            sr.sortingLayerName = flame.sortingLayerName;
            sr.sortingOrder = flame.sortingOrder + 1;
            sr.enabled = false;
            smoke[i] = sr;
        }
    }

    public void Play(bool burning)
    {
        intense = burning;
        enabled = true;
        if (flame != null) flame.enabled = true;
        if (smoke != null)
            foreach (var sr in smoke)
                if (sr != null) sr.enabled = true;
    }

    public void Stop()
    {
        enabled = false;
        if (flame != null) flame.enabled = false;
        if (smoke != null)
            foreach (var sr in smoke)
                if (sr != null) sr.enabled = false;
    }

    void Update()
    {
        if (flame == null || frames == null || frames.Length == 0) return;

        frameTimer += Time.deltaTime;
        float frameDelay = intense ? 0.055f : 0.09f;
        while (frameTimer >= frameDelay)
        {
            frameTimer -= frameDelay;
            frame = (frame + 1) % frames.Length;
        }

        flame.sprite = frames[frame];
        phase += Time.deltaTime * (intense ? 12f : 8f);
        float flicker = 0.92f + Mathf.Sin(phase) * 0.08f;
        flame.transform.localScale = new Vector3(flicker, 0.94f + Mathf.Cos(phase * 0.8f) * 0.06f, 1f);
        flame.transform.localPosition = new Vector3(Mathf.Sin(phase * 0.7f) * 0.035f, 0f, 0f);
        flame.color = intense ? new Color(1f, 0.58f, 0.36f, 1f) : Color.white;

        if (smoke == null) return;
        for (int i = 0; i < smoke.Length; i++)
        {
            var sr = smoke[i];
            if (sr == null) continue;

            float t = (phase * (0.09f + i * 0.012f) + i * 0.34f) % 1f;
            sr.transform.localPosition = new Vector3(
                Mathf.Sin(phase * 0.45f + i * 2f) * (0.12f + i * 0.03f),
                0.18f + t * 0.82f,
                0f);
            float size = 0.55f + t * 0.55f;
            sr.transform.localScale = new Vector3(size, size, 1f);

            var c = sr.color;
            c.a = Mathf.Clamp01((1f - t) * (intense ? 0.65f : 0.42f));
            sr.color = c;
        }
    }
}
