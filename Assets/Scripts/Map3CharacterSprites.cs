using UnityEngine;

// Sprite UV regions only: original generated PNG pixels are not modified.
public static class Map3CharacterSprites
{
    private static Sprite deckhand, navigator;
    private static readonly Sprite[] captain = new Sprite[4];
    private static readonly Rect[] captainRegions = {
        new Rect(0, 599, 735, 600), new Rect(735, 599, 577, 600),
        new Rect(0, 0, 735, 599), new Rect(735, 0, 577, 599)
    };
    // Pivots align the midpoint of the boots in each distinct pose.
    private static readonly Vector2[] captainPivots = {
        new Vector2(385f / 735f, 26f / 600f), new Vector2(243f / 577f, 26f / 600f),
        new Vector2(452f / 735f, 52f / 599f), new Vector2(295f / 577f, 53f / 599f)
    };
    public static Sprite Deckhand
    {
        get
        {
            if (deckhand == null) deckhand = Create("GhostDeckhandV33",
                new Rect(9, 22, 1244, 1163), new Vector2(.5f, .5f), 100f);
            return deckhand;
        }
    }
    public static Sprite Navigator
    {
        get
        {
            if (navigator == null) navigator = Create("GhostNavigatorV33",
                new Rect(56, 34, 1170, 1221), new Vector2(.5f, .5f), 100f);
            return navigator;
        }
    }
    public static Sprite CaptainPose(int index)
    {
        index = Mathf.Clamp(index, 0, 3);
        if (captain[index] == null)
            captain[index] = Create("CaptainPosesV33", captainRegions[index], captainPivots[index], 150f);
        return captain[index];
    }
    private static Sprite Create(string name, Rect rect, Vector2 pivot, float pixelsPerUnit)
    {
        Texture2D texture = Resources.Load<Texture2D>("MathRunnerMap3/" + name);
        if (texture == null)
        {
            Debug.LogError("[V33] Missing character texture: " + name);
            return null;
        }
        Sprite sprite = Sprite.Create(texture, rect, pivot, pixelsPerUnit, 0, SpriteMeshType.FullRect);
        sprite.name = name;
        return sprite;
    }
}
