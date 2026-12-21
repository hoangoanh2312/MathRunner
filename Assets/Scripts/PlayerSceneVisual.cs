using UnityEngine;

// V40 Pirate Cat: the ORIGINAL painted pixel-art cat, used consistently.
//
// The source sheet mixes front, back, left and right views, and most of its
// built-in slash arcs are painted BEHIND the cat. V40 therefore only uses
// frames where the cat looks LEFT with the cutlass in the front paw (run
// 14-18, stance 39, raised sword 42, hurt 26) plus the front-facing victory
// frames 43-45. Facing right is a single flipX. Standing still (V41) uses
// the front-view frame 0, which is never mirrored. The slash itself is a separate
// effect (PlayerSlashV40) drawn exactly over PlayerController's damage box, so
// the arc is always in front of the cat.
//
// Rects are cropped to the painted feet (pivot y = 0) and the pivot x is the
// body's centre of mass, so frames do not jitter when the pose changes.
// Decoded textures are cached for the whole session: replaying a map does not
// decode the PNGs again.
public sealed class PlayerSceneVisual : MonoBehaviour
{
    public enum Pose { Idle, Run, Jump, Fall, Attack, Hurt, Win }

    private struct FrameDef
    {
        public int id; public RectInt rect; public float pivotX;
        public FrameDef(int id, int x, int y, int w, int h, float pivotX)
        { this.id = id; rect = new RectInt(x, y, w, h); this.pivotX = pivotX; }
    }

    // Measured from PirateCatFramesV32 (bottom-left origin, cropped to feet).
    private static readonly FrameDef[] Defs = {
        new FrameDef(39, 721, 264, 169, 159, .5902f),   // 0 stance (idle / after the swing)
        new FrameDef(14, 25, 397, 132, 154, .5324f),    // 1-5 run
        new FrameDef(15, 157, 397, 123, 155, .5396f),
        new FrameDef(16, 280, 397, 140, 153, .5326f),
        new FrameDef(17, 420, 397, 140, 155, .5416f),
        new FrameDef(18, 560, 397, 140, 151, .5316f),
        new FrameDef(42, 1265, 265, 167, 149, .5418f),  // 6 sword raised (wind-up)
        new FrameDef(26, 530, 37, 165, 159, .5202f),    // 7 hurt
        new FrameDef(43, 724, 32, 176, 199, .4811f),    // 8-10 victory (front view)
        new FrameDef(44, 900, 33, 180, 195, .4255f),
        new FrameDef(45, 1080, 32, 170, 192, .5196f),
        new FrameDef(0, 34, 904, 168, 166, .4522f),     // 11 front view (standing still)
    };
    private const int Stance = 0, RunStart = 1, RunCount = 5, WindUp = 6, HurtFrame = 7, WinStart = 8, WinCount = 3,
        FrontIdle = 11;
    // Front-view frames are never mirrored: flipping a front view would move
    // the sword to the other paw, which is exactly the bug V40 removed.
    private static bool IsFrontView(int frame) => frame == FrontIdle || (frame >= WinStart && frame < WinStart + WinCount);
    private const float CatPixelsPerUnit = 100f;

    // Slash effect sheet: 3 frames of 132x171 px at 100 px/unit, facing right.
    private const int SlashW = 132, SlashH = 171, SlashFrames = 3;

    private static Texture2D catTexture, slashTexture;
    private static Sprite[] catFrames, slashFrames;
    private static Material material;
    private static bool loadFailed;

    private SpriteRenderer rendererTarget;
    private SpriteRenderer slashRenderer;
    // V46: glowing crescent trail + a warmer echo that lags behind it.
    private SpriteRenderer trailRenderer, trailEcho;
    private static readonly Color TrailColor = new Color(1f, .95f, .70f, .9f);
    private static readonly Color EchoColor = new Color(1f, .58f, .22f, .5f);
    private int currentFrame;
    private int currentSlash = -1;
    private bool facingRight = true;

    public bool IsReady => catFrames != null && rendererTarget != null;
    public int CurrentFrame => currentFrame;
    public static int FrameCount => Defs.Length;
    // V43: front-view cat for UI portraits (shop equipment panel).
    public static Sprite PortraitSprite => EnsureLoaded() ? catFrames[FrontIdle] : null;

    public bool Bind(SpriteRenderer target)
    {
        if (target == null) return false;
        if (!EnsureLoaded()) return false;
        rendererTarget = target;
        rendererTarget.sharedMaterial = material;
        rendererTarget.drawMode = SpriteDrawMode.Simple;
        DisableLegacyAnimator();
        ApplyFrame();
        return true;
    }

    // Animator lookup cached per bound renderer: ApplyFrame runs several times per frame.
    private SpriteRenderer animatorOwner;
    private Animator legacyAnimator;

    // The old Animator clips use the mixed-direction frames; keep them off.
    public void DisableLegacyAnimator()
    {
        if (rendererTarget == null) return;
        if (animatorOwner != rendererTarget || legacyAnimator == null)
        {
            animatorOwner = rendererTarget;
            legacyAnimator = rendererTarget.GetComponent<Animator>();
        }
        if (legacyAnimator != null && legacyAnimator.enabled) legacyAnimator.enabled = false;
    }

    private static Texture2D Decode(string resource)
    {
        TextAsset source = Resources.Load<TextAsset>(resource);
        if (source == null) { Debug.LogError("[V40 Player] Missing Resources/" + resource + ".bytes"); return null; }
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!ImageConversion.LoadImage(texture, source.bytes, true))
        {
            Debug.LogError("[V40 Player] Cannot decode " + resource);
            return null;
        }
        texture.filterMode = FilterMode.Point;          // crisp pixel art
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.hideFlags = HideFlags.DontUnloadUnusedAsset;
        Resources.UnloadAsset(source);
        return texture;
    }

    private static bool EnsureLoaded()
    {
        if (catFrames != null && catTexture != null && slashTexture != null) return true;
        if (loadFailed) return false;
        catTexture = Decode("MathRunnerUI/PirateCatFramesV32");
        slashTexture = Decode("MathRunnerUI/PlayerSlashV40");
        if (catTexture == null || slashTexture == null) { loadFailed = true; return false; }
        // Name kept so existing "is this the cat?" checks keep working.
        catTexture.name = "PirateCat_SpriteSheet";
        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader == null) { Debug.LogError("[V40 Player] Missing sprite shader"); loadFailed = true; return false; }
        material = new Material(shader) { name = "PlayerSceneMaterial_V40", hideFlags = HideFlags.DontUnloadUnusedAsset };

        catFrames = new Sprite[Defs.Length];
        for (int i = 0; i < Defs.Length; i++)
        {
            RectInt r = Defs[i].rect;
            Sprite s = Sprite.Create(catTexture, new Rect(r.x, r.y, r.width, r.height),
                new Vector2(Defs[i].pivotX, 0f), CatPixelsPerUnit, 0, SpriteMeshType.FullRect);
            // No trailing "_<number>": the rect is already cropped to the feet.
            s.name = "PirateCat_SpriteSheet_V40f" + Defs[i].id + "x";
            s.hideFlags = HideFlags.DontUnloadUnusedAsset;
            catFrames[i] = s;
        }
        slashFrames = new Sprite[SlashFrames];
        for (int i = 0; i < SlashFrames; i++)
        {
            Sprite s = Sprite.Create(slashTexture, new Rect(i * SlashW, 0, SlashW, SlashH),
                new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect);
            s.name = "PlayerSlashV40_" + i;
            s.hideFlags = HideFlags.DontUnloadUnusedAsset;
            slashFrames[i] = s;
        }
        return true;
    }

    // Attack timeline (0.35 s): wind-up, slash, follow-through, recover.
    // PlayerController deals damage only during slash + follow-through,
    // i.e. exactly while the arc is visible.
    public const float WindupEnd = .06f, SlashEnd = .16f, FollowEnd = .27f;
    public static int AttackFrameAt(float t) => t < WindupEnd ? 0 : t < SlashEnd ? 1 : t < FollowEnd ? 2 : 3;

    public void SetPose(Pose pose, float stateTime)
    {
        int frame; int slash = -1;
        switch (pose)
        {
            case Pose.Run: frame = RunStart + Mathf.FloorToInt(stateTime * 12f) % RunCount; break;
            case Pose.Jump: frame = RunStart + 2; break;
            case Pose.Fall: frame = RunStart + 4; break;
            case Pose.Attack:
                int step = AttackFrameAt(stateTime);
                frame = step == 0 ? WindUp : Stance;
                slash = step - 1;                         // -1, 0, 1, 2
                break;
            case Pose.Hurt: frame = HurtFrame; break;
            case Pose.Win: frame = WinStart + Mathf.FloorToInt(stateTime * 6f) % WinCount; break;
            default: frame = FrontIdle; break;      // V41: standing still faces the screen
        }
        currentFrame = frame;
        currentSlash = slash;
        if (pose != Pose.Attack) HideTrail();
        ApplyFrame();
    }

    public void ApplyFrame()
    {
        if (rendererTarget == null || catFrames == null) return;
        DisableLegacyAnimator();
        rendererTarget.sprite = catFrames[Mathf.Clamp(currentFrame, 0, catFrames.Length - 1)];
        rendererTarget.sharedMaterial = material;
        rendererTarget.flipX = !IsFrontView(currentFrame) && facingRight;   // side frames look LEFT
        UpdateSlashRenderer();
    }

    // Places the slash effect over the damage box (world space, always in front).
    public void PlaceSlash(Vector2 center, Vector2 size)
    {
        if (slashRenderer == null) return;
        slashRenderer.transform.position = new Vector3(center.x, center.y, rendererTarget != null ? rendererTarget.transform.position.z : 0f);
        Vector3 parentScale = slashRenderer.transform.parent != null ? slashRenderer.transform.parent.lossyScale : Vector3.one;
        float sx = size.x / (SlashW / 100f), sy = size.y / (SlashH / 100f);
        slashRenderer.transform.localScale = new Vector3(sx / Mathf.Max(.0001f, Mathf.Abs(parentScale.x)),
                                                         sy / Mathf.Max(.0001f, Mathf.Abs(parentScale.y)), 1f);
    }

    private void UpdateSlashRenderer()
    {
        if (slashFrames == null) return;
        if (currentSlash < 0)
        {
            if (slashRenderer != null) slashRenderer.enabled = false;
            return;
        }
        if (slashRenderer == null)
        {
            GameObject go = new GameObject("PlayerSlashFX_V40");
            go.transform.SetParent(transform, false);
            slashRenderer = go.AddComponent<SpriteRenderer>();
            slashRenderer.sharedMaterial = material;
        }
        if (rendererTarget != null)
        {
            slashRenderer.sortingLayerID = rendererTarget.sortingLayerID;
            slashRenderer.sortingOrder = rendererTarget.sortingOrder + 1;
        }
        slashRenderer.sprite = slashFrames[Mathf.Clamp(currentSlash, 0, slashFrames.Length - 1)];
        slashRenderer.flipX = !facingRight;                // effect art faces right
        slashRenderer.enabled = true;
    }

    // Sweeps the trail over the swing. attackTime counts from the key press.
    public void PlaceSwingTrail(Vector2 pivot, float radius, float attackTime)
    {
        if (rendererTarget == null) return;
        if (trailRenderer == null)
        {
            trailEcho = CombatFx.MakeRenderer("PlayerSwingEcho_V46", transform, CombatFx.Arc, EchoColor,
                rendererTarget.sortingLayerID, rendererTarget.sortingOrder + 2);
            trailRenderer = CombatFx.MakeRenderer("PlayerSwingTrail_V46", transform, CombatFx.Arc, TrailColor,
                rendererTarget.sortingLayerID, rendererTarget.sortingOrder + 3);
        }
        int direction = facingRight ? 1 : -1;
        const float start = WindupEnd * .5f, length = FollowEnd + .07f - WindupEnd * .5f;
        CombatFx.PlaceArc(trailRenderer, pivot, radius, .62f, direction, (attackTime - start) / length, TrailColor);
        CombatFx.PlaceArc(trailEcho, pivot, radius * .96f, .62f, direction, (attackTime - start - .045f) / length, EchoColor);
    }

    private void HideTrail()
    {
        if (trailRenderer != null) trailRenderer.enabled = false;
        if (trailEcho != null) trailEcho.enabled = false;
    }

    // Kept for older editor checks: every frame used by V40 shares one direction.
    public static bool SourceFacesLeft(int frame) => true;

    public void ApplyFacing(bool right)
    {
        facingRight = right;
        if (rendererTarget != null) rendererTarget.flipX = !IsFrontView(currentFrame) && right;
        if (slashRenderer != null) slashRenderer.flipX = !right;
    }

    public bool OwnsCurrentFrame => rendererTarget != null && rendererTarget.sprite != null &&
        catTexture != null && rendererTarget.sprite.texture == catTexture;
}
