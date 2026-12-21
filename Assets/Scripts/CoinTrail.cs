using System.Collections.Generic;
using UnityEngine;

public static class CoinTrail
{
    public const int Count = 20;
    // V45: one coin size for all three maps. VisibleSize is the diameter of the
    // painted coin in world units; each map divides it by how much of its coin
    // sprite is actual coin (the rest is transparent padding).
    public const float VisibleSize = .72f;
    public const float PickupRadius = .45f;
    public const float Map1CoinFill = .73f;   // Gameplay_PropsEffects Coin_0: 106 of 146 px
    public const float Map2CoinFill = 1.0f;   // Map2_PirateCoin_V18: edge to edge
    public const float Map3CoinFill = .76f;   // MathRunnerUI/Coin: 73 of 96 px
    public static float SpriteHeight(float fill) => VisibleSize / fill;
    // Sample the whole route at equal X intervals, then place each coin over real support.
    public static Vector2[] Positions(IList<Bounds> floors, float minimum, float maximum)
    {
        Vector2[] points = new Vector2[Count];
        for (int i = 0; i < Count; i++)
        {
            float desired = Mathf.Lerp(minimum, maximum, (i + .5f) / Count);
            float nearest = float.PositiveInfinity;
            Bounds chosen = floors[0];
            float x = desired;
            foreach (Bounds floor in floors)
            {
                float inset = Mathf.Min(.55f, floor.size.x * .2f);
                float candidate = Mathf.Clamp(desired, floor.min.x+inset, floor.max.x-inset);
                float distance = Mathf.Abs(candidate-desired);
                if (distance < nearest) { nearest=distance; chosen=floor; x=candidate; }
            }
            points[i] = new Vector2(x, chosen.max.y + .92f + (i%2)*.12f);
        }
        return points;
    }
}
