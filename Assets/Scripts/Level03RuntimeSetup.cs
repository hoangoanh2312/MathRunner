using UnityEngine;

// Final playable level. All solid terrain and every trigger are generated at runtime.
// Decorative masts/background have NO solid colliders. Map 1 remains untouched.
public sealed class Level03RuntimeSetup : MonoBehaviour
{
    private const float FallLimit = -8.5f;
    private const string AssetPath = "MathRunnerMap3/";
    private Transform world, floors, scenery, triggers;
    private static Material unlit;
    private static Sprite deckRimSprite;

    private struct Floor
    {
        public readonly float x, top, width;
        public Floor(float px, float py, float w) { x = px; top = py; width = w; }
    }

    // V26 movement: at 5.6 units/s and jumpForce 8.3, gravityScale 3,
    // equal-height range is approximately 3.16 units. Short platforms remain reachable.
    private static readonly Floor[] Route = {
        new Floor(1f,-3.55f,11f), new Floor(9.1f,-2.90f,3f),
        new Floor(13f,-2.50f,3.1f), new Floor(19f,-3.00f,9.5f),
        new Floor(26.5f,-2.35f,3f), new Floor(31.2f,-2.70f,3f),
        new Floor(38f,-3.35f,10f), new Floor(47f,-2.75f,4f),
        new Floor(52f,-2.90f,4f), new Floor(61f,-3.35f,12f),
        new Floor(70f,-2.60f,4f), new Floor(76f,-2.35f,4f),
        new Floor(84.5f,-3.25f,12f), new Floor(94f,-3.00f,6f),
        new Floor(104f,-3.25f,15f)
    };

    private static readonly Vector2[] CoinLocations = BuildCoinTrail();
    private static Vector2[] BuildCoinTrail()
    {
        var supports = new System.Collections.Generic.List<Bounds>();
        foreach (Floor floor in Route)
            supports.Add(new Bounds(new Vector3(floor.x, floor.top-.25f,0f), new Vector3(floor.width,.5f,0f)));
        return CoinTrail.Positions(supports, -1f, 109f);
    }

    private void Start()
    {
        if (GameObject.Find("Level03_RuntimeWorld") != null) { Destroy(this); return; }
        Map3CaptainSpirit.ResetLevelState();
        world = new GameObject("Level03_RuntimeWorld").transform;
        floors = CreateGroup("SolidDeckColliders");
        scenery = CreateGroup("NonCollidingShipScenery");
        triggers = CreateGroup("GameplayTriggers");

        SetupBackground();
        BuildFloors();
        GameObject player = BuildPlayer();
        SetupCamera(player.transform);
        BuildShipHullStructure();
        BuildGhostShipAmbience();
        BuildGhostShipGuide();
        BuildCoins();
        BuildEnemies();
        BuildHazards();
        BuildCheckpoint();
        BuildMathStations();
        BuildFinalChest();
        Physics2D.SyncTransforms();
        ValidateGeometry();
        GameManager.Instance?.ConfigureLevel(CoinLocations.Length, player.transform.position);
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health != null) HUDController.Instance?.SetHealth(health.CurrentHealth, health.MaxHealth);
        HUDController.Instance?.SetCoins(0, CoinLocations.Length);
        HUDController.Instance?.SetMathProgress(0, 3);
        HUDController.Instance?.SetScore(0);
        Debug.Log("[Map 3 V45] Haunted galleon art, clear deck silhouettes, roaming spectral captain with telegraphed glide.");
    }

    private Transform CreateGroup(string title)
    {
        GameObject go = new GameObject(title);
        go.transform.SetParent(world, false);
        return go.transform;
    }
    private static GameObject Make(string name, Transform parent, Vector3 position)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = position;
        return go;
    }
    private static Sprite Art(string name)
    {
        // Trim transparent margins through sprite UVs; original PNG bytes stay intact.
        if (name == "CaptainV30" || name == "DeckV30")
        {
            Texture2D texture = Resources.Load<Texture2D>(AssetPath + name);
            if (texture != null)
            {
                Rect region = name == "CaptainV30"
                    ? new Rect(25, 74, 1265, 1048) : new Rect(4, 175, 2165, 315);
                return Sprite.Create(texture, region, new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect);
            }
        }
        Sprite s = Resources.Load<Sprite>(AssetPath + name);
        if (s == null) Debug.LogError("[Map3] Missing PNG sprite: " + name);
        return s;
    }
    private static Material Unlit()
    {
        if (unlit != null) return unlit;
        Shader sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (sh == null) sh = Shader.Find("Sprites/Default");
        if (sh == null) { Debug.LogError("[Map3] Missing unlit shader"); return null; }
        unlit = new Material(sh) { name = "Map3_GhostShip_Unlit" };
        return unlit;
    }
    private static SpriteRenderer DrawSprite(string name, Transform parent, Sprite sprite,
        Vector3 center, float height, int order, string layer = "Props")
    {
        if (sprite == null) return null;
        GameObject obj = Make(name, parent, center);
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingLayerName = layer;
        sr.sortingOrder = order;
        sr.sharedMaterial = Unlit();
        float sz = height / Mathf.Max(.01f, sprite.bounds.size.y);
        sr.transform.localScale = Vector3.one * sz;
        return sr;
    }
    private static SpriteRenderer StandingSprite(string name, Transform parent, Sprite sprite,
        float px, float floorTop, float visualHeight, int order)
    {
        SpriteRenderer sr = DrawSprite(name, parent, sprite,
            new Vector3(px, floorTop + visualHeight * .5f, 0f), visualHeight, order);
        if (sr != null) sr.transform.position += Vector3.up * (floorTop - .055f - sr.bounds.min.y);
        return sr;
    }
    private void SetupBackground()
    {
        Camera cam = Camera.main;
        if (cam == null) { Debug.LogError("[Map3] Scene must have Main Camera"); return; }
        cam.orthographic = true;
        cam.orthographicSize = 5.3f;
        cam.transform.position = new Vector3(2.1f, 0f, -10f);
        cam.backgroundColor = new Color(.045f, .085f, .15f);
        Sprite sprite = Art("HauntedGalleonV45");
        if (sprite == null) return;
        SpriteRenderer bg = DrawSprite("GhostShip_MoonlitSea", cam.transform, sprite,
            cam.transform.position + new Vector3(0, 0, 20f), 12.5f, -150, "Background");
        if (bg != null)
        {
            float targetWidth = cam.orthographicSize * 2f * Mathf.Max(1.5f, cam.aspect) * 1.18f;
            float s = Mathf.Max(12.5f / Mathf.Max(.01f, sprite.bounds.size.y),
                                targetWidth / Mathf.Max(.01f, sprite.bounds.size.x));
            bg.transform.localScale = Vector3.one * s;
            bg.color = new Color(.88f, .92f, 1f, 1f);
            bg.gameObject.AddComponent<BackgroundFollower>().Configure(cam);
        }
        Sprite mist = Art("GhostSeaMist_2026");
        if (mist != null)
        {
            // Background layers are children of the moving camera, with no colliders.
            for (int i = 0; i < 3; i++)
            {
                SpriteRenderer fog = DrawSprite("MoonlitSea_Mist_" + i, cam.transform, mist,
                    cam.transform.position + new Vector3((i - 1) * 7.2f, -3.8f, 22f),
                    1.32f, -138, "Background");
                if (fog != null)
                {
                    fog.color = new Color(.62f, .92f, 1f, .28f);
                    Map3AtmospherePulse pulse = fog.gameObject.AddComponent<Map3AtmospherePulse>();
                    pulse.verticalAmplitude = .07f;
                    pulse.alphaAmplitude = .13f;
                    pulse.speed = .35f + i * .17f;
                }
            }
        }
    }
    private void BuildFloors()
    {
        Sprite wood = Art("DeckV30");
        for (int i = 0; i < Route.Length; i++)
        {
            Floor section = Route[i];
            GameObject deck = Make("GhostDeck_" + (i+1).ToString("00"), floors,
                new Vector3(section.x, section.top, 0f));
            BoxCollider2D collider = deck.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(section.width, .65f);
            collider.offset = new Vector2(0f, -.325f);
            collider.isTrigger = false;
            SpriteRenderer sr = DrawSprite("VisibleDeck", deck.transform, wood,
                new Vector3(section.x, section.top - .67f, 0f), 1.36f, 19, "Ground");
            if (sr != null)
            {
                // Artwork top and solid surface must coincide.
                float widthScale = section.width / Mathf.Max(.01f, wood.bounds.size.x);
                float heightScale = 1.36f / Mathf.Max(.01f, wood.bounds.size.y);
                sr.transform.localScale = new Vector3(widthScale, heightScale, 1f);
                sr.transform.position = new Vector3(section.x,
                    section.top - .5f * wood.bounds.size.y * heightScale + .045f, 0f);
                sr.color = new Color(.80f, .84f, .89f, 1f);
            }
            DrawVisibleDeckRim(deck.transform, section);
        }
    }

    // Thin cyan-lit trim indicates the actual walkable collider top.
    // Pure SpriteRenderer with no collider: gameplay geometry is unchanged.
    private static void DrawVisibleDeckRim(Transform parent, Floor floor)
    {
        if (deckRimSprite == null)
        {
            Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            texture.SetPixels(new [] { Color.white, Color.white, Color.white, Color.white });
            texture.filterMode = FilterMode.Bilinear;
            texture.Apply();
            deckRimSprite = Sprite.Create(texture, new Rect(0, 0, 2, 2),
                new Vector2(.5f, .5f), 2f);
        }
        GameObject marker = Make("WalkableDeckEdge_V27", parent,
            new Vector3(floor.x, floor.top + .018f, 0f));
        SpriteRenderer rim = marker.AddComponent<SpriteRenderer>();
        rim.sprite = deckRimSprite;
        rim.sortingLayerName = "Ground";
        rim.sortingOrder = 23;
        rim.sharedMaterial = Unlit();
        rim.color = new Color(1f, .73f, .32f, .9f);
        marker.transform.localScale = new Vector3(floor.width, .08f, 1f);
    }
    private GameObject BuildPlayer()
    {
        Floor start = Route[0];
        GameObject actor = Make("Player", triggers, new Vector3(-3.0f, start.top + .06f, 0f));
        GameObject prefab = Resources.Load<GameObject>("MathRunnerMap2/PlayerVisual");
        if (prefab == null) Debug.LogError("[Map3] Missing PlayerVisual.prefab from Map2 resources");
        else
        {
            GameObject vis = Instantiate(prefab, actor.transform);
            vis.name = "PlayerVisual";
            vis.transform.localPosition = Vector3.zero;
            foreach (SpriteRenderer sr in vis.GetComponentsInChildren<SpriteRenderer>(true))
            {
                sr.sortingLayerName = "Player";
                sr.sortingOrder = 30;
                sr.enabled = true;
                sr.color = Color.white;
                if (Unlit() != null) sr.sharedMaterial = Unlit();
            }
            foreach (Collider2D c in vis.GetComponentsInChildren<Collider2D>(true)) c.enabled = false;
        }
        Rigidbody2D rb = actor.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        CapsuleCollider2D solid = actor.AddComponent<CapsuleCollider2D>();
        solid.size = new Vector2(.9f, 1.65f);
        solid.offset = new Vector2(0f, .82f);
        actor.AddComponent<PlayerHealth>();
        PlayerController controller = actor.AddComponent<PlayerController>();
        controller.moveSpeed = 5.6f;
        controller.jumpForce = 8.3f;
        controller.fallY = FallLimit;
        // V42: on a retry after losing a life, HUD.Start may already have called
        // StartAttempt before this player existed; a hard 'false' here left the
        // cat frozen forever. Follow the real game state instead.
        controller.SetInputEnabled(GameManager.Instance != null && GameManager.Instance.IsPlaying);
        return actor;
    }
    private static void SetupCamera(Transform player)
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        CameraFollow follow = cam.GetComponent<CameraFollow>();
        if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.target = player;
        follow.offset = new Vector3(2f, 0f, 0f);
        follow.clampX = true;
        follow.minX = 1.5f;
        follow.maxX = 103f;
        follow.followY = false;
        follow.minY = -.6f;
        follow.maxY = 1.1f;
        follow.smoothSpeed = 5f;
        follow.teleportSnapDistance = 12f;
        follow.ConfigureHorizontal(player, 0f, 2f);
    }
    private void BuildGhostShipScenery()
    {
        Sprite mast = Art("GhostMast_TatteredSails");
        // All decorative objects are visual only, not in the solid-collider group.
        float[] mastX = { 8f, 37f, 62f, 93f };
        for (int i=0; i<mastX.Length; i++)
            DrawSprite("GhostMast_" + i, scenery, mast,
                new Vector3(mastX[i], -.6f, 0f), 8.7f, 2);
        Sprite crown = Art("GhostPirateCrown");
        DrawSprite("CaptainCabinCrest", scenery, crown,
            new Vector3(91.2f, -.2f, 0f), 1.0f, 12);
    }
    // Massive submerged hull, spectral portholes and a stern cabin set Map 3
    // apart from the cave of Map 2. All are background sprites with zero physics.
    private void BuildShipHullStructure()
    {
        Sprite hull = Art("GhostHullV25");
        Sprite portal = Art("GhostCabinV25");
        for (int i = 0; i < Route.Length; i++)
        {
            Floor floor = Route[i];
            SpriteRenderer body = DrawSprite("HauntedHullBelowDeck_" + i,
                scenery, hull, new Vector3(floor.x, floor.top - 2.17f, 0f),
                4.1f, 5, "Props");
            if (body != null)
            {
                body.transform.localScale = new Vector3(
                    floor.width / Mathf.Max(.01f, hull.bounds.size.x),
                    4.1f / Mathf.Max(.01f, hull.bounds.size.y), 1f);
                body.color = new Color(.55f, .64f, .76f, .93f);
            }
        }
        // Captain's cabin dominates the final battle, visually distinct from
        // the floating platforms and cave structures of previous levels.
        // The painted galleon supplies the cabin, sails and rigging as one coherent layer.
    }

    // V26: three separate "districts" make this last level clearly a SHIP,
    // not a second cave: broken forecastle, haunted cannon deck, and captain's stern.
    // All added objects are behind the playable character and have no colliders.
    private void BuildHauntedShipDistricts()
    {
        Sprite cabin = Art("GhostCabinV25");
        Sprite hull = Art("GhostHullV25");
        Sprite mast = Art("GhostMast_TatteredSails");
        Sprite wheel = Art("GhostHelmWheel_2026");
        Sprite crown = Art("GhostPirateCrown");
        DrawSprite("ACT1_BrokenBow", scenery, hull, new Vector3(9.6f, -4.95f, 0f), 4.3f, 2);
        DrawSprite("ACT1_GhostLookout", scenery, mast, new Vector3(16.8f, -.2f, 0f), 6.9f, 0);
        DrawSprite("ACT2_CursedGunDeck", scenery, cabin, new Vector3(48f, -.75f, 0f), 5.9f, -1);
        DrawSprite("ACT2_MidshipMast", scenery, mast, new Vector3(66.0f, -.25f, 0f), 7.0f, 0);
        DrawSprite("ACT3_CaptainStern", scenery, cabin, new Vector3(96.5f, -.85f, 0f), 7.3f, 1);
        StandingSprite("ACT3_CaptainWheel", scenery, wheel, 105f, Route[14].top, 1.6f, 10);
        DrawSprite("ACT3_CursedCrown", scenery, crown, new Vector3(101.3f, 2.28f, 0f), 1.2f, 9);
    }

    // Visual-only map redesign. Deck railings, lanterns, banners and the helm
    // are deliberately outside SolidDeckColliders. Nothing here blocks jumps.
    private void BuildGhostShipAmbience()
    {
        Sprite railing = Art("GhostShipRailing_2026");
        Sprite lantern = Art("GhostLantern_2026");
        Sprite banner = Art("GhostPirateBanner_2026");
        Sprite wheel = Art("GhostHelmWheel_2026");
        Sprite mist = Art("GhostSeaMist_2026");
        for (int i = 0; i < Route.Length; i++)
        {
            Floor section = Route[i];
            // Rails are behind the player and do not cover the playable top edge.
            if (railing != null && section.width >= 4.0f)
            {
                SpriteRenderer rail = DrawSprite("Moonlight_Railing_" + i, scenery, railing,
                    new Vector3(section.x, section.top + .62f, 0), 1.20f, 3);
                if (rail != null)
                {
                    rail.transform.localScale = new Vector3(
                        section.width / Mathf.Max(.01f, railing.bounds.size.x),
                        1.20f / Mathf.Max(.01f, railing.bounds.size.y), 1f);
                    rail.color = new Color(.52f, .65f, .72f, .75f);
                }
            }
            if (mist != null && i % 2 == 0)
            {
                SpriteRenderer seaFog = DrawSprite("DeckFog_" + i, scenery, mist,
                    new Vector3(section.x, section.top - 1.18f, 0), .62f, 4);
                if (seaFog != null)
                {
                    seaFog.color = new Color(.70f, .84f, 1f, .22f);
                    Map3AtmospherePulse pulse = seaFog.gameObject.AddComponent<Map3AtmospherePulse>();
                    pulse.speed = .43f + i * .06f;
                    pulse.verticalAmplitude = .10f;
                    pulse.alphaAmplitude = .11f;
                }
            }
        }
        float[] lamps = { 4.5f, 16.7f, 28f, 43f, 54f, 68f, 90f, 101f };
        int[] lampDecks = { 0, 3, 4, 6, 8, 9, 12, 14 };
        for (int i = 0; i < lamps.Length; i++)
        {
            SpriteRenderer sr = StandingSprite("EtherealLantern_" + i, scenery,
                lantern, lamps[i], Route[lampDecks[i]].top, 2.30f, 16);
            if (sr != null)
            {
                Map3VisualAccents.AddGlow(scenery, new Vector3(lamps[i], Route[lampDecks[i]].top + 1.3f, 0f),
                    new Vector2(2.2f, 2.5f), new Color(1f, .65f, .22f, .18f), 12);
                // Lantern chain fixed to the ship, subtle light flicker only.
                Map3AtmospherePulse pulse = sr.gameObject.AddComponent<Map3AtmospherePulse>();
                pulse.verticalAmplitude = .01f;
                pulse.alphaAmplitude = .07f;
                pulse.speed = 1.0f + i * .17f;
            }
        }
        // V45: tattered Jolly Roger on a real pole standing on the deck (was a
        // flat pennant floating in the sky). Behind the player, waving.
        float[] banners = { 39.4f, 95.2f };
        int[] bannerDecks = { 6, 13 };
        Sprite[] waving = Map3FlagWave.Frames;
        for (int i=0; i<banners.Length; i++)
        {
            Sprite first = waving != null ? waving[0] : banner;
            SpriteRenderer flag = StandingSprite("GhostCaptainFlag_" + i, scenery, first,
                banners[i], Route[bannerDecks[i]].top, 4.4f, 6);
            if (flag == null) continue;
            // The pole sits at 11.5% of the frame width; put it on the chosen x.
            flag.transform.position += Vector3.right * (flag.bounds.size.x * (.5f - .115f));
            flag.color = new Color(.86f, .9f, .97f, 1f);
            if (waving != null) flag.gameObject.AddComponent<Map3FlagWave>();
            Map3VisualAccents.AddGlow(scenery, new Vector3(banners[i], Route[bannerDecks[i]].top + 4.35f, 0f),
                new Vector2(.9f, .9f), new Color(.45f, 1f, .95f, .35f), 5);
        }
        StandingSprite("CaptainHelm", scenery, wheel, 102.8f, Route[14].top, 1.65f, 18);
    }

    // Separate non-solid guide from the encounter and scenery; dialogue appears once.
    private void BuildGhostShipGuide()
    {
        float x = -.4f, deckTop = Route[0].top;
        GameObject guide = Make("GhostShip_GuideNPC", triggers,
            new Vector3(x, deckTop, 0f));
        Sprite guideArt = Map3CharacterSprites.Navigator;
        SpriteRenderer visual = StandingSprite("GhostShip_GuideArt", guide.transform,
            guideArt, x, deckTop, 2.05f, 36);
        if (visual != null)
        {
            // Existing guide art has transparent pixels under the feet.
            visual.transform.position += Vector3.up * .01f;
            visual.color = Color.white;
        }
        BoxCollider2D area = guide.AddComponent<BoxCollider2D>();
        area.size = new Vector2(1.55f, 2.1f);
        area.offset = new Vector2(0f, 1.02f);
        area.isTrigger = true;
        Map3GuideDialogue dialogue = guide.AddComponent<Map3GuideDialogue>();
        dialogue.speaker = "HỒN MA NGƯỜI DẪN ĐƯỜNG";
        dialogue.message = "Thu đủ 20 xu dọc tàu và giải 3 trạm toán. Dùng ←/→ để đi, SPACE để nhảy, Q để chém. Nhấn B để mua đồ. Hạ Thuyền Trưởng Ma rồi chạm vào rương cuối. Câu khó thưởng đến 110 vàng. Mua đồ trước khi tới boss vì shop khóa khi đang đánh; khi boss giơ kiếm, lùi để né.";
    }

    private void BuildCoins()
    {
        Sprite coin = Resources.Load<Sprite>("MathRunnerUI/Coin");
        for (int i=0; i<CoinLocations.Length; i++)
        {
            Vector2 pt = CoinLocations[i];
            GameObject obj = Make("GhostCoin_"+(i+1).ToString("00"), triggers,
                new Vector3(pt.x,pt.y,0f));
            SpriteRenderer sr = DrawSprite("CoinArt", obj.transform, coin,
                obj.transform.position, CoinTrail.SpriteHeight(CoinTrail.Map3CoinFill), 43);
            if (sr != null) { Map2VisualPulse pulse = sr.gameObject.AddComponent<Map2VisualPulse>(); pulse.speed=2.2f; pulse.amplitude=.12f; }
            CircleCollider2D collider = obj.AddComponent<CircleCollider2D>();
            collider.radius = CoinTrail.PickupRadius;
            collider.isTrigger = true;
            obj.AddComponent<Coin>();
        }
    }
    private void BuildEnemies()
    {
        Sprite ghost = Map3CharacterSprites.Deckhand;
        float[] x = { 41f, 65.0f, 73.3f };
        float[] top = { Route[6].top, Route[9].top, Route[11].top };
        for (int i=0;i<x.Length;i++)
        {
            GameObject enemy = Make("GhostCrew_"+(i+1).ToString("00"),triggers,
                new Vector3(x[i], top[i]+.47f, 0f));
            SpriteRenderer art = DrawSprite("SpecterArt",enemy.transform,ghost,
                new Vector3(x[i],top[i]+.72f,0f), 1.27f, 38);
            if (art!=null) { Map2VisualPulse pulse=art.gameObject.AddComponent<Map2VisualPulse>();pulse.speed=3f; }
            CircleCollider2D zone = enemy.AddComponent<CircleCollider2D>();
            zone.radius=.55f; zone.isTrigger=true;
            EnemySlime enemyLogic = enemy.AddComponent<EnemySlime>();
            enemyLogic.ConfigurePatrol(.85f + i * .12f, 1.35f + i * .37f);
            enemyLogic.ConfigureVisualFacing(true);
            // Progressively tougher ghosts. Each needs multiple real sword hits.
            enemyLogic.ConfigureCombat(i == 0 ? 3 : i == 1 ? 6 : 9, 65 + i * 35);
            EnemyHealthBar2D bar = enemy.AddComponent<EnemyHealthBar2D>();
            bar.SetHeight(1.52f);
            bar.SetWidth(.82f);
            bar.UpdateHealth(enemyLogic.CurrentHealth, enemyLogic.MaxHealth);
        }
        // Captain requires multiple successful sword strikes; damage upgrades matter.
        float captainX=87f, captainTop=Route[12].top;
        GameObject captain=Make("GhostCaptain_FinalEncounter",triggers,
            new Vector3(captainX,captainTop+.50f,0f));
        SpriteRenderer capArt=DrawSprite("GhostCaptainArt", captain.transform,
            Map3CharacterSprites.CaptainPose(0),
            new Vector3(captainX,captainTop,0f),4.0f,41);
        if (capArt != null) capArt.flipX = false;
        CircleCollider2D capZone=captain.AddComponent<CircleCollider2D>();
        capZone.radius=.85f; capZone.isTrigger=true;
        EnemySlime logic=captain.AddComponent<EnemySlime>();
        logic.ConfigurePatrol(1.5f, 2.1f);
        logic.ConfigureCombat(35, 400);
        EnemyHealthBar2D bossBar = captain.AddComponent<EnemyHealthBar2D>();
        bossBar.SetHeight(3.95f);
        bossBar.SetWidth(2.9f);
        bossBar.SetBossStyle();
        bossBar.UpdateHealth(logic.CurrentHealth, logic.MaxHealth);
        Map3VisualAccents.AddGlow(captain.transform, new Vector3(0f, 1.1f, 0f),
            new Vector2(3.4f, 3.8f), new Color(.58f, .25f, 1f, .22f), 39);
        captain.AddComponent<Map3CaptainSpirit>();
        captain.AddComponent<Map3BossAura>();
    }
    private void BuildHazards()
    {
        Sprite spike=Art("GhostSpikes");
        float[] xs={37f,62.5f,82.1f};
        int[] idx={6,9,12};
        for (int i=0;i<xs.Length;i++)
        {
            float top=Route[idx[i]].top;
            GameObject trap=Make("GhostSpikes_"+(i+1).ToString("00"),triggers,
                new Vector3(xs[i],top+.22f,0f));
            DrawSprite("SpikeArt",trap.transform,spike,
                new Vector3(xs[i],top+.30f,0f),.65f,42);
            BoxCollider2D hit=trap.AddComponent<BoxCollider2D>();
            hit.size=new Vector2(1.18f,.45f);
            hit.isTrigger=true;
            trap.AddComponent<Hazard>();
        }
    }
    private void BuildCheckpoint()
    {
        float x=57.5f, top=Route[9].top;
        GameObject checkpoint=Make("GhostShip_Checkpoint",triggers,
            new Vector3(x,top+.10f,0f));
        SpriteRenderer art=StandingSprite("CheckpointFlag",checkpoint.transform,
            Art("GhostCheckpoint"),x,top,2.05f,40);
        if (art !=null) art.gameObject.AddComponent<Map2VisualPulse>();
        BoxCollider2D zone=checkpoint.AddComponent<BoxCollider2D>();
        zone.size=new Vector2(1.55f,2.12f);
        zone.offset=new Vector2(0f,1.05f);
        zone.isTrigger=true;
        Map2CheckpointTrigger save=checkpoint.AddComponent<Map2CheckpointTrigger>();
        save.SetRespawnPosition(new Vector3(x,top+.08f,0f));
    }
    private void BuildMathStations()
    {
        float[] x={20.2f,60.3f,94.1f};
        int[] idx={3,9,13};
        Sprite altar=Art("GhostMathAltar");
        for (int i=0;i<3;i++)
        {
            float top=Route[idx[i]].top;
            StandingSprite("MathAltar_0"+(i+1),scenery,altar,x[i],top,2.38f,39);
            GameObject trigger=Make("QuizTrigger_0"+(i+1),triggers,
                new Vector3(x[i],top+1.05f,0f));
            BoxCollider2D area=trigger.AddComponent<BoxCollider2D>();
            area.size=new Vector2(4.2f,2.4f); area.isTrigger=true;
            QuizTrigger quiz=trigger.AddComponent<QuizTrigger>();
            quiz.difficulty=i+1;
        }
    }
    private void BuildFinalChest()
    {
        float x=107.3f, top=Route[14].top;
        GameObject chest=Make("LegendaryFinalChest",triggers,
            new Vector3(x,top+.50f,0f));
        StandingSprite("LegendaryChestArt",chest.transform,
            Art("GhostLegendChest"),x,top,1.57f,42);
        BoxCollider2D area=chest.AddComponent<BoxCollider2D>();
        area.size=new Vector2(4.8f,2.8f);area.offset=new Vector2(0f,.53f);area.isTrigger=true;
        Map3VisualAccents.AddGlow(chest.transform, new Vector3(0f, .45f, 0f),
            new Vector2(3.8f, 3.3f), new Color(1f, .67f, .16f, .32f), 37);
        chest.AddComponent<Map3FinalChest>();
    }
    private void ValidateGeometry()
    {
        int aligned=0;
        foreach (Transform piece in floors)
        {
            BoxCollider2D solid=piece.GetComponent<BoxCollider2D>();
            SpriteRenderer sr=piece.GetComponentInChildren<SpriteRenderer>();
            if (solid==null||sr==null||solid.isTrigger)
            { Debug.LogError("[Map3 Geometry] Missing solid collidable visible deck: "+piece.name); continue; }
            if (Mathf.Abs(solid.bounds.max.y-sr.bounds.max.y)<.15f) aligned++;
            else Debug.LogWarning("[Map3 Geometry] Collider / artwork top mismatch: "+piece.name);
        }
        foreach (Collider2D c in scenery.GetComponentsInChildren<Collider2D>(true))
            if (!c.isTrigger && c.enabled) Debug.LogError("[Map3 Geometry] Solid decor collider: "+c.name);
        if (aligned != Route.Length)
            Debug.LogWarning("[Map3 Geometry] Validated "+aligned+"/"+Route.Length+" decks. Inspect in Unity Play Mode.");
        else Debug.Log("[Map3 Geometry] 15/15 deck tops aligned with colliders (runtime geometry validation).");
    }
}
