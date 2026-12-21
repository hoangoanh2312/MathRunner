using UnityEngine;
using UnityEngine.UI;

// V45: animates one treasure tile on the Map 3 victory screen. Gameplay is
// paused there, so everything runs on unscaled time.
public sealed class VictoryRewardFx : MonoBehaviour
{
    public RectTransform rays;
    public Image glow;
    public RectTransform item;
    public float delay;
    private float age;
    private Color glowColor;
    private Vector2 itemBase;

    private void Start()
    {
        if (glow != null) glowColor = glow.color;
        if (item != null) itemBase = item.anchoredPosition;
        transform.localScale = Vector3.zero;
    }

    private void Update()
    {
        age += Time.unscaledDeltaTime;
        float t = age - delay;
        // Pop in with a small overshoot, one tile after another.
        float p = Mathf.Clamp01(t / .45f) - 1f;
        const float c1 = 1.70158f, c3 = c1 + 1f; // ease-out-back
        transform.localScale = Vector3.one * (t <= 0f ? 0f : 1f + c3 * p * p * p + c1 * p * p);
        if (rays != null) rays.localRotation = Quaternion.Euler(0f, 0f, -age * 18f);
        if (glow != null)
        {
            Color c = glowColor;
            c.a = glowColor.a * (.75f + .25f * Mathf.Sin(age * 2.4f + delay * 5f));
            glow.color = c;
        }
        if (item != null) item.anchoredPosition = itemBase + new Vector2(0f, Mathf.Sin(age * 2f + delay * 4f) * 5f);
    }
}
