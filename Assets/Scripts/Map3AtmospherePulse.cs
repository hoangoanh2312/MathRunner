using UnityEngine;

// Visual ambience only; never modifies collider transforms.
[RequireComponent(typeof(SpriteRenderer))]
public sealed class Map3AtmospherePulse : MonoBehaviour
{
    public float speed = .6f;
    public float verticalAmplitude = .07f;
    public float alphaAmplitude = .12f;
    private Vector3 basePosition;
    private Color baseColor;
    private SpriteRenderer visual;
    private float phase;

    private void Awake()
    {
        visual = GetComponent<SpriteRenderer>();
        basePosition = transform.localPosition;
        baseColor = visual.color;
        phase = transform.position.x * .37f;
    }
    private void LateUpdate()
    {
        float wave = Mathf.Sin(Time.time * speed + phase);
        transform.localPosition = basePosition + Vector3.up * (wave * verticalAmplitude);
        Color color = baseColor;
        color.a = Mathf.Clamp01(baseColor.a + wave * alphaAmplitude);
        visual.color = color;
    }
}
