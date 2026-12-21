using UnityEngine;

public class Level01RuntimeSetup : MonoBehaviour
{
    private void Start()
    {
        SetupBackground();
        SetupCamera();
        SetupPlayer();
        Camera.main?.GetComponent<CameraFollow>()?.SnapToTarget();
        NormalizeWalkableColliders();

        SetupSlimes();
        SetupHazards();
        SetupCheckpoint();
        SetupFinishChest();
        TuneBeginnerJumpRoute();
        ExtendStartArea();
        MakeWalkableSurfacesVisible();
        Physics2D.SyncTransforms();
        int totalCoins = SetupCoins();
        NormalizeStationDecor();
        // Gameplay is mandatory; decoration must never prevent the quiz triggers
        // or coin totals from being initialized.
        SetupQuizTriggers();
        try
        {
            SetupQuizPlazas();
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning("[MathRunner] Decorative math signs could not load; quiz triggers remain usable. " + exception.Message);
        }
        ArrangeStationaryNPCs();
        NormalizeMathStationColliders();

        GameObject player = GameObject.Find("Player");
        GameManager.Instance?.ConfigureLevel(totalCoins,
            player != null ? player.transform.position : new Vector3(-7f, -3.9f, 0f));
        HUDController.Instance?.SetCoins(0, totalCoins);
        HUDController.Instance?.SetScore(0);
        Debug.Log("[MathRunner] MAP 1 READY: " + totalCoins + " coins, 3 math stations, final chest locked until all are solved.");
    }

    // Reassert the intended collision tops from V7. Some scene/prefab overrides
    // had drifted away from the visible planks, so the colliders are authoritative.
    // Decoration never receives solid physics: the player can stand only on these
    // walkable surfaces, not on a banner, question marker, crystal, or NPC.
    private static void NormalizeWalkableColliders()
    {
        string[] names = {
            "Ground_Start", "Platform_Wood_01", "Platform_Wood_02",
            "Floating_Grass_01", "Floating_Grass_02", "Floating_Grass_03",
            "Ground_Slime", "Ground_Hazards", "Ground_Checkpoint",
            "Bridge_Left", "Bridge_Right", "Ground_NPC", "Ground_Final"
        };
        Vector2[] sizes = {
            new Vector2(16f, 1.5f), new Vector2(6f, 0.65f), new Vector2(4f, 0.55f),
            new Vector2(3.5f, 0.5f), new Vector2(3.2f, 0.5f), new Vector2(3.5f, 0.5f),
            new Vector2(9f, 1.5f), new Vector2(7f, 1.5f), new Vector2(4f, 0.8f),
            new Vector2(4f, 0.55f), new Vector2(4f, 0.55f), new Vector2(10f, 1.5f),
            new Vector2(6f, 1.5f)
        };
        Vector2[] offsets = {
            new Vector2(0f, -0.669f), new Vector2(0f, -0.25f), new Vector2(0f, 0.565f),
            new Vector2(0f, 0.3415f), new Vector2(0f, 0.296f), new Vector2(0f, 0.3415f),
            new Vector2(0f, 0.122f), new Vector2(0f, -0.669f), new Vector2(0f, 0.1005f),
            new Vector2(0f, 0.625f), new Vector2(0f, 0.625f), new Vector2(0f, -0.669f),
            new Vector2(0f, -0.1585f)
        };

        for (int i = 0; i < names.Length; i++)
        {
            GameObject surface = GameObject.Find(names[i]);
            if (surface == null) continue;

            BoxCollider2D floor = surface.GetComponent<BoxCollider2D>();
            if (floor == null) floor = surface.AddComponent<BoxCollider2D>();
            foreach (Collider2D extra in surface.GetComponents<Collider2D>())
            {
                if (extra != floor) extra.enabled = false;
            }

            floor.size = sizes[i];
            floor.offset = offsets[i];
            floor.isTrigger = false;
            floor.enabled = true;
        }
        Physics2D.SyncTransforms();
    }

    private static void NormalizeMathStationColliders()
    {
        for (int i = 1; i <= 3; i++)
        {
            GameObject station = GameObject.Find("MathStation_0" + i);
            if (station == null) continue;
            foreach (Collider2D collider in station.GetComponentsInChildren<Collider2D>(true))
            {
                // A quiz station is an interaction zone handled by QuizTrigger,
                // not a stack of invisible platforms the player can stand on.
                collider.enabled = false;
            }
        }
    }

    // Map 1 is the tutorial level. The source scene contained a 1.67-unit
    // vertical jump, almost the entire jump height at gravityScale=3. Reduce
    // successive rises to approximately 0.8-1.1 units without changing the
    // movement physics or horizontal level design.
    private static void TuneBeginnerJumpRoute()
    {
        string[] names = {
            "Platform_Wood_02", "Floating_Grass_01",
            "Floating_Grass_02", "Floating_Grass_03"
        };
        float[] walkableTopY = { -2.35f, -1.25f, -0.35f, -1.15f };
        for (int i = 0; i < names.Length; i++)
        {
            GameObject go = GameObject.Find(names[i]);
            Collider2D floor = go != null ? go.GetComponent<Collider2D>() : null;
            if (floor == null) continue;
            float adjustment = walkableTopY[i] - floor.bounds.max.y;
            go.transform.position += Vector3.up * adjustment;
            Physics2D.SyncTransforms();
        }
    }

    private static void SetupBackground()
    {
        Camera camera = Camera.main;
        if (camera == null)
        {
            return;
        }

        SpriteRenderer[] renderers = FindObjectsByType<SpriteRenderer>();
        SpriteRenderer chosen = null;

        foreach (SpriteRenderer renderer in renderers)
        {
            if (renderer.sprite == null || renderer.sprite.texture == null)
            {
                continue;
            }

            if (!renderer.sprite.texture.name.Contains("PirateIsland_Background"))
            {
                continue;
            }

            if (renderer.gameObject.name == "PirateIsland_Background")
            {
                chosen = renderer;
                break;
            }

            if (chosen == null)
            {
                chosen = renderer;
            }
        }

        if (chosen == null)
        {
            return;
        }

        foreach (SpriteRenderer renderer in renderers)
        {
            if (renderer == chosen || renderer.sprite == null || renderer.sprite.texture == null)
            {
                continue;
            }

            if (renderer.sprite.texture.name.Contains("PirateIsland_Background"))
            {
                renderer.enabled = false;
            }
        }

        chosen.gameObject.SetActive(true);
        chosen.enabled = true;
        chosen.transform.SetParent(camera.transform, false);
        BackgroundFollower follower = chosen.GetComponent<BackgroundFollower>();
        if (follower == null)
        {
            follower = chosen.gameObject.AddComponent<BackgroundFollower>();
        }
        follower.Configure(camera);
    }

    private static void SetupCamera()
    {
        Camera camera = Camera.main;
        GameObject player = GameObject.Find("Player");
        if (camera == null || player == null)
        {
            return;
        }

        CameraFollow follow = camera.GetComponent<CameraFollow>();
        if (follow == null)
        {
            follow = camera.gameObject.AddComponent<CameraFollow>();
        }

        follow.target = player.transform;
        follow.smoothSpeed = 5f;
        follow.offset = new Vector3(2f, 0f, 0f);
        follow.clampX = true;
        follow.minX = -6f;
        follow.maxX = 67f;
        follow.followY = false;
        follow.SnapToTarget();
    }

    private static void SetupPlayer()
    {
        GameObject player = GameObject.Find("Player");
        if (player == null)
        {
            return;
        }

        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        if (body == null)
        {
            body = player.AddComponent<Rigidbody2D>();
        }
        body.gravityScale = 3f;
        body.freezeRotation = true;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;

        if (player.GetComponent<Collider2D>() == null)
        {
            CapsuleCollider2D capsule = player.AddComponent<CapsuleCollider2D>();
            capsule.size = new Vector2(0.9f, 1.65f);
            capsule.offset = new Vector2(0f, 0.82f);
        }

        PlayerController controller = player.GetComponent<PlayerController>();
        if (controller == null)
        {
            controller = player.AddComponent<PlayerController>();
        }
        controller.moveSpeed = 5.6f;
        controller.jumpForce = 8.3f;
        controller.fallY = -8.25f;
        // Make Map 1 use the same Pirate Cat visual as Maps 2 and 3.
        // Repair accidental prefab/sprite overrides from an older scene version.
        Transform visual = player.transform.Find("PlayerVisual");
        if (visual != null)
        {
            visual.localPosition = new Vector3(0f, -.005f, 0f);
            visual.localRotation = Quaternion.identity;
            visual.localScale = Vector3.one;
            SpriteRenderer sprite = visual.GetComponent<SpriteRenderer>();
            if (sprite != null)
            {
                sprite.enabled = true;
                sprite.color = Color.white;
                sprite.sortingLayerName = "Player";
                sprite.sortingOrder = 32;
            }
            Animator animator = visual.GetComponent<Animator>();
            if (animator != null && animator.isActiveAndEnabled)
                animator.Play("Player_Idle", 0, 0f);
        }
        player.transform.position = new Vector3(-7f, -3.9f, 0f);
        body.linearVelocity = Vector2.zero;
        controller.VerifySpawnVisual();

        if (player.GetComponent<PlayerHealth>() == null)
        {
            player.AddComponent<PlayerHealth>();
        }
    }

    private static int SetupCoins()
    {
        Sprite sprite = null;
        Material material = null;
        for (int i = 1; i <= 8; i++)
        {
            GameObject old = GameObject.Find($"Coin_{i:00}");
            if (old == null) continue;
            SpriteRenderer art = old.GetComponentInChildren<SpriteRenderer>();
            if (art != null && sprite == null) { sprite=art.sprite; material=art.sharedMaterial; }
            old.SetActive(false);
        }
        if (sprite == null) { Debug.LogError("[V35] Missing Map 1 coin art"); return 0; }
        string[] names = { "Ground_Start", "Platform_Wood_01", "Platform_Wood_02", "Floating_Grass_01",
            "Floating_Grass_02", "Floating_Grass_03", "Ground_Slime", "Ground_Hazards", "Ground_Checkpoint",
            "Bridge_Left", "Bridge_Right", "Ground_NPC", "Ground_Final" };
        var floors = new System.Collections.Generic.List<Bounds>();
        foreach (string name in names)
        {
            Collider2D floor = GameObject.Find(name)?.GetComponent<Collider2D>();
            if (floor != null && floor.enabled && !floor.isTrigger) floors.Add(floor.bounds);
        }
        if (floors.Count == 0) return 0;
        float maximum = floors[0].max.x;
        foreach (Bounds floor in floors) maximum = Mathf.Max(maximum, floor.max.x);
        Vector2[] points = CoinTrail.Positions(floors, -5f, maximum-.8f);
        Transform group = new GameObject("Map1_EvenCoinTrail").transform;
        for (int i=0;i<points.Length;i++)
        {
            GameObject coin = new GameObject("TrailCoin_"+i);
            coin.transform.SetParent(group,false); coin.transform.position=points[i];
            SpriteRenderer art = coin.AddComponent<SpriteRenderer>();
            art.sprite=sprite; art.sharedMaterial=material; art.sortingLayerName="Props"; art.sortingOrder=43;
            coin.transform.localScale=Vector3.one*(CoinTrail.SpriteHeight(CoinTrail.Map1CoinFill)/Mathf.Max(.01f,sprite.bounds.size.y));
            CircleCollider2D hit = coin.AddComponent<CircleCollider2D>();
            hit.radius=CoinTrail.PickupRadius/Mathf.Abs(coin.transform.lossyScale.x); hit.isTrigger=true;
            coin.AddComponent<Coin>();
            Map2VisualPulse pulse = coin.AddComponent<Map2VisualPulse>(); pulse.speed = 2.2f; pulse.amplitude = .12f;
        }
        return points.Length;
    }

    private static void SetupSlimes()
    {
        for (int i = 1; i <= 2; i++)
        {
            GameObject slime = GameObject.Find($"Slime_{i:00}");
            if (slime == null)
            {
                continue;
            }

            Collider2D collider = slime.GetComponent<Collider2D>();
            if (collider == null)
            {
                BoxCollider2D box = slime.AddComponent<BoxCollider2D>();
                box.size = new Vector2(1.4f, 0.9f);
                collider = box;
            }
            collider.isTrigger = true;

            if (slime.GetComponent<EnemySlime>() == null)
            {
                slime.AddComponent<EnemySlime>();
            }
        }
    }

    private static void SetupHazards()
    {
        // Give beginners a real landing space between the two spike sections.
        // The previous two 2.1-unit triggers covered nearly the entire pier.
        float[] positionsX = { 34.4f, 38.5f };
        for (int i = 1; i <= 2; i++)
        {
            GameObject spike = GameObject.Find($"Spike_{i:00}");
            if (spike == null)
            {
                continue;
            }

            Vector3 position = spike.transform.position;
            spike.transform.position = new Vector3(positionsX[i - 1], position.y, position.z);

            Collider2D collider = spike.GetComponent<Collider2D>();
            if (collider != null)
            {
                collider.isTrigger = true;
                BoxCollider2D box = collider as BoxCollider2D;
                if (box != null) box.size = new Vector2(1.3f, box.size.y);
            }

            if (spike.GetComponent<Hazard>() == null)
            {
                spike.AddComponent<Hazard>();
            }
        }
    }

    private static void SetupCheckpoint()
    {
        GameObject checkpoint = GameObject.Find("Checkpoint_01");
        if (checkpoint == null)
        {
            return;
        }

        Collider2D collider = checkpoint.GetComponent<Collider2D>();
        if (collider == null)
        {
            BoxCollider2D box = checkpoint.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1.4f, 2.4f);
            collider = box;
        }
        collider.isTrigger = true;

        if (checkpoint.GetComponent<Checkpoint>() == null)
        {
            checkpoint.AddComponent<Checkpoint>();
        }

        // V10 regression: the checkpoint prefab draws the SAME crystal at x=42
        // as MathStation_02. Its original sprite sits below the wooden walkway,
        // creating the second pedestal visible in the user's gameplay video.
        // Retain its Checkpoint behaviour, trigger Collider2D and Animator (for
        // Checkpoint.OnTriggerEnter2D), but hide ONLY the duplicate visuals.
        foreach (SpriteRenderer visual in checkpoint.GetComponentsInChildren<SpriteRenderer>(true))
        {
            visual.enabled = false;
        }
    }

    private static void SetupFinishChest()
    {
        GameObject chest = GameObject.Find("FinishChest");
        if (chest == null)
        {
            return;
        }

        BoxCollider2D collider = chest.GetComponent<BoxCollider2D>();
        if (collider == null)
        {
            foreach (Collider2D oldCollider in chest.GetComponents<Collider2D>()) oldCollider.enabled = false;
            collider = chest.AddComponent<BoxCollider2D>();
        }
        collider.size = new Vector2(1.8f, 1.5f);
        collider.offset = Vector2.zero;
        collider.isTrigger = true;
        collider.enabled = true;

        GameObject finalGround = GameObject.Find("Ground_Final");
        Collider2D finalFloor = finalGround != null ? finalGround.GetComponent<Collider2D>() : null;
        SpriteRenderer chestVisual = chest.GetComponentInChildren<SpriteRenderer>();
        if (finalFloor != null && chestVisual != null)
        {
            Physics2D.SyncTransforms();
            float adjustment = finalFloor.bounds.max.y - chestVisual.bounds.min.y;
            chest.transform.position += Vector3.up * adjustment;
            Physics2D.SyncTransforms();
        }

        if (chest.GetComponent<FinishChest>() == null)
        {
            chest.AddComponent<FinishChest>();
        }
    }


    // Give the tutorial dock enough room to walk behind the Elder instead of
    // making the left side feel like an invisible wall immediately at spawn.
    private static void ExtendStartArea()
    {
        GameObject start = GameObject.Find("Ground_Start");
        BoxCollider2D floor = start != null ? start.GetComponent<BoxCollider2D>() : null;
        if (floor == null) return;

        floor.size = new Vector2(20f, floor.size.y);
        floor.offset = new Vector2(-1f, floor.offset.y);
        Physics2D.SyncTransforms();
    }

    // Original pier sprites have high decorative posts. Their visible walkable
    // planks were BELOW the collider tops, making the cat appear to levitate.
    // Render a continuous top DECK that is exactly aligned with the collision
    // surface, rather than duplicating huge pier sprites with more tall posts.
    private static void MakeWalkableSurfacesVisible()
    {
        Sprite deck = Resources.Load<Sprite>("MathRunner/WoodDeckTile");
        Sprite checkpointStone = Resources.Load<Sprite>("MathRunner/StoneWalkwayTile");
        if (deck == null)
        {
            Debug.LogError("[MathRunner] Missing Resources/MathRunner/WoodDeckTile: floor art unavailable.");
            return;
        }

        string[] floors = {
            "Ground_Start", "Platform_Wood_01", "Platform_Wood_02",
            "Ground_Slime", "Ground_Hazards", "Ground_Checkpoint",
            "Bridge_Left", "Bridge_Right", "Ground_NPC", "Ground_Final"
        };
        foreach (string name in floors)
        {
            GameObject ground = GameObject.Find(name);
            if (ground == null) continue;
            BoxCollider2D collider = ground.GetComponent<BoxCollider2D>();
            if (collider == null || !collider.enabled || collider.isTrigger) continue;

            Transform existing = ground.transform.Find("AlignedWalkway");
            GameObject tile = existing != null ? existing.gameObject : new GameObject("AlignedWalkway", typeof(SpriteRenderer));
            if (existing == null) tile.transform.SetParent(ground.transform, false);
            SpriteRenderer walkableArt = tile.GetComponent<SpriteRenderer>();
            // All three quiz stations use the SAME stone landing style as
            // challenge 2. This removes the mismatched wooden deck under a
            // crystal station and prevents decorative crates from appearing
            // to be part of the walkable surface.
            bool useStationStone = checkpointStone != null &&
                (name == "Platform_Wood_01" || name == "Ground_Checkpoint" || name == "Ground_NPC");
            // Both surfaces share the SAME existing walkable collider; the
            // AlignedWalkway child has no collider of its own.
            walkableArt.sprite = useStationStone ? checkpointStone : deck;
            walkableArt.drawMode = SpriteDrawMode.Tiled;
            walkableArt.size = new Vector2(collider.bounds.size.x + 0.08f, 0.55f);
            walkableArt.sortingLayerName = "Ground";
            walkableArt.sortingOrder = 15;
            walkableArt.color = Color.white;
            // The tile's drawn top is a short distance BELOW its pivot.
            // The character's physics foot sits on collider.bounds.max.y.
            tile.transform.position = new Vector3(collider.bounds.center.x,
                collider.bounds.max.y - 0.28f, ground.transform.position.z);
            tile.transform.localScale = Vector3.one;

            // Only suppress the old single pier art, never its collider.
            foreach (SpriteRenderer visual in ground.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (visual != walkableArt) visual.enabled = false;
            }
        }

        // Spike sprites were visually floating above the walkable pier.
        foreach (string name in new[] { "Spike_01", "Spike_02" })
        {
            GameObject spike = GameObject.Find(name);
            GameObject pier = GameObject.Find("Ground_Hazards");
            if (spike == null || pier == null) continue;
            Collider2D spikeCollider = spike.GetComponent<Collider2D>();
            Collider2D pierCollider = pier.GetComponent<Collider2D>();
            if (spikeCollider == null || pierCollider == null) continue;
            float adjustment = pierCollider.bounds.max.y - spikeCollider.bounds.min.y;
            spike.transform.position += Vector3.up * adjustment;
        }
    }

    // Decorative props near quiz stations must never act like alternate steps
    // or make the station look asymmetrical. Keep the visuals clean and let
    // ONLY the base platform collider remain solid.
    private static void NormalizeStationDecor()
    {
        foreach (string crateName in new[] { "Crate_01", "Crate_02" })
        {
            GameObject crate = GameObject.Find(crateName);
            if (crate == null) continue;
            foreach (Collider2D collider in crate.GetComponentsInChildren<Collider2D>(true))
            {
                collider.enabled = false;
            }
            foreach (SpriteRenderer visual in crate.GetComponentsInChildren<SpriteRenderer>(true))
            {
                visual.enabled = false;
            }
            crate.SetActive(false);
        }
    }

    // Three SAFE, WIDE existing surfaces along the compulsory left-to-right
    // route. No math question is placed on a jumping island or over a pit.
    private static Vector3[] GetQuizStations()
    {
        string[] grounds = { "Platform_Wood_01", "Ground_Checkpoint", "Ground_NPC" };
        float[] fallbackX = { 5f, 42f, 59f };
        Vector3[] stations = new Vector3[grounds.Length];
        Physics2D.SyncTransforms();
        for (int i = 0; i < grounds.Length; i++)
        {
            GameObject go = GameObject.Find(grounds[i]);
            Collider2D floor = go != null ? go.GetComponent<Collider2D>() : null;
            float x = floor != null ? floor.bounds.center.x : fallbackX[i];
            float y = floor != null ? floor.bounds.max.y : -3.5f;
            stations[i] = new Vector3(x, y, 0f);
        }
        return stations;
    }

    // Map 1 math stations are purely VISUAL. The stone pedestal, crystal and glow
    // occupy the Props sorting layer, in front of the Ground walkway art.
    // Only the existing walkable floor owns a solid BoxCollider2D.
    private static void SetupQuizPlazas()
    {
        Transform parent = GameObject.Find("Environment")?.transform;
        if (parent == null) return;

        // This image is isolated from the source props atlas: unlike copying the
        // animated checkpoint Sprite, it cannot show neighbouring atlas tiles.
        Sprite stoneCrystal = Resources.Load<Sprite>("MathRunner/StationStoneCrystal");
        Sprite glowSprite = Resources.Load<Sprite>("MathRunner/StationCrystalGlow");
        Sprite beaconSprite = LoadRuntimeSprite("MathRunnerFX/MathBeacon", 72f);
        Vector3[] stations = GetQuizStations();
        const float beaconScale = 0.62f;
        float beaconHeight = beaconSprite != null ? beaconSprite.bounds.size.y * beaconScale : 1.64f;
        float beaconCenterY = beaconHeight * 0.5f - 0.05f;

        for (int i = 0; i < stations.Length; i++)
        {
            string rootName = "MathStation_0" + (i + 1);
            Transform marker = GetUniqueStation(parent, rootName);
            marker.position = new Vector3(stations[i].x, stations[i].y, 0f);
            marker.rotation = Quaternion.identity;
            marker.localScale = Vector3.one;

            // V9 had a second 4.8-unit-wide WOOD stage on top of the actual
            // floor. Remove it: the crystal image already has a STONE
            // pedestal and the real ground collider remains unchanged.
            RemoveStationChildren(marker, "MathStageDeck", "Torch_Left", "Torch_Right");

            float crystalTop = 1.88f;
            if (stoneCrystal != null)
            {
                Transform crystal = GetUniqueStationChild(marker, "MathCrystal");
                SpriteRenderer renderer = GetOrAddSpriteRenderer(crystal);
                renderer.sprite = stoneCrystal;
                renderer.color = Color.white;
                renderer.sortingLayerName = "Props";
                renderer.sortingOrder = 40;
                renderer.drawMode = SpriteDrawMode.Simple;
                crystal.localRotation = Quaternion.identity;
                float scale = 1.84f / Mathf.Max(0.01f, stoneCrystal.bounds.size.y);
                crystal.localScale = Vector3.one * scale;
                // Align the image's bottom (STONE base) a few centimeters
                // ABOVE the collider top, rather than burying it in the deck.
                crystal.localPosition = new Vector3(0f,
                    0.035f - stoneCrystal.bounds.min.y * scale, 0f);
                crystalTop = crystal.localPosition.y + stoneCrystal.bounds.max.y * scale;
            }
            else
            {
                Debug.LogWarning("[MathRunner] Missing StationStoneCrystal.png. Quiz interaction remains active.");
            }

            if (glowSprite != null)
            {
                Transform glow = GetUniqueStationChild(marker, "MathCrystalGlow");
                SpriteRenderer aura = GetOrAddSpriteRenderer(glow);
                aura.sprite = glowSprite;
                aura.drawMode = SpriteDrawMode.Simple;
                aura.sortingLayerName = "Props";
                aura.sortingOrder = 35; // floor < glow < stone/crystal < signs
                aura.color = new Color(0.55f, 0.92f, 1f, 0.25f);
                glow.localPosition = new Vector3(0f, 1.08f, 0f);
                glow.localRotation = Quaternion.identity;
                float scale = 1.75f / Mathf.Max(0.01f, glowSprite.bounds.size.x);
                glow.localScale = Vector3.one * scale;
                MathCrystalGlowPulse pulse = glow.GetComponent<MathCrystalGlowPulse>();
                if (pulse == null) pulse = glow.gameObject.AddComponent<MathCrystalGlowPulse>();
                pulse.Configure(scale);
            }

            if (beaconSprite != null)
            {
                // Two intentional '?' banners frame every station; they are
                // distinct from the duplicated checkpoint crystal that V10 had.
                // GetUniqueStationChild guarantees only ONE per side.
                CreateStationBeacon(marker, beaconSprite, "Beacon_Left",
                    new Vector3(-1.65f, beaconCenterY, 0f));
                CreateStationBeacon(marker, beaconSprite, "Beacon_Right",
                    new Vector3(1.65f, beaconCenterY, 0f));
            }

            Sprite signSprite = Resources.Load<Sprite>("MathRunner/MathSign_" + (i + 1));
            if (signSprite != null)
            {
                Transform sign = GetUniqueStationChild(marker, "MathSign");
                SpriteRenderer renderer = GetOrAddSpriteRenderer(sign);
                renderer.sprite = signSprite;
                renderer.sortingLayerName = "Props";
                renderer.sortingOrder = 50;
                renderer.color = Color.white;
                renderer.drawMode = SpriteDrawMode.Simple;
                const float bannerScale = 0.60f;
                float bannerHalfHeight = signSprite.bounds.size.y * bannerScale * 0.5f;
                // The sign must never cover the crystal's top or magic effect.
                float signBottom = Mathf.Max(crystalTop + 0.22f, beaconHeight - 0.05f + 0.18f);
                sign.localPosition = new Vector3(0f, signBottom + bannerHalfHeight, 0f);
                sign.localRotation = Quaternion.identity;
                sign.localScale = Vector3.one * bannerScale;
            }
        }
    }

    // Find both active and inactive objects so re-entering Setup cannot create
    // a second stone pedestal even when a previous copy was disabled.
    private static Transform GetUniqueStation(Transform parent, string name)
    {
        Transform selected = parent.Find(name);
        foreach (Transform candidate in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))
        {
            if (candidate == null || (candidate.name != name && candidate.name != name + "(Clone)")) continue;
            if (candidate.gameObject.scene.handle != parent.gameObject.scene.handle) continue;
            if (selected == null)
            {
                selected = candidate;
                selected.SetParent(parent, true);
            }
            else if (candidate != selected)
            {
                candidate.gameObject.SetActive(false);
                Object.Destroy(candidate.gameObject);
            }
        }
        if (selected == null)
        {
            GameObject go = new GameObject(name);
            selected = go.transform;
            selected.SetParent(parent, false);
        }
        selected.name = name;
        selected.gameObject.SetActive(true);
        return selected;
    }

    private static Transform GetUniqueStationChild(Transform parent, string name)
    {
        Transform selected = null;
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Transform candidate = parent.GetChild(i);
            if (candidate.name != name && candidate.name != name + "(Clone)") continue;
            if (selected == null) selected = candidate;
            else
            {
                candidate.gameObject.SetActive(false);
                Object.Destroy(candidate.gameObject);
            }
        }
        if (selected == null)
        {
            selected = new GameObject(name, typeof(SpriteRenderer)).transform;
            selected.SetParent(parent, false);
        }
        selected.name = name;
        selected.gameObject.SetActive(true);
        // Remove any old solid collider placed on a decorative object.
        foreach (Collider2D collider in selected.GetComponents<Collider2D>()) collider.enabled = false;
        return selected;
    }

    private static SpriteRenderer GetOrAddSpriteRenderer(Transform visual)
    {
        SpriteRenderer renderer = visual.GetComponent<SpriteRenderer>();
        if (renderer == null) renderer = visual.gameObject.AddComponent<SpriteRenderer>();
        renderer.enabled = true;
        return renderer;
    }

    private static void RemoveStationChildren(Transform parent, params string[] names)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Transform child = parent.GetChild(i);
            foreach (string name in names)
            {
                if (child.name != name && child.name != name + "(Clone)") continue;
                child.gameObject.SetActive(false);
                Object.Destroy(child.gameObject);
                break;
            }
        }
    }

    private static void CreateStationBeacon(Transform parent, Sprite sprite, string name, Vector3 localPosition)
    {
        Transform beacon = GetUniqueStationChild(parent, name);
        SpriteRenderer renderer = GetOrAddSpriteRenderer(beacon);
        renderer.sprite = sprite;
        renderer.sortingLayerName = "Props";
        renderer.sortingOrder = 45;
        renderer.drawMode = SpriteDrawMode.Simple;
        renderer.color = Color.white;
        beacon.localPosition = localPosition;
        beacon.localRotation = Quaternion.identity;
        beacon.localScale = Vector3.one * 0.62f;
    }

    private static Sprite LoadRuntimeSprite(string resourcePath, float pixelsPerUnit)
    {
        Texture2D texture = Resources.Load<Texture2D>(resourcePath);
        if (texture == null) return null;
        return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
            new Vector2(0.5f, 0.5f), pixelsPerUnit);
    }

    private static void ArrangeStationaryNPCs()
    {
        GameObject elder = GameObject.Find("NPC_Elder");
        GameObject merchant = GameObject.Find("NPC_Merchant");
        GameObject priestess = GameObject.Find("NPC_Priestess");

        // Only the Elder remains in Map 1. The other two NPCs made the ending crowded.
        if (merchant != null) merchant.SetActive(false);
        if (priestess != null) priestess.SetActive(false);
        // Defensive cleanup for duplicated scene-prefab instances. Map 1 is
        // meant to show ONE Elder, not several overlapping/floating guides.
        foreach (GameObject obj in Object.FindObjectsByType<GameObject>())
        {
            if (obj == elder || (elder != null && obj.transform.IsChildOf(elder.transform))) continue;
            if (obj.name.StartsWith("NPC_") || obj.name.StartsWith("NPC Elder") ||
                obj.name.StartsWith("Elder(Clone)")) obj.SetActive(false);
        }
        // A second dialogue trigger can survive if its object was renamed.
        foreach (NPCDialogueTrigger duplicate in Object.FindObjectsByType<NPCDialogueTrigger>())
            if (elder == null || (duplicate.gameObject != elder &&
                !duplicate.transform.IsChildOf(elder.transform))) duplicate.gameObject.SetActive(false);

        if (elder == null) return;
        elder.SetActive(true);
        // The source scene contains multiple NPC prefab instances using one sprite
        // sheet. Suppress duplicate *Elder frames* outside the chosen NPC without
        // hiding the Pirate Cat or unrelated merchants by texture/atlas name.
        SpriteRenderer elderArt = elder.GetComponentInChildren<SpriteRenderer>(true);
        if (elderArt != null && elderArt.sprite != null)
        {
            foreach (SpriteRenderer candidate in Object.FindObjectsByType<SpriteRenderer>())
            {
                if (candidate == elderArt || candidate.transform.IsChildOf(elder.transform)) continue;
                if (candidate.sprite == elderArt.sprite) candidate.enabled = false;
            }
        }
        elder.transform.position = new Vector3(-1.4f, -3.2f, 0f);
        Rigidbody2D body = elder.GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.linearVelocity = Vector2.zero;
            body.bodyType = RigidbodyType2D.Kinematic;
        }

        GameObject start = GameObject.Find("Ground_Start");
        Collider2D floor = start != null ? start.GetComponent<Collider2D>() : null;
        SpriteRenderer visual = elder.GetComponentInChildren<SpriteRenderer>();
        if (floor != null && visual != null)
        {
            Physics2D.SyncTransforms();
            float delta = floor.bounds.max.y - visual.bounds.min.y;
            elder.transform.position += Vector3.up * delta;
        }

        BoxCollider2D hitbox = elder.GetComponent<BoxCollider2D>();
        if (hitbox == null)
        {
            foreach (Collider2D oldCollider in elder.GetComponents<Collider2D>()) oldCollider.enabled = false;
            hitbox = elder.AddComponent<BoxCollider2D>();
        }
        hitbox.size = new Vector2(1.65f, 2.1f);
        hitbox.offset = new Vector2(0f, 0.78f);
        hitbox.isTrigger = true;
        hitbox.enabled = true;

        NPCDialogueTrigger dialogue = elder.GetComponent<NPCDialogueTrigger>();
        if (dialogue == null) dialogue = elder.AddComponent<NPCDialogueTrigger>();
        dialogue.speaker = "ÔNG LÃO HẢI TẶC";
        dialogue.message = "Chào thuyền trưởng! Hãy thu đủ 20 xu và giải 3 trạm toán để mở rương. Vàng kiếm được dùng để mua đồ trong cửa hàng. " +
                           "Nếu gặp slime hoặc bẫy, hãy nhảy tránh hoặc dùng Q để tấn công. " +
                           "Ba trạm toán có biển xanh-vàng rất dễ nhận biết.";
    }

    private static void SetupQuizTriggers()
    {
        Transform parent = GameObject.Find("Gameplay")?.transform;
        Vector3[] stations = GetQuizStations();
        for (int i = 0; i < stations.Length; i++)
        {
            Vector3 position = stations[i] + new Vector3(0f, 1.05f, 0f);
            CreateQuizTrigger("QuizTrigger_0" + (i + 1), position, i + 1, parent);
        }
    }

    private static void CreateQuizTrigger(string name, Vector3 position, int difficulty, Transform parent)
    {
        GameObject trigger = GameObject.Find(name);
        if (trigger == null)
        {
            trigger = new GameObject(name);
            if (parent != null) trigger.transform.SetParent(parent, false);
        }
        trigger.transform.position = position;
        BoxCollider2D collider = trigger.GetComponent<BoxCollider2D>();
        if (collider == null) collider = trigger.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        // Generous width on a safe landing area: cannot miss the challenge by
        // running across a one-frame-wide trigger. Never activates midair.
        collider.size = new Vector2(4.2f, 2.4f);
        QuizTrigger quiz = trigger.GetComponent<QuizTrigger>();
        if (quiz == null) quiz = trigger.AddComponent<QuizTrigger>();
        quiz.difficulty = difficulty;
    }
}

