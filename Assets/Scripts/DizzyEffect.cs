using UnityEngine;

public class DizzyEffect : MonoBehaviour
{
    private SpriteRenderer playerSprite;
    private Transform starRoot;
    private Transform[] stars = new Transform[3];
    private float dizzyUntil;
    private float invulnerableUntil;
    private Color originalColor = Color.white;

    private void Awake()
    {
        playerSprite = GetComponentInChildren<SpriteRenderer>();
        if (playerSprite != null) originalColor = playerSprite.color;
        BuildStars();
    }

    public void Play(float dizzySeconds, float invulnerabilitySeconds)
    {
        dizzyUntil = Time.time + Mathf.Max(0.2f, dizzySeconds);
        invulnerableUntil = Time.time + Mathf.Max(dizzySeconds, invulnerabilitySeconds);
        if (starRoot != null) starRoot.gameObject.SetActive(true);
    }

    public void StopEffect()
    {
        dizzyUntil = 0f;
        invulnerableUntil = 0f;
        if (starRoot != null) starRoot.gameObject.SetActive(false);
        if (playerSprite != null) playerSprite.color = originalColor;
    }

    private void Update()
    {
        float now = Time.time;
        if (starRoot != null)
        {
            bool dizzy = now < dizzyUntil;
            starRoot.gameObject.SetActive(dizzy);
            if (dizzy)
            {
                float angle = now * 220f;
                for (int i = 0; i < stars.Length; i++)
                {
                    if (stars[i] == null) continue;
                    float a = (angle + i * 120f) * Mathf.Deg2Rad;
                    stars[i].localPosition = new Vector3(Mathf.Cos(a) * 0.58f, 1.82f + Mathf.Sin(a) * 0.16f, 0f);
                    stars[i].localRotation = Quaternion.Euler(0f, 0f, -angle - i * 120f);
                }
            }
        }

        if (playerSprite != null)
        {
            if (now < invulnerableUntil)
            {
                float alpha = Mathf.Sin(now * 20f) > 0f ? 1f : 0.38f;
                Color color = originalColor;
                color.a = alpha;
                playerSprite.color = color;
            }
            else
            {
                playerSprite.color = originalColor;
            }
        }
    }

    private void BuildStars()
    {
        Texture2D texture = Resources.Load<Texture2D>("MathRunnerFX/DizzyStar");
        if (texture == null) return;

        Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 64f);
        GameObject root = new GameObject("DizzyStars");
        root.transform.SetParent(transform, false);
        starRoot = root.transform;

        for (int i = 0; i < stars.Length; i++)
        {
            GameObject star = new GameObject("Star_" + (i + 1), typeof(SpriteRenderer));
            star.transform.SetParent(starRoot, false);
            SpriteRenderer renderer = star.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingLayerName = "Player";
            renderer.sortingOrder = 60;
            renderer.color = new Color(1f, 0.83f, 0.12f, 1f);
            star.transform.localScale = Vector3.one * 0.34f;
            stars[i] = star.transform;
        }
        starRoot.gameObject.SetActive(false);
    }
}
