using UnityEngine;

// Cosmetic animation: affects only SpriteRenderer color/scale, never collider bounds.
[RequireComponent(typeof(SpriteRenderer))]
public sealed class Map2VisualPulse : MonoBehaviour
{
    public float speed = 1.5f;
    public float amplitude = 0.08f;
    private SpriteRenderer sprite;
    private Color initialColor;
    private Vector3 initialScale;
    private float seed;
    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        initialColor = sprite.color;
        initialScale = transform.localScale;
        seed = Mathf.Repeat(transform.position.x * 1.73f + transform.position.y, 6.283185f);
    }
    private void Update()
    {
        float wave = Mathf.Sin(Time.time * speed + seed);
        sprite.color = new Color(initialColor.r, initialColor.g, initialColor.b,
            initialColor.a * (1f - amplitude * 0.5f + amplitude * 0.5f * wave));
        transform.localScale = initialScale * (1f + amplitude * 0.035f * wave);
    }
}
