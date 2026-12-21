using UnityEngine;

// VFX only; no Collider2D and no interaction with the quiz or checkpoint.
public class MathCrystalGlowPulse : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private float baseScale = 1f;

    public void Configure(float scale)
    {
        baseScale = scale;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (spriteRenderer == null) return;
        float wave = 0.5f + 0.5f * Mathf.Sin(Time.time * 2.6f);
        spriteRenderer.color = new Color(0.55f, 0.92f, 1f, 0.16f + 0.18f * wave);
        transform.localScale = Vector3.one * (baseScale * (1f + 0.07f * wave));
    }
}
