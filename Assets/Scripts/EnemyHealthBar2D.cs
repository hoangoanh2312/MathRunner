using UnityEngine;

// World-space boss/ghost health bars. Uses Unity's built-in white texture;
// the objects have NO physics components or extra user-interface dependencies.
public sealed class EnemyHealthBar2D : MonoBehaviour
{
    private static Sprite square;
    private Transform root;
    private Transform fill;
    private bool bossStyle;
    private float width = .95f;
    private float height = 1.42f;
    private int current = 1, maximum = 1;
    private SpriteRenderer fillRenderer;

    private static Sprite Square()
    {
        if (square == null)
        {
            Texture2D t = Texture2D.whiteTexture;
            square = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height),
                new Vector2(.5f, .5f), Mathf.Max(1, t.width));
        }
        return square;
    }

    private SpriteRenderer MakePart(string label, Transform parent, Color color, int order)
    {
        GameObject obj = new GameObject(label);
        obj.transform.SetParent(parent, false);
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = Square();
        sr.color = color;
        sr.sortingLayerName = "Props";
        sr.sortingOrder = order;
        return sr;
    }

    private void Awake()
    {
        GameObject holder = new GameObject("HealthBar_VisualOnly");
        root = holder.transform;
        root.SetParent(transform, false);
        SpriteRenderer bg = MakePart("EmptyHP", root, new Color(.065f,.04f,.10f,.93f), 59);
        bg.transform.localScale = new Vector3(width + .08f, .115f, 1f);
        fillRenderer = MakePart("RemainingHP", root, new Color(.16f,.91f,.77f,1f), 60);
        fill = fillRenderer.transform;
        Redraw();
    }

    public void SetBossStyle()
    {
        bossStyle = true;
        if (root != null)
        {
            Transform bg = root.Find("EmptyHP");
            if (bg != null) bg.localScale = new Vector3(width + .12f, .23f, 1f);
        }
        Redraw();
    }
    public void SetHeight(float h) { height = h; Redraw(); }
    public void SetWidth(float w)
    {
        width = Mathf.Max(.3f, w);
        if (root != null)
        {
            Transform bg = root.Find("EmptyHP");
            if (bg != null) bg.localScale = new Vector3(width + .08f, .115f, 1f);
        }
        Redraw();
    }
    public void UpdateHealth(int hp, int maxHP)
    {
        maximum = Mathf.Max(1, maxHP);
        current = Mathf.Clamp(hp, 0, maximum);
        Redraw();
    }

    private void Redraw()
    {
        if (root == null || fill == null) return;
        root.localPosition = new Vector3(0, height, 0);
        float fraction = (float) current / maximum;
        fill.localScale = new Vector3(width * fraction, bossStyle ? .16f : .074f, 1f);
        fill.localPosition = new Vector3(-width * (1f - fraction) * .5f, 0, 0);
        fillRenderer.color = bossStyle
            ? Color.Lerp(new Color(1f, .12f, .22f), new Color(1f, .65f, .12f), fraction)
            : Color.Lerp(new Color(1f,.25f,.37f), new Color(.19f,.96f,.76f), fraction);
    }
}
