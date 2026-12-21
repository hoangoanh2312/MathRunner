#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Executes production code against disposable local profiles, preserving real saves.
public static class MathRunnerV38Checks
{
    private static int assertions;
    private const BindingFlags PrivateStatic = BindingFlags.Static | BindingFlags.NonPublic;

    [MenuItem("MathRunner/V40/Run Edit Mode Checks")]
    public static void ValidateAll()
    {
        if (Application.isPlaying) throw new Exception("Dừng Play Mode trước khi kiểm tra.");
        assertions = 0;
        ValidatePlayerSlash();
        ValidateQuestions();
        ValidateCorruptJournalRecovery();
        ValidateEconomy();
        ValidateRoutes();
        ValidateAssets();
        Debug.Log("[V40] PASS " + assertions + " assertions: actual quiz generator, arithmetic explanations, " +
            "account isolation, map commit/rollback, purchases, route/coin data and required assets. " +
            "Play Mode physics and UI still require the supplied checklist.");
    }

    private static void Check(bool condition, string message)
    {
        assertions++;
        if (!condition) throw new Exception("[V40] " + message);
    }

    private static void ValidateQuestions()
    {
        MethodInfo generator = typeof(QuizManager).GetMethod("BuildForLevel", PrivateStatic);
        Check(generator != null, "Missing quiz generator");
        UnityEngine.Random.State old = UnityEngine.Random.state;
        try
        {
            UnityEngine.Random.InitState(36013);
            for (int map = 1; map <= 3; map++)
                for (int station = 1; station <= 3; station++)
                    for (int sample = 0; sample < 200; sample++)
                    {
                        object[] args = { map, station, null, null, 0 };
                        generator.Invoke(null, args);
                        string question = (string)args[2];
                        string[] answers = (string[])args[3];
                        int index = (int)args[4];
                        int expected = new Expression(question.Split('=')[0]).Evaluate();
                        Check(answers.Length == 4 && index >= 0 && index < 4, "Four choices and valid correct index");
                        Check(new HashSet<string>(answers).Count == 4, "Unique answers");
                        Check(answers[index] == expected.ToString(), "Arithmetic answer: " + question);
                        // V38: the units digit alone must not reveal the answer.
                        foreach (string choice in answers)
                            Check(int.Parse(choice) >= 0 && int.Parse(choice) % 10 == expected % 10,
                                "Distractor shares units digit: " + question + " -> " + choice);
                        string explanation = QuizManager.ExplainQuestion(question);
                        MatchCollection results = Regex.Matches(explanation, @"=\s*(-?\d+)");
                        Check(results.Count > 0 && int.Parse(results[results.Count - 1].Groups[1].Value) == expected,
                            "Explanation disagrees: " + explanation);
                    }
        }
        finally { UnityEngine.Random.state = old; }
    }

    private static void ValidateEconomy()
    {
        const string active = "MathRunner.CurrentPlayerName.V25", registry = "MathRunner.AccountNames.V35";
        bool hadActive = PlayerPrefs.HasKey(active), hadRegistry = PlayerPrefs.HasKey(registry);
        string oldActive = PlayerPrefs.GetString(active, ""), oldRegistry = PlayerPrefs.GetString(registry, "");
        string a = "V36A_" + Guid.NewGuid().ToString("N").Substring(0, 10);
        string b = "V36B_" + Guid.NewGuid().ToString("N").Substring(0, 10);
        // Switch the test harness directly, so a real unfinished journal is never rolled back by this check.
        PlayerPrefs.SetString(active, a);
        try
        {
            Check(MathRunnerPlayerProfile.Gold == 0 && MathRunnerPlayerProfile.Damage == 1, "New profile defaults");
            MathRunnerPlayerProfile.BeginMap();
            Check(MathRunnerPlayerProfile.PotionsLeftThisMap == MathRunnerPlayerProfile.MaxPotionsPerMap, "Potion limit resets per map");
            MathRunnerPlayerProfile.EarnGold(240);
            Check(MathRunnerPlayerProfile.BuySword(out _) && MathRunnerPlayerProfile.Gold == 160 &&
                MathRunnerPlayerProfile.Damage == 5, "Sword costs 80, damage becomes 5");
            Check(!MathRunnerPlayerProfile.BuySword(out _) && MathRunnerPlayerProfile.Gold == 160, "No double purchase");
            MathRunnerPlayerProfile.SwordHitConfirmed();
            Check(MathRunnerPlayerProfile.Damage == 5, "Confirmed hits do not inflate damage");
            Check(MathRunnerPlayerProfile.BuyShield(out _) && MathRunnerPlayerProfile.Gold==70 && MathRunnerPlayerProfile.ShieldCharges==3,"Shield costs 90 and has three blocks");
            Check(!MathRunnerPlayerProfile.BuyShield(out _) && MathRunnerPlayerProfile.Gold==70,"Cannot buy over active shield");
            for(int i=0;i<3;i++) Check(MathRunnerPlayerProfile.TryBlockWithShield(),"Three successful blocks");
            Check(!MathRunnerPlayerProfile.TryBlockWithShield() && MathRunnerPlayerProfile.ShieldCharges==0,"Empty shield cannot block");
            MathRunnerPlayerProfile.RollbackUnfinishedMap();
            Check(MathRunnerPlayerProfile.Gold == 0 && !MathRunnerPlayerProfile.SwordOwned &&
                MathRunnerPlayerProfile.TotalSwordHits == 0 && MathRunnerPlayerProfile.ShieldCharges==0, "Abandoned map restores wallet/equipment/statistics");

            MathRunnerPlayerProfile.BeginMap();
            MathRunnerPlayerProfile.EarnGold(240);
            MathRunnerPlayerProfile.BuySword(out _);
            MathRunnerPlayerProfile.CommitMap();
            MathRunnerPlayerProfile.RollbackUnfinishedMap();
            Check(MathRunnerPlayerProfile.Gold == 160 && MathRunnerPlayerProfile.SwordOwned, "Commit survives rollback");
            MathRunnerPlayerProfile.BeginMap();
            MathRunnerPlayerProfile.EarnGold(500);
            MathRunnerPlayerProfile.BuySpeed(out _);
            // Beginning again models application recovery using the persisted journal.
            MathRunnerPlayerProfile.BeginMap();
            Check(MathRunnerPlayerProfile.Gold == 160 && MathRunnerPlayerProfile.SpeedLevel == 0 &&
                MathRunnerPlayerProfile.SwordOwned, "Interrupted attempt recovers committed profile");
            Check(MathRunnerPlayerProfile.SelectPlayerName(b), "Select B");
            Check(MathRunnerPlayerProfile.Gold == 0 && !MathRunnerPlayerProfile.SwordOwned, "Profile B isolated");
            Check(!MathRunnerPlayerProfile.BuySword(out _) && MathRunnerPlayerProfile.Gold == 0, "Insufficient gold does not spend");
            MathRunnerPlayerProfile.SelectPlayerName("  " + a.ToLowerInvariant() + "  ");
            Check(MathRunnerPlayerProfile.Gold == 160 && MathRunnerPlayerProfile.SwordOwned, "Canonical A identity");
            Check(MathRunnerPlayerProfile.AccountKey("Oa\u0300nh") == MathRunnerPlayerProfile.AccountKey("Oành"), "Unicode normalization");
            MathRunnerPlayerProfile.BeginMap();
            MathRunnerPlayerProfile.EarnGold(1000);
            Check(MathRunnerPlayerProfile.BuySpeed(out _) && MathRunnerPlayerProfile.BuySpeed(out _) &&
                MathRunnerPlayerProfile.BuySpeed(out _), "Three speed upgrades");
            int before = MathRunnerPlayerProfile.Gold;
            Check(MathRunnerPlayerProfile.SpeedLevel == 3 && !MathRunnerPlayerProfile.BuySpeed(out _) &&
                before == MathRunnerPlayerProfile.Gold, "Max upgrade cannot spend more");
            Check(MathRunnerPlayerProfile.BuyJump(out _) && MathRunnerPlayerProfile.BuyJump(out _) &&
                MathRunnerPlayerProfile.BuyJump(out _), "Three jump upgrades");
            before = MathRunnerPlayerProfile.Gold;
            Check(MathRunnerPlayerProfile.JumpLevel == 3 && !MathRunnerPlayerProfile.BuyJump(out _) &&
                before == MathRunnerPlayerProfile.Gold, "Jump cap does not spend");
            Check(!MathRunnerPlayerProfile.BuyArmor(null, out _), "No health target cannot spend");
            // V44: potions go into the bag (max 3) and are drunk later from the hotbar.
            int stockBefore = MathRunnerPlayerProfile.PotionStock;
            Check(MathRunnerPlayerProfile.BuyPotion(null, out _) && MathRunnerPlayerProfile.PotionStock == stockBefore + 1, "Potion goes into the bag");
            while (MathRunnerPlayerProfile.PotionStock < MathRunnerPlayerProfile.MaxPotionsCarried) MathRunnerPlayerProfile.BuyPotion(null, out _);
            before = MathRunnerPlayerProfile.Gold;
            Check(!MathRunnerPlayerProfile.BuyPotion(null, out _) && before == MathRunnerPlayerProfile.Gold, "Full bag does not spend");
            Check(!MathRunnerPlayerProfile.UsePotion(null, out _) && MathRunnerPlayerProfile.PotionStock == MathRunnerPlayerProfile.MaxPotionsCarried, "No player cannot drink");
            MathRunnerPlayerProfile.RollbackUnfinishedMap();
            ValidateMapRules();
        }
        finally
        {
            string[] keys = { "Gold", "Sword", "Armor", "SpeedLevel", "JumpLevel", "SwordHits", "EnemiesDefeated", "ShieldCharges", "Potions", "AttemptJournal.V36" };
            foreach (string name in new[] { a, b })
                foreach (string key in keys) PlayerPrefs.DeleteKey(MathRunnerPlayerProfile.AccountKey(name) + key);
            if (hadActive) PlayerPrefs.SetString(active, oldActive); else PlayerPrefs.DeleteKey(active);
            if (hadRegistry) PlayerPrefs.SetString(registry, oldRegistry); else PlayerPrefs.DeleteKey(registry);
            PlayerPrefs.Save();
            MathRunnerPlayerProfile.BeginJourney();
        }
    }

    private static void ValidateMapRules()
    {
        Check(GameManager.Instance == null, "Run checks outside Play Mode with no active runtime manager");
        float previousScale = Time.timeScale;
        int startingGold = MathRunnerPlayerProfile.Gold;
        GameManager.ResetJourneyLives();
        GameObject test = new GameObject("V36_DisposableRuleChecks");
        GameManager gm = test.AddComponent<GameManager>();
        const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
        try
        {
            typeof(GameManager).GetMethod("Awake", instance).Invoke(gm, null);
            gm.ConfigureLevel(20, new Vector3(0f, 1f, 0f));
            gm.AddCoin();
            Check(gm.Coins == 0, "Cannot collect before Start");
            gm.StartAttempt();
            Check(gm.IsPlaying && gm.LivesRemaining == 3, "Starts with three lives");
            Check(!gm.RegisterSolvedMathChallenge(0) && !gm.RegisterSolvedMathChallenge(4), "Only real station IDs count");
            int goldBeforeQuiz=MathRunnerPlayerProfile.Gold;
            Check(gm.RegisterSolvedMathChallenge(1) && !gm.RegisterSolvedMathChallenge(1), "One award per station");
            Check(MathRunnerPlayerProfile.Gold==goldBeforeQuiz+40,"Duplicate solution cannot farm reward");
            gm.RegisterSolvedMathChallenge(2); gm.RegisterSolvedMathChallenge(3);
            Check(MathRunnerPlayerProfile.Gold==goldBeforeQuiz+220,"Difficulty-scaled quiz gold");
            Check(!gm.CanOpenTreasure && !gm.CanOpenMap2Treasure, "Stations alone do not open any chest (V38 unified rule)");
            int goldBeforeCoins = MathRunnerPlayerProfile.Gold;
            for (int i = 0; i < 20; i++) gm.AddCoin();
            Check(MathRunnerPlayerProfile.Gold == goldBeforeCoins + 20 * GameManager.GoldPerCoin, "Coin gold uses GoldPerCoin");
            Check(gm.Coins == 20 && gm.CanOpenTreasure && gm.CanOpenMap2Treasure, "Every map needs all 20 coins and three stations");
            Check(QuizManager.AnswerSecondsFor(1) < QuizManager.AnswerSecondsFor(3), "Harder questions get more time");
            gm.SetGameplayPaused(true);
            gm.AddCoin();
            Check(gm.Coins == 20 && !gm.IsPlaying, "Pause prevents pickup");
            gm.SetGameplayPaused(false);
            gm.RegisterWrongAnswer(false); gm.RegisterWrongAnswer(true);
            Check(gm.WrongAnswers == 1 && gm.TimeoutAnswers == 1, "Wrong answers and timeouts counted separately");
            Check(gm.ConsumeLife() && gm.LivesRemaining == 2, "First death can respawn");
            Check(gm.ConsumeLife() && gm.LivesRemaining == 1, "Second death can respawn");
            Check(!gm.ConsumeLife() && gm.LevelFailed && gm.Deaths == 3 && gm.LivesRemaining == 0, "Third death ends map");
            Check(MathRunnerPlayerProfile.Gold == startingGold, "Game over rolls back uncommitted rewards");
            gm.SetGameplayPaused(false);
            gm.AddCoin();
            Check(gm.IsPaused && !gm.IsPlaying && gm.Coins == 20, "Cannot resume or collect after Game Over");
            Check(!gm.ConsumeLife() && gm.Deaths == 3, "Cannot die twice after Game Over");
        }
        finally
        {
            typeof(GameManager).GetMethod("OnDestroy", instance).Invoke(gm, null);
            UnityEngine.Object.DestroyImmediate(test);
            GameManager.ResetJourneyLives();
            MathRunnerPlayerProfile.RollbackUnfinishedMap();
            Time.timeScale = previousScale;
        }
    }

    // V40 character: one facing for every frame, slash box strictly in front,
    // damage window = frames where the arc is drawn.
    private static void ValidatePlayerSlash()
    {
        Check(PlayerSceneVisual.FrameCount == 12, "V41 uses 12 original cat frames (incl. front idle)");
        for (int i = 0; i < PlayerSceneVisual.FrameCount; i++)
            Check(PlayerSceneVisual.SourceFacesLeft(i), "Every V40 frame shares one source direction");
        Check(Resources.Load<TextAsset>("MathRunnerUI/PirateCatFramesV32") != null, "Original cat sheet present in Resources");
        Check(Resources.Load<TextAsset>("MathRunnerUI/PlayerSlashV40") != null, "Slash effect present in Resources");
        Check(PlayerController.SlashBoxNear > 0f && PlayerController.SlashBoxFar > PlayerController.SlashBoxNear,
            "Slash box starts in front of the body centre");
        Check(PlayerSceneVisual.AttackFrameAt(0f) == 0 && PlayerSceneVisual.AttackFrameAt(.1f) == 1 &&
              PlayerSceneVisual.AttackFrameAt(.2f) == 2 && PlayerSceneVisual.AttackFrameAt(.3f) == 3,
            "Attack timeline wind-up/slash/follow/recover");

        GameObject probe = new GameObject("V38_SlashProbe");
        try
        {
            CapsuleCollider2D body = probe.AddComponent<CapsuleCollider2D>();
            body.size = new Vector2(.9f, 1.65f); body.offset = new Vector2(0f, .82f);
            probe.AddComponent<Rigidbody2D>();
            PlayerController controller = probe.AddComponent<PlayerController>();
            typeof(PlayerController).GetField("playerCollider", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(controller, body);
            FieldInfo facing = typeof(PlayerController).GetField("facingRight", BindingFlags.Instance | BindingFlags.NonPublic);
            Physics2D.SyncTransforms();
            facing.SetValue(controller, true);
            controller.GetSlashBox(out Vector2 right, out Vector2 size);
            facing.SetValue(controller, false);
            controller.GetSlashBox(out Vector2 left, out _);
            Check(right.x - size.x * .5f > 0f, "Facing right: whole slash box is right of the cat");
            Check(left.x + size.x * .5f < 0f, "Facing left: whole slash box is left of the cat");
        }
        finally { UnityEngine.Object.DestroyImmediate(probe); }
    }

    // A damaged recovery journal must be discarded, never throw (it used to soft-lock the menu).
    private static void ValidateCorruptJournalRecovery()
    {
        const string active = "MathRunner.CurrentPlayerName.V25";
        bool hadActive = PlayerPrefs.HasKey(active);
        string oldActive = PlayerPrefs.GetString(active, "");
        string name = "V38J_" + Guid.NewGuid().ToString("N").Substring(0, 10);
        PlayerPrefs.SetString(active, name);
        string journal = MathRunnerPlayerProfile.AccountKey(name) + "AttemptJournal.V36";
        try
        {
            PlayerPrefs.SetString(journal, "{not valid json");
            MathRunnerPlayerProfile.RollbackUnfinishedMap();
            Check(!PlayerPrefs.HasKey(journal), "Malformed journal discarded without exception");
            PlayerPrefs.SetString(journal, "{\"values\":[1,2]}");
            MathRunnerPlayerProfile.RollbackUnfinishedMap();
            Check(!PlayerPrefs.HasKey(journal), "Short journal discarded without exception");
        }
        finally
        {
            PlayerPrefs.DeleteKey(journal);
            if (hadActive) PlayerPrefs.SetString(active, oldActive); else PlayerPrefs.DeleteKey(active);
            PlayerPrefs.Save();
        }
    }

    private static void ValidateRoutes()
    {
        foreach (Type type in new[] { typeof(Level02RuntimeSetup), typeof(Level03RuntimeSetup) })
        {
            string field = type == typeof(Level02RuntimeSetup) ? "route" : "Route";
            Array route = (Array)type.GetField(field, PrivateStatic).GetValue(null);
            List<Bounds> floors = new List<Bounds>();
            foreach (object item in route)
            {
                Type t = item.GetType();
                float x = (float)t.GetField("x").GetValue(item);
                float top = (float)t.GetField("top").GetValue(item);
                float width = (float)t.GetField("width").GetValue(item);
                floors.Add(new Bounds(new Vector3(x, top - .25f, 0f), new Vector3(width, .5f, 0f)));
            }
            string coinField = type == typeof(Level02RuntimeSetup) ? "coins" : "CoinLocations";
            Vector2[] coins = (Vector2[])type.GetField(coinField, PrivateStatic).GetValue(null);
            Check(coins.Length == 20, "20 coins in " + type.Name);
            for (int i = 0; i < coins.Length; i++)
            {
                bool supported = floors.Exists(f => coins[i].x > f.min.x && coins[i].x < f.max.x &&
                    Mathf.Abs(coins[i].y - f.max.y - .92f - (i % 2) * .12f) < .01f);
                Check(supported, "Coin has floor support " + type.Name + "/" + i);
                for (int j = 0; j < i; j++) Check(Vector2.Distance(coins[i], coins[j]) > .1f, "Coin positions distinct");
            }
            for (int i = 1; i < floors.Count; i++)
            {
                float rise = floors[i].max.y - floors[i - 1].max.y;
                float gap = Mathf.Max(0f, floors[i].min.x - floors[i - 1].max.x);
                float gravity = Mathf.Abs(Physics2D.gravity.y) * 3f;
                float discriminant = 8.3f * 8.3f - 2f * gravity * rise;
                Check(discriminant >= 0f, "Base jump reaches next height " + type.Name + "/" + i);
                float travel = 5.6f * (8.3f + Mathf.Sqrt(discriminant)) / gravity;
                Check(gap < travel, "Base jump crosses gap " + type.Name + "/" + i);
            }
        }
    }

    private static void ValidateAssets()
    {
        string[] scenes = { "MainMenu", "Level01_PirateIsland", "Level02_PirateCave", "Level03_GhostShip" };
        foreach (string scene in scenes)
        {
            string path = "Assets/Scenes/" + scene + ".unity";
            Check(AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null, "Scene exists: " + path);
            Check(Array.Exists(EditorBuildSettings.scenes, s => s.enabled && s.path == path), "Scene enabled: " + path);
        }
        string[] sprites = { "MathRunnerUI/PirateCatIdleFallback", "MathRunnerUI/BossSlash", "MathRunnerUI/Heart",
            "MathRunnerUI/Book", "MathRunnerUI/Clock", "MathRunnerMap3/GhostLegendChestOpen", "MathRunnerMenu/PirateCatHero" };
        foreach (string sprite in sprites) Check(Resources.Load<Sprite>(sprite) != null, "Required sprite: " + sprite);
        Check(Resources.Load<GameObject>("MathRunnerMap2/PlayerVisual") != null, "PlayerVisual prefab");
    }

    [MenuItem("MathRunner/V40/Check Current Play Mode State")]
    public static void CheckPlayMode()
    {
        if (!Application.isPlaying) throw new Exception("Mở một map và nhấn Play trước.");
        GameManager gm = GameManager.Instance;
        PlayerController player = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
        Check(gm != null && player != null, "Gameplay systems present");
        Check(gm.TotalCoins == 20 && gm.LivesRemaining >= 0 && gm.LivesRemaining <= 3, "Coin/life limits");
        Check(!gm.IsPaused || Time.timeScale == 0f, "Paused state matches physics clock");
        Check(!gm.LevelFailed || gm.LivesRemaining == 0 && gm.IsPaused, "Failure state consistent");
        Check(MathRunnerPlayerProfile.Damage == (MathRunnerPlayerProfile.SwordOwned ? 5 : 1), "Equipment damage consistent");
        Check(gm.LevelCompleted || gm.LevelFailed || MathRunnerPlayerProfile.HasPendingAttempt, "Active attempt has a recovery journal");
        Debug.Log("[V40] Current runtime state checks passed. Continue the manual collision/UI checklist.");
    }

    [MenuItem("MathRunner/V40/Build Windows x64")]
    public static void BuildWindows()
    {
        ValidateAll();
        System.IO.Directory.CreateDirectory("Builds/Windows");
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/MainMenu.unity", "Assets/Scenes/Level01_PirateIsland.unity",
                "Assets/Scenes/Level02_PirateCave.unity", "Assets/Scenes/Level03_GhostShip.unity" },
            locationPathName = "Builds/Windows/MathRunner.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("Build chưa thành công: " + report.summary.result + ", errors=" + report.summary.totalErrors);
        Debug.Log("[V40] Built Builds/Windows/MathRunner.exe. Nộp cả thư mục Windows, không chỉ riêng file exe.");
    }

    // Small independent expression parser for checking actual generated arithmetic.
    private sealed class Expression
    {
        private readonly string text;
        private int at;
        public Expression(string input) { text = input.Replace(" ", "").Replace('×', '*').Replace('−', '-'); }
        public int Evaluate() { int result = Sum(); if (at != text.Length) throw new Exception("Invalid expression: " + text); return result; }
        private int Sum()
        {
            int result = Product();
            while (at < text.Length && (text[at] == '+' || text[at] == '-'))
            { char op = text[at++]; int next = Product(); result = op == '+' ? result + next : result - next; }
            return result;
        }
        private int Product()
        {
            int result = Atom();
            while (at < text.Length && text[at] == '*') { at++; result *= Atom(); }
            return result;
        }
        private int Atom()
        {
            if (at < text.Length && text[at] == '(')
            { at++; int value = Sum(); if (at >= text.Length || text[at++] != ')') throw new Exception("Unclosed bracket"); return value; }
            int begin = at;
            while (at < text.Length && char.IsDigit(text[at])) at++;
            return int.Parse(text.Substring(begin, at - begin));
        }
    }
}
#endif
