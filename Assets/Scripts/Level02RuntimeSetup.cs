using UnityEngine;

// Map 2 is built independently from Level01. Only physics platforms are solid.
// V16 focuses on unique art direction for Map 2: richer cave background,
// custom cave platforms, new torch, new math altar, new question signs and a
// new guide NPC instead of reusing those visuals from Map 1.
public sealed class Level02RuntimeSetup : MonoBehaviour
{
    private const float CaveFallY = -8.5f;
    private const string Map2BackgroundSprite = "Map2_CaveBackground_V16";
    private const string Map2StonePlatformSprite = "Map2_PlatformStoneWalk_V16";
    private const string Map2WoodPlatformSprite = "Map2_PlatformWoodWalk_V16";
    private const string Map2TorchSprite = "Map2_Torch_V16";
    private const string Map2MathPillarSprite = "Map2_MathPillar_V16";
    private const string Map2QuestionSignSprite = "Map2_QuestionSign_V16";
    private const string Map2GuideNpcSprite = "Map2_NPCGuide_V16";
    private const string Map2ChallengeSign1Sprite = "Map2_ChallengeSign1_V16";
    private const string Map2ChallengeSign2Sprite = "Map2_ChallengeSign2_V16";
    private const string Map2ChallengeSign3Sprite = "Map2_ChallengeSign3_V16";
    private const string Map2CoinSprite = "Map2_PirateCoin_V18";
    private const string Map2SlimeSprite = "Map2_CaveSlime_V18";
    private const string Map2CheckpointSprite = "Map2_CaveCheckpoint_V18";
    private const string Map2ChestSprite = "Map2_TreasureChest_V18";
    private const string Map2SpikeSprite = "Map2_AmethystSpikes_V18";

    private Transform world;
    private Transform platforms;
    private Transform decorations;
    private Transform gameplay;

    private struct Landing
    {
        public float x, top, width;
        public bool wood;
        public Landing(float center, float surface, float length, bool isWood = false)
        { x = center; top = surface; width = length; wood = isWood; }
    }

    // Mức 2 - gameplay giữ nguyên bản V15 đã ổn định.
    private static readonly Landing[] route = {
        new Landing(2f,-3.90f,13f),
        new Landing(10.4f,-3.20f,3.0f),
        new Landing(14.8f,-2.50f,3.0f),
        new Landing(19.0f,-2.75f,3.7f,true),
        new Landing(25.3f,-3.15f,10f),
        new Landing(32.8f,-3.05f,3.1f,true),
        new Landing(37.4f,-2.80f,3.0f,true),
        new Landing(44.4f,-3.25f,11f),
        new Landing(54.6f,-3.35f,9.3f),
        new Landing(63.5f,-3.50f,9.5f),
        new Landing(70.5f,-2.75f,3.1f),
        new Landing(75.2f,-2.45f,3.1f),
        new Landing(84.0f,-3.10f,14f)
    };

    private static readonly Vector2[] coins = BuildCoinTrail();
    private static Vector2[] BuildCoinTrail()
    {
        var supports = new System.Collections.Generic.List<Bounds>();
        foreach (Landing floor in route)
            supports.Add(new Bounds(new Vector3(floor.x, floor.top-.25f,0f), new Vector3(floor.width,.5f,0f)));
        return CoinTrail.Positions(supports, -1f, 88f);
    }

    private void Start()
    {
        GameObject previous = GameObject.Find("Level02_RuntimeWorld");
        if (previous != null) { Destroy(gameObject); return; }

        world = new GameObject("Level02_RuntimeWorld").transform;
        platforms = NewGroup("PlatformColliders");
        decorations = NewGroup("VisualOnlyDecorations");
        gameplay = NewGroup("GameplayTriggers");

        ConfigureCaveBackground();
        CreatePlatforms();
        GameObject actor = CreatePlayer();
        ConfigureCamera(actor.transform);
        CreateGuideNpc();
        CreateWorldDecorations();
        CreateCoins();
        CreateSlimes();
        CreateTraps();
        CreateCheckpoint();
        CreateMathStations();
        CreateFinalChest();

        Physics2D.SyncTransforms();
        ValidateRuntimeGeometry();
        GameManager.Instance?.ConfigureLevel(coins.Length, actor.transform.position);
        PlayerHealth playerHealth = actor.GetComponent<PlayerHealth>();
        if (playerHealth != null)
            HUDController.Instance?.SetHealth(playerHealth.CurrentHealth, playerHealth.MaxHealth);
        HUDController.Instance?.SetCoins(0, coins.Length);
        HUDController.Instance?.SetMathProgress(0, 3);
        HUDController.Instance?.SetScore(0);
        Debug.Log("[MathRunner] MAP 2 V16: art upgraded with unique cave assets, new guide NPC, new torches, new math monuments and new challenge signs. Gameplay route remains Medium difficulty from V15.");
    }

    private Transform NewGroup(string name)
    {
        GameObject group = new GameObject(name);
        group.transform.SetParent(world, false);
        return group.transform;
    }

    private GameObject NewObject(string name, Transform parent, Vector3 position)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.transform.position = position;
        return obj;
    }

    private static Sprite LoadSprite(string resourceName)
    {
        return Resources.Load<Sprite>("MathRunner/" + resourceName);
    }

    private static Sprite LoadMap2Sprite(string resourceName)
    {
        return Resources.Load<Sprite>("MathRunnerMap2/" + resourceName);
    }

    private GameObject SpawnVisualPrefab(string resourceName, string objectName,
        Transform parent, Vector3 worldPosition)
    {
        GameObject prefab = Resources.Load<GameObject>("MathRunnerMap2/" + resourceName);
        if (prefab == null)
        {
            Debug.LogError("[MathRunner Map2] Missing visual prefab: " + resourceName);
            return NewObject(objectName, parent, worldPosition);
        }
        GameObject visual = Instantiate(prefab, parent);
        visual.name = objectName;
        visual.transform.position = worldPosition;
        foreach (Collider2D collision in visual.GetComponentsInChildren<Collider2D>(true))
            collision.enabled = false;
        return visual;
    }

    private static Material caveUnlitMaterial;
    private static Material GetCaveUnlitMaterial()
    {
        if (caveUnlitMaterial != null) return caveUnlitMaterial;
        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader == null)
        {
            Debug.LogError("[MathRunner Map2] No unlit sprite shader available.");
            return null;
        }
        caveUnlitMaterial = new Material(shader) { name = "Map2_SpriteUnlit_Runtime" };
        return caveUnlitMaterial;
    }

    private static SpriteRenderer SpriteObject(string name, Transform parent, Sprite sprite,
        Vector3 position, int sortingOrder, Vector3 scale)
    {
        GameObject obj = new GameObject(name, typeof(SpriteRenderer));
        obj.transform.SetParent(parent, false);
        obj.transform.position = position;
        obj.transform.localScale = scale;
        SpriteRenderer rend = obj.GetComponent<SpriteRenderer>();
        rend.sprite = sprite;
        rend.sortingLayerName = "Props";
        rend.sortingOrder = sortingOrder;
        return rend;
    }

    private static void ApplyUnlit(SpriteRenderer renderer)
    {
        if (renderer == null) return;
        Material material = GetCaveUnlitMaterial();
        if (material != null) renderer.sharedMaterial = material;
    }

    private SpriteRenderer CreateUniformSprite(string name, Transform parent, Sprite sprite,
        Vector3 centerPosition, float targetHeight, int sortingOrder,
        string sortingLayer = "Props", bool useUnlit = true, bool flipX = false)
    {
        if (sprite == null)
        {
            Debug.LogError("[MathRunner Map2] Missing sprite for " + name);
            return null;
        }

        SpriteRenderer renderer = SpriteObject(name, parent, sprite, centerPosition, sortingOrder, Vector3.one);
        renderer.sortingLayerName = sortingLayer;
        renderer.color = Color.white;
        if (useUnlit) ApplyUnlit(renderer);

        float scale = targetHeight / Mathf.Max(0.01f, sprite.bounds.size.y);
        renderer.transform.localScale = new Vector3(flipX ? -scale : scale, scale, 1f);
        return renderer;
    }

    private SpriteRenderer CreateTopAlignedSurface(string name, Transform parent, Sprite sprite,
        float centerX, float topY, float targetWidth, float targetHeight, int sortingOrder)
    {
        if (sprite == null)
        {
            Debug.LogError("[MathRunner Map2] Missing platform sprite for " + name);
            return null;
        }

        SpriteRenderer renderer = SpriteObject(name, parent, sprite, Vector3.zero, sortingOrder, Vector3.one);
        renderer.sortingLayerName = "Ground";
        renderer.color = Color.white;
        ApplyUnlit(renderer);

        float sx = targetWidth / Mathf.Max(0.01f, sprite.bounds.size.x);
        float sy = targetHeight / Mathf.Max(0.01f, sprite.bounds.size.y);
        renderer.transform.localScale = new Vector3(sx, sy, 1f);
        float scaledHeight = sprite.bounds.size.y * sy;
        // V34: the wood PNG has 27% transparent/decorative space above its walking planks.
        // Align the broad painted surface, not the top of the PNG rectangle, to physics.
        float topInset = sprite.name.Contains("Wood") ? 114f / 422f : 23f / 490f;
        renderer.transform.position = new Vector3(centerX,
            topY - scaledHeight * 0.5f + scaledHeight * topInset, 0f);
        return renderer;
    }

    private void ConfigureCaveBackground()
    {
        Camera cam = Camera.main;
        if (cam == null) { Debug.LogError("Map 2 has no Main Camera"); return; }
        cam.orthographic = true;
        cam.orthographicSize = 5.1f;
        cam.transform.position = new Vector3(2f, 0f, -10f);
        cam.backgroundColor = new Color(.027f, .070f, .12f);

        Sprite cave = LoadMap2Sprite(Map2BackgroundSprite);
        if (cave == null) cave = LoadMap2Sprite("PirateCaveBackground");
        if (cave == null) { Debug.LogError("Missing cave background sprite"); return; }

        SpriteRenderer background = SpriteObject("Map2_CaveBackground", cam.transform,
            cave, cam.transform.position + new Vector3(0f, 0f, 20f), -120,
            Vector3.one);
        background.sortingLayerName = "Background";
        ApplyUnlit(background);
        background.color = Color.white;
        Vector2 size = cave.bounds.size;
        float targetHeight = cam.orthographicSize * 2.5f;
        float targetWidth = cam.orthographicSize * 2f * Mathf.Max(1.45f, cam.aspect) * 1.20f;
        float s = Mathf.Max(targetHeight / size.y, targetWidth / size.x);
        background.transform.localScale = Vector3.one * s;
    }

    private void CreatePlatforms()
    {
        Sprite stone = LoadMap2Sprite(Map2StonePlatformSprite);
        Sprite wood = LoadMap2Sprite(Map2WoodPlatformSprite);

        for (int i = 0; i < route.Length; i++)
        {
            Landing landing = route[i];
            string name = "CavePlatform_" + (i + 1).ToString("00");
            GameObject baseFloor = NewObject(name, platforms, new Vector3(landing.x, landing.top, 0f));
            BoxCollider2D physics = baseFloor.AddComponent<BoxCollider2D>();
            physics.size = new Vector2(landing.width, .64f);
            physics.offset = new Vector2(0f, -.32f);
            physics.isTrigger = false;

            Sprite platformSprite = landing.wood ? wood : stone;
            float visualHeight = landing.wood ? 1.08f : 1.28f;
            CreateTopAlignedSurface("VisiblePlatform", baseFloor.transform, platformSprite,
                landing.x, landing.top, landing.width, visualHeight, 18);
        }
    }

    private GameObject CreatePlayer()
    {
        float spawnTop = route[0].top;
        GameObject player = NewObject("Player", gameplay, new Vector3(-2.2f, spawnTop + .05f, 0f));
        GameObject visual = SpawnVisualPrefab("PlayerVisual", "PlayerVisual", player.transform, player.transform.position);
        foreach (Collider2D extra in visual.GetComponentsInChildren<Collider2D>(true)) extra.enabled = false;
        foreach (SpriteRenderer s in visual.GetComponentsInChildren<SpriteRenderer>(true))
        {
            s.sortingLayerName = "Player";
            s.sortingOrder = 25;
            s.enabled = true;
            s.color = Color.white;
            if (GetCaveUnlitMaterial() != null) s.sharedMaterial = GetCaveUnlitMaterial();
        }
        Rigidbody2D body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 3f;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        CapsuleCollider2D physical = player.AddComponent<CapsuleCollider2D>();
        physical.size = new Vector2(.90f, 1.65f);
        physical.offset = new Vector2(0f, .82f);
        player.AddComponent<PlayerHealth>();
        PlayerController controller = player.AddComponent<PlayerController>();
        controller.moveSpeed = 5.6f;
        controller.jumpForce = 8.3f;
        controller.fallY = CaveFallY;
        // V42: on a retry after losing a life, HUD.Start may already have called
        // StartAttempt before this player existed; a hard 'false' here left the
        // cat frozen forever. Follow the real game state instead.
        controller.SetInputEnabled(GameManager.Instance != null && GameManager.Instance.IsPlaying);
        return player;
    }

    private void ConfigureCamera(Transform target)
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        CameraFollow follow = cam.GetComponent<CameraFollow>();
        if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.target = target;
        follow.offset = new Vector3(1.85f, 0f, 0f);
        follow.clampX = true;
        follow.minX = 1.85f;
        follow.maxX = 82f;
        follow.followY = false;
        follow.smoothSpeed = 5f;
        follow.SnapToTarget();
    }

    private void CreateGuideNpc()
    {
        Sprite npcSprite = LoadMap2Sprite(Map2GuideNpcSprite);
        if (npcSprite == null) return;

        float top = route[0].top;
        GameObject npc = NewObject("Map2_GuideNPC", gameplay, new Vector3(.5f, top, 0f));
        SpriteRenderer visual = CreateUniformSprite("GuideNPC_Visual", npc.transform, npcSprite,
            npc.transform.position + new Vector3(0f, 1.18f, 0f), 2.18f, 35, "Props", true, false);
        if (visual != null)
        {
            visual.sortingOrder = 35;
            // The V19 chibi NPC PNG has 112 transparent pixels below its boots
            // (out of 1519 image pixels). The old code aligned the RECTANGLE
            // rather than the visible feet, making him hover above the deck.
            const float transparentBottomRatio = 112f / 1519f;
            float paintedFeetY = visual.bounds.min.y +
                                  visual.bounds.size.y * transparentBottomRatio;
            // Sink boots just into the actual top of the collidable platform.
            float groundedFeetY = top - 0.045f;
            visual.transform.position += Vector3.up * (groundedFeetY - paintedFeetY);
        }

        BoxCollider2D trigger = npc.AddComponent<BoxCollider2D>();
        trigger.size = new Vector2(1.55f, 2.05f);
        trigger.offset = new Vector2(0f, 1.02f);
        trigger.isTrigger = true;

        Map2GuideDialogue npcDialog = npc.AddComponent<Map2GuideDialogue>();
        npcDialog.speaker = "THUYỀN TRƯỞNG RÂU TRẮNG";
        npcDialog.message = "Chào mừng đến Hang Động Kho Báu! Hãy thu thập đủ 20 đồng xu, vượt qua 3 thử thách toán và mở rương ở cuối hang.";
    }

    private void CreateWorldDecorations()
    {
        Sprite torchSprite = LoadMap2Sprite(Map2TorchSprite);
        float[] torchXs = { -3.4f, 22.7f, 41.4f, 60.6f, 79.8f, 88.9f };
        float[] torchTops = { route[0].top, route[4].top, route[7].top, route[9].top, route[12].top, route[12].top };
        for (int i = 0; i < torchXs.Length; i++)
        {
            SpriteRenderer torch = CreateUniformSprite("Torch_" + (i + 1).ToString("00"), decorations, torchSprite,
                new Vector3(torchXs[i], torchTops[i] + 1.14f, 0f), 2.27f, 31);
            if (torch != null)
            {
                Map2VisualPulse pulse = torch.gameObject.AddComponent<Map2VisualPulse>();
                pulse.speed = 2.5f;
                pulse.amplitude = .12f;
            }
        }
    }

    private void CreateCoins()
    {
        Sprite coinSprite = LoadMap2Sprite(Map2CoinSprite);
        for (int i = 0; i < coins.Length; i++)
        {
            Vector2 p = coins[i];
            GameObject coin = NewObject("Coin_" + (i + 1).ToString("00"), gameplay,
                new Vector3(p.x, p.y, 0f));
            SpriteRenderer art = CreateUniformSprite("CaveCoinArt", coin.transform, coinSprite,
                coin.transform.position, CoinTrail.SpriteHeight(CoinTrail.Map2CoinFill), 44);
            if (art != null)
            {
                Map2VisualPulse pulse = art.gameObject.AddComponent<Map2VisualPulse>();
                pulse.speed = 2.2f;
                pulse.amplitude = .12f;
            }
            CircleCollider2D pickup = coin.AddComponent<CircleCollider2D>();
            pickup.radius = CoinTrail.PickupRadius;
            pickup.isTrigger = true;
            coin.AddComponent<Coin>();
        }
    }

    private void CreateSlimes()
    {
        Sprite enemySprite = LoadMap2Sprite(Map2SlimeSprite);
        float[] xs = { 46.3f, 56.5f, 83.2f };
        float[] tops = { route[7].top, route[8].top, route[12].top };
        float[] patrolHalfWidths = { 1.35f, 1.45f, 1.55f };
        float[] patrolSpeeds = { 1.35f, 1.55f, 1.70f };
        for (int i = 0; i < xs.Length; i++)
        {
            GameObject enemy = NewObject("Slime_" + (i + 1).ToString("00"), gameplay,
                new Vector3(xs[i], tops[i] + .30f, 0f));
            SpriteRenderer art = CreateUniformSprite("CaveSlimeArt", enemy.transform, enemySprite,
                new Vector3(xs[i], tops[i] + .51f, 0f), 1.0f, 35);
            if (art != null)
            {
                Map2VisualPulse pulse = art.gameObject.AddComponent<Map2VisualPulse>();
                pulse.speed = 2.0f + 0.25f * i;
                pulse.amplitude = .12f;
            }
            CircleCollider2D zone = enemy.AddComponent<CircleCollider2D>();
            zone.radius = .50f;
            zone.isTrigger = true;
            EnemySlime slime = enemy.AddComponent<EnemySlime>();
            slime.ConfigurePatrol(patrolHalfWidths[i], patrolSpeeds[i]);
        }
    }

    private void CreateTraps()
    {
        Sprite spikes = LoadMap2Sprite(Map2SpikeSprite);
        float[] xs = { 51.7f, 60.3f };
        int[] landingIndices = { 8, 9 };
        for (int i = 0; i < xs.Length; i++)
        {
            float top = route[landingIndices[i]].top;
            GameObject trap = NewObject("CaveSpikes_" + (i + 1).ToString("00"), gameplay,
                new Vector3(xs[i], top + .27f, 0f));
            CreateUniformSprite("AmethystSpikes_Visual", trap.transform, spikes,
                new Vector3(xs[i], top + .29f, 0f), .58f, 38);
            BoxCollider2D hit = trap.AddComponent<BoxCollider2D>();
            hit.size = new Vector2(1.05f, .47f);
            hit.isTrigger = true;
            trap.AddComponent<Hazard>();
        }
    }

    private void CreateCheckpoint()
    {
        float top = route[7].top;
        GameObject save = NewObject("Checkpoint_02", gameplay,
            new Vector3(42.2f, top + .10f, 0f));
        SpriteRenderer art = CreateUniformSprite("CaveCheckpointArt", save.transform,
                LoadMap2Sprite(Map2CheckpointSprite), new Vector3(42.2f, top + 1.07f, 0f),
                2.1f, 39);
        if (art != null)
        {
            Map2VisualPulse pulse = art.gameObject.AddComponent<Map2VisualPulse>();
            pulse.speed = 1.35f;
            pulse.amplitude = .12f;
        }
        BoxCollider2D zone = save.AddComponent<BoxCollider2D>();
        zone.size = new Vector2(1.65f, 2.25f);
        zone.offset = new Vector2(0f, 1.03f);
        zone.isTrigger = true;
        Map2CheckpointTrigger trigger = save.AddComponent<Map2CheckpointTrigger>();
        trigger.SetRespawnPosition(new Vector3(42.2f, top + .12f, 0f));
    }

    private void CreateMathStations()
    {
        float[] stationXs = { 25.2f, 64.0f, 79.2f };
        float[] tops = { route[4].top, route[9].top, route[12].top };
        Sprite altar = LoadMap2Sprite(Map2MathPillarSprite);
        Sprite questionSign = LoadMap2Sprite(Map2QuestionSignSprite);
        Sprite[] titles = {
            LoadMap2Sprite(Map2ChallengeSign1Sprite),
            LoadMap2Sprite(Map2ChallengeSign2Sprite),
            LoadMap2Sprite(Map2ChallengeSign3Sprite)
        };

        for (int i = 0; i < 3; i++)
        {
            Transform station = NewObject("MathStation_0" + (i + 1), decorations,
                new Vector3(stationXs[i], tops[i], 0f)).transform;

            CreateUniformSprite("MathPillar", station, altar,
                station.position + new Vector3(0f, 1.44f, 0f), 2.85f, 40);

            CreateUniformSprite("Question_Left", station, questionSign,
                station.position + new Vector3(-2.25f, 1.30f, 0f), 1.80f, 44, "Props", true, false);
            CreateUniformSprite("Question_Right", station, questionSign,
                station.position + new Vector3(2.25f, 1.30f, 0f), 1.80f, 44, "Props", true, true);

            if (titles[i] != null)
            {
                CreateUniformSprite("ChallengeTitle", station, titles[i],
                    station.position + new Vector3(0f, 3.20f, 0f), 0.90f, 50, "Props", true, false);
            }

            GameObject trigger = NewObject("QuizTrigger_0" + (i + 1), gameplay,
                new Vector3(stationXs[i], tops[i] + 1.05f, 0f));
            BoxCollider2D zone = trigger.AddComponent<BoxCollider2D>();
            zone.size = new Vector2(4.2f, 2.4f); zone.isTrigger = true;
            QuizTrigger quiz = trigger.AddComponent<QuizTrigger>();
            quiz.difficulty = i + 1;
        }
    }

    private void ValidateRuntimeGeometry()
    {
        int validated = 0;
        foreach (Transform landing in platforms)
        {
            BoxCollider2D floor = landing.GetComponent<BoxCollider2D>();
            SpriteRenderer visible = landing.GetComponentInChildren<SpriteRenderer>();
            if (floor == null || visible == null || floor.isTrigger || !floor.enabled)
            {
                Debug.LogError("[Map2 Geometry] Missing solid floor/visible tile at " + landing.name);
                continue;
            }
            float topInset = visible.sprite.name.Contains("Wood") ? 114f / 422f : 23f / 490f;
            float paintedTop = visible.bounds.max.y - visible.bounds.size.y * topInset;
            if (Mathf.Abs(floor.bounds.max.y - paintedTop) > .03f)
                Debug.LogWarning("[Map2 Geometry] Visual top differs from collider top at " + landing.name);
            else validated++;
        }
        foreach (Collider2D decorCollider in decorations.GetComponentsInChildren<Collider2D>(true))
        {
            if (decorCollider.enabled && !decorCollider.isTrigger)
                Debug.LogError("[Map2 Geometry] Solid decorative collider: " + decorCollider.name);
        }
        if (validated != route.Length)
            Debug.LogWarning("[Map2 Geometry] Validated floors " + validated + "/" + route.Length + ". Final Play Mode verification still required.");
        else
            Debug.Log("[Map2 Geometry] " + validated + " visible floors aligned to physics collider tops.");
    }

    private void CreateFinalChest()
    {
        float top = route[12].top;
        GameObject chest = NewObject("Map2_FinalChest", gameplay, new Vector3(88.0f, top + .50f, 0f));
        SpriteRenderer art = CreateUniformSprite("CaveTreasureChestArt", chest.transform,
            LoadMap2Sprite(Map2ChestSprite), new Vector3(88.0f, top + .79f, 0f), 1.55f, 41);
        if (art != null)
        {
            Map2VisualPulse pulse = art.gameObject.AddComponent<Map2VisualPulse>();
            pulse.speed = 1.2f;
            pulse.amplitude = .08f;
        }
        BoxCollider2D hit = chest.AddComponent<BoxCollider2D>();
        hit.size = new Vector2(2f, 2f);
        hit.isTrigger = true;
        chest.AddComponent<Map2FinishChest>();
    }
}
