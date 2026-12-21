using UnityEngine;

// V45: plays the pre-rendered waving frames of the Map 3 Jolly Roger.
// Visual only; each flag starts on a different frame so they never sync up.
public sealed class Map3FlagWave : MonoBehaviour
{
    public float framesPerSecond = 8f;
    private static Sprite[] frames;
    private SpriteRenderer visual;
    private float offset;

    public static Sprite[] Frames
    {
        get
        {
            if (frames == null)
            {
                Sprite[] loaded = new Sprite[6];
                for (int i = 0; i < loaded.Length; i++)
                    loaded[i] = Resources.Load<Sprite>("MathRunnerMap3/GhostJollyRogerV45_" + i);
                frames = loaded[0] != null ? loaded : null;
            }
            return frames;
        }
    }

    private void Awake()
    {
        visual = GetComponent<SpriteRenderer>();
        offset = Mathf.Abs(transform.position.x * 1.37f);
    }

    private void Update()
    {
        Sprite[] all = Frames;
        if (visual == null || all == null) return;
        int index = (int)((Time.time + offset) * framesPerSecond) % all.Length;
        if (all[index] != null) visual.sprite = all[index];
    }
}
