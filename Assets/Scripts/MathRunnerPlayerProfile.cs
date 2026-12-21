using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
using UnityEngine;

// Named local profiles. Each name has its own wallet/upgrades; the last 120 completed maps
// survive scene transitions and application restarts (Unity PlayerPrefs).
[Serializable]
public sealed class MathRunnerMapRecord
{
    public string finishedAt;
    public string playerName; // added in V25; empty legacy names are retained
    public int map;
    public int coins;
    public int score;
    public int correctMath;
    public int seconds;
    public int hits;
    public int enemiesDefeated;
    public int goldEarned;
    public int goldSpent;
    public int finalDamage;
    public int speedLevel;
    public int jumpLevel;
    public int mathMobility;
    public int wrongAnswers;
    public int timeouts;
    public int deaths;
}

[Serializable]
internal sealed class MathRunnerHistoryData
{
    public List<MathRunnerMapRecord> entries = new List<MathRunnerMapRecord>();
}

public static class MathRunnerPlayerProfile
{
    private const string HistoryKey = "MathRunner.Player.V1.History";
    private const string RegistryKey = "MathRunner.AccountNames.V35";
    public static string AccountPrefix => Prefix;
    private static string Prefix => AccountKey(CurrentPlayerName);

    public static string AccountKey(string name)
    {
        string canonical = (name ?? "").Trim().Normalize(NormalizationForm.FormKC).ToUpperInvariant();
        if (canonical.Length == 0) return "MathRunner.Account.V35.guest.";
        using (SHA256 hash = SHA256.Create())
        {
            byte[] bytes = hash.ComputeHash(Encoding.UTF8.GetBytes(canonical));
            StringBuilder key = new StringBuilder("MathRunner.Account.V35.");
            foreach (byte b in bytes) key.Append(b.ToString("x2"));
            return key.Append('.').ToString();
        }
    }
    [Serializable] private sealed class NameRegistry { public List<string> names = new List<string>(); }
    private static NameRegistry Registry()
    {
        try { return JsonUtility.FromJson<NameRegistry>(PlayerPrefs.GetString(RegistryKey, "")) ?? new NameRegistry(); }
        catch { return new NameRegistry(); }
    }
    private const int MaxHistory = 120;
    private const string ActiveNameKey = "MathRunner.CurrentPlayerName.V25";
    public static string CurrentPlayerName => PlayerPrefs.GetString(ActiveNameKey, "").Trim();

    // Wallet/upgrade keys are scoped by normalized name. Historic
    // V24 records without a name continue to appear as "Người chơi cũ".
    public static bool SelectPlayerName(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        string name = input.Trim();
        if (name.Length > 20) return false;
        foreach (char character in name)
            if (char.IsControl(character)) return false;
        bool changed = AccountKey(name) != AccountKey(CurrentPlayerName);
        NameRegistry registry = Registry();
        if (registry.names == null) registry.names = new List<string>();
        if (!registry.names.Exists(n => AccountKey(n) == AccountKey(name))) registry.names.Add(name);
        PlayerPrefs.SetString(RegistryKey, JsonUtility.ToJson(registry));
        if (changed) RollbackUnfinishedMap();
        PlayerPrefs.SetString(ActiveNameKey, name);
        PlayerPrefs.Save();
        if (changed) { BeginJourney(); MathRunnerJourneyStats.BeginNewJourney(); }
        return true;
    }

    private static string RecordPlayerName(MathRunnerMapRecord e) =>
        string.IsNullOrWhiteSpace(e.playerName) ? "Người chơi cũ" : e.playerName.Trim();

    public static List<string> GetPlayerNames()
    {
        List<string> names = new List<string>();
        if (!string.IsNullOrEmpty(CurrentPlayerName)) names.Add(CurrentPlayerName);
        foreach (string registered in Registry().names ?? new List<string>())
            if (!names.Exists(n => AccountKey(n) == AccountKey(registered))) names.Add(registered);
        foreach (MathRunnerMapRecord e in ReadHistory().entries)
        {
            string value = RecordPlayerName(e);
            if (!names.Exists(item => AccountKey(item) == AccountKey(value)))
                names.Add(value);
        }
        return names;
    }

    public static int GetHistoryCount(string playerName = null)
    {
        var entries = ReadHistory().entries;
        if (string.IsNullOrEmpty(playerName)) return entries.Count;
        int count = 0;
        foreach (MathRunnerMapRecord entry in entries)
            if (AccountKey(RecordPlayerName(entry)) == AccountKey(playerName))
                count++;
        return count;
    }
    public const int BaseDamage = 1;
    public const int MaximumDamage = 5;
    public const int MaxMobilityLevel = 3;
    [Serializable] private sealed class MapSnapshot { public int[] values; }
    private static readonly string[] AttemptKeys = {
        "Gold", "Sword", "Armor", "SpeedLevel", "JumpLevel", "SwordHits", "EnemiesDefeated", "ShieldCharges",
        "Potions"   // V44: carried potions are rolled back with the rest of the wallet
    };
    private const string AttemptJournal = "AttemptJournal.V36";
    public static bool HasPendingAttempt => PlayerPrefs.HasKey(Prefix + AttemptJournal);

    public static void RollbackUnfinishedMap()
    {
        string key = Prefix + AttemptJournal;
        if (!PlayerPrefs.HasKey(key)) return;
        MapSnapshot snapshot = null;
        try { snapshot = JsonUtility.FromJson<MapSnapshot>(PlayerPrefs.GetString(key)); }
        catch (Exception ex) { Debug.LogWarning("[MathRunner] Không đọc được dữ liệu hồi phục: " + ex.Message); }
        if (snapshot == null || snapshot.values == null || snapshot.values.Length < 7 || snapshot.values.Length > AttemptKeys.Length)
        {
            // V38: a damaged journal must never block the menu or a map (previously an
            // exception in Awake soft-locked the game). The wallet keeps its current
            // stored values; only the unreadable journal is discarded.
            Debug.LogWarning("[MathRunner] Dữ liệu hồi phục lượt chơi bị hỏng và đã được bỏ qua.");
            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
            return;
        }
        for (int i = 0; i < AttemptKeys.Length; i++)
            PlayerPrefs.SetInt(Prefix + AttemptKeys[i], i < snapshot.values.Length ? snapshot.values[i] : 0);
        PlayerPrefs.DeleteKey(key);
        PlayerPrefs.Save();
    }

    public static void CommitMap()
    {
        PlayerPrefs.DeleteKey(Prefix + AttemptJournal);
        PlayerPrefs.Save();
    }

    private static int quizMobilityBoost;
    // V44: potions are bought into the bag and drunk later from the hotbar (Q or 3).
    // MaxPotionsPerMap now limits how many can be DRUNK per map.
    public const int MaxPotionsPerMap = 2;
    public const int MaxPotionsCarried = 3;
    private static int potionsBoughtThisMap;   // counts potions drunk this map (name kept for old checks)
    public static int PotionsLeftThisMap => Mathf.Max(0, MaxPotionsPerMap - potionsBoughtThisMap);
    public static int PotionStock => Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Potions", 0), 0, MaxPotionsCarried);
    public static int SpeedLevel => Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "SpeedLevel", 0), 0, MaxMobilityLevel);
    public static int JumpLevel => Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "JumpLevel", 0), 0, MaxMobilityLevel);
    public static int QuizMobilityBoost => quizMobilityBoost;
    public static int NextSpeedPrice => 60 * (SpeedLevel + 1);
    public static int NextJumpPrice => 70 * (JumpLevel + 1);
    public static int MapHits { get; private set; }
    public static int MapKills { get; private set; }
    public static int MapGoldEarned { get; private set; }
    public static int MapGoldSpent { get; private set; }

    public static int Gold => Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "Gold", 0));
    public static int TotalSwordHits => PlayerPrefs.GetInt(Prefix + "SwordHits", 0);
    public static int TotalEnemiesDefeated => PlayerPrefs.GetInt(Prefix + "EnemiesDefeated", 0);
    public static bool SwordOwned => PlayerPrefs.GetInt(Prefix + "Sword", 0) != 0;
    public static bool ArmorOwned => PlayerPrefs.GetInt(Prefix + "Armor", 0) != 0;
    public static int Damage => Mathf.Min(MaximumDamage, BaseDamage + (SwordOwned ? 4 : 0));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ClearSession()
    {
        ResetMapCounters();
    }

    public static void BeginJourney()
    {
        ResetMapCounters();
    }

    public static void BeginMap()
    {
        RollbackUnfinishedMap();
        int[] values = new int[AttemptKeys.Length];
        for (int i = 0; i < values.Length; i++) values[i] = PlayerPrefs.GetInt(Prefix + AttemptKeys[i], 0);
        PlayerPrefs.SetString(Prefix + AttemptJournal, JsonUtility.ToJson(new MapSnapshot { values = values }));
        PlayerPrefs.Save();
        ResetMapCounters();
    }

    private static void ResetMapCounters()
    {
        quizMobilityBoost = 0;
        potionsBoughtThisMap = 0;
        MapHits = 0;
        MapKills = 0;
        MapGoldEarned = 0;
        MapGoldSpent = 0;
    }

    // Earned once per successfully completed math station, for the current map.
    // Higher ranks increase run speed, jump height and controlled air travel.
    public static void AwardMathMobility()
    {
        quizMobilityBoost = Mathf.Min(2, quizMobilityBoost + 1);
        HUDController.Instance?.ShowToast("THƯỞNG TOÁN: tăng nhẹ di chuyển và lướt NGẮN, giới hạn (" +
            quizMobilityBoost + "/2)", 2.5f);
        HUDController.Instance?.RefreshShopIndicator();
    }

    public static bool BuySpeed(out string feedback)
    {
        if (SpeedLevel >= MaxMobilityLevel) { feedback = "Tốc độ chạy đã đạt cấp tối đa 3/3."; return false; }
        int price = NextSpeedPrice;
        if (!SpendGold(price)) { feedback = "Cần " + price + " vàng để nâng cấp tốc độ chạy."; return false; }
        PlayerPrefs.SetInt(Prefix + "SpeedLevel", SpeedLevel + 1);
        PlayerPrefs.Save();
        feedback = "Nâng cấp CHẠY NHANH cấp " + SpeedLevel + "/3 thành công!";
        return true;
    }

    public static bool BuyJump(out string feedback)
    {
        if (JumpLevel >= MaxMobilityLevel) { feedback = "Sức nhảy đã đạt cấp tối đa 3/3."; return false; }
        int price = NextJumpPrice;
        if (!SpendGold(price)) { feedback = "Cần " + price + " vàng để nâng cấp sức nhảy."; return false; }
        PlayerPrefs.SetInt(Prefix + "JumpLevel", JumpLevel + 1);
        PlayerPrefs.Save();
        feedback = "Nâng cấp NHẢY CAO cấp " + JumpLevel + "/3 thành công!";
        return true;
    }

    // This must ONLY be called after an enemy accepted a sword hit.
    public static void SwordHitConfirmed()
    {
        MapHits++;
        PlayerPrefs.SetInt(Prefix + "SwordHits", TotalSwordHits + 1);
        PlayerPrefs.Save();
        // Damage is equipment-based; confirmed hits are statistics, not permanent free upgrades.
        HUDController.Instance?.RefreshShopIndicator();
    }

    public static void EnemyDefeated(bool isCaptain)
    {
        MapKills++;
        PlayerPrefs.SetInt(Prefix + "EnemiesDefeated", TotalEnemiesDefeated + 1);
        EarnGold(isCaptain ? 100 : 20);
    }

    public static void EarnGold(int amount)
    {
        if (amount <= 0) return;
        int previous = Gold;
        int newBalance = (int)Math.Min(100000000L, (long)previous + amount);
        PlayerPrefs.SetInt(Prefix + "Gold", newBalance);
        PlayerPrefs.Save();
        MapGoldEarned += newBalance - previous;
        HUDController.Instance?.RefreshShopIndicator();
    }

    public static bool BuySword(out string feedback)
    {
        if (SwordOwned) { feedback = "Bạn đã sở hữu Kiếm Thép."; return false; }
        if (!SpendGold(80)) { feedback = "Chưa đủ 80 vàng để mua Kiếm Thép."; return false; }
        PlayerPrefs.SetInt(Prefix + "Sword", 1);
        PlayerPrefs.Save();
        HUDController.Instance?.RefreshShopIndicator();
        feedback = "Mua Kiếm Thép thành công! Sát thương cơ bản +4 (tổng 5).";
        return true;
    }

    public static bool BuyArmor(PlayerHealth target, out string feedback)
    {
        if (target == null) { feedback = "Chưa tìm thấy nhân vật để trang bị giáp"; return false; }
        if (ArmorOwned) { feedback = "Bạn đã sở hữu Giáp Hải Tặc."; return false; }
        if (!SpendGold(100)) { feedback = "Chưa đủ 100 vàng để mua Giáp."; return false; }
        PlayerPrefs.SetInt(Prefix + "Armor", 1);
        PlayerPrefs.Save();
        if (target != null) target.EquipArmor();
        feedback = "Mua Giáp thành công! Máu tối đa +1.";
        return true;
    }

    public static int ShieldCharges => Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "ShieldCharges",0),0,3);
    public static bool BuyShield(out string feedback)
    {
        if (ShieldCharges > 0) { feedback="Khiên còn "+ShieldCharges+" lượt đỡ, dùng hết rồi mua lại"; return false; }
        if (!SpendGold(90)) { feedback="Cần 90 vàng để mua khiên đỡ 3 đòn"; return false; }
        PlayerPrefs.SetInt(Prefix+"ShieldCharges",3); PlayerPrefs.Save();
        feedback="Đã mua khiên: tự đỡ 3 đòn từ quái/bẫy, không đỡ câu hỏi sai hoặc rơi";
        HUDController.Instance?.RefreshShopIndicator();
        return true;
    }
    public static bool TryBlockWithShield()
    {
        if(ShieldCharges<=0) return false;
        PlayerPrefs.SetInt(Prefix+"ShieldCharges",ShieldCharges-1); PlayerPrefs.Save();
        HUDController.Instance?.RefreshShopIndicator();
        return true;
    }

    public static bool BuyPotion(PlayerHealth target, out string feedback)
    {
        if (PotionStock >= MaxPotionsCarried) { feedback = "Túi đã đủ " + MaxPotionsCarried + " bình máu."; return false; }
        if (!SpendGold(30)) { feedback = "Chưa đủ 30 vàng để mua bình máu."; return false; }
        PlayerPrefs.SetInt(Prefix + "Potions", PotionStock + 1);
        PlayerPrefs.Save();
        feedback = "Đã cho Bình Máu vào túi (" + PotionStock + "/" + MaxPotionsCarried + "). Nhấn R hoặc phím 3 khi chơi để uống.";
        HUDController.Instance?.RefreshShopIndicator();
        return true;
    }

    public static bool UsePotion(PlayerHealth target, out string feedback)
    {
        if (target == null) { feedback = "Không tìm thấy nhân vật."; return false; }
        if (PotionStock <= 0) { feedback = "Hết bình máu! Mua thêm ở cửa hàng (B)."; return false; }
        if (PotionsLeftThisMap <= 0) { feedback = "Mỗi map chỉ uống tối đa " + MaxPotionsPerMap + " bình máu."; return false; }
        if (target.CurrentHealth <= 0) { feedback = ""; return false; }
        if (target.CurrentHealth >= target.MaxHealth) { feedback = "Máu đang đầy, chưa cần uống."; return false; }
        PlayerPrefs.SetInt(Prefix + "Potions", PotionStock - 1);
        PlayerPrefs.Save();
        potionsBoughtThisMap++;
        target.Heal(1);
        feedback = "+1 tim! Còn " + PotionStock + " bình, " + PotionsLeftThisMap + " lượt uống ở map này.";
        HUDController.Instance?.RefreshShopIndicator();
        return true;
    }

    private static bool SpendGold(int amount)
    {
        if (amount < 0 || Gold < amount) return false;
        PlayerPrefs.SetInt(Prefix + "Gold", Gold - amount);
        PlayerPrefs.Save();
        MapGoldSpent += amount;
        HUDController.Instance?.RefreshShopIndicator();
        return true;
    }

    public static void RecordCompletedMap(int map, int coins, int score, int math, float seconds)
    {
        if (map < 1 || map > 3) return;
        MathRunnerHistoryData history = ReadHistory();
        history.entries.Insert(0, new MathRunnerMapRecord
        {
            finishedAt = DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
            playerName = string.IsNullOrEmpty(CurrentPlayerName) ? "Người chơi cũ" : CurrentPlayerName,
            map = map,
            coins = Mathf.Max(0, coins),
            score = Mathf.Max(0, score),
            correctMath = Mathf.Max(0, math),
            seconds = Mathf.Max(0, Mathf.RoundToInt(seconds)),
            hits = MapHits,
            enemiesDefeated = MapKills,
            goldEarned = MapGoldEarned,
            goldSpent = MapGoldSpent,
            finalDamage = Damage,
            speedLevel = SpeedLevel,
            jumpLevel = JumpLevel,
            mathMobility = QuizMobilityBoost,
            wrongAnswers = GameManager.Instance != null ? GameManager.Instance.WrongAnswers : 0,
            timeouts = GameManager.Instance != null ? GameManager.Instance.TimeoutAnswers : 0,
            deaths = GameManager.Instance != null ? GameManager.Instance.Deaths : 0
        });
        if (history.entries.Count > MaxHistory)
            history.entries.RemoveRange(MaxHistory, history.entries.Count - MaxHistory);
        PlayerPrefs.SetString(HistoryKey, JsonUtility.ToJson(history));
        PlayerPrefs.Save();
    }

    public static int HistoryCount => ReadHistory().entries.Count;

    public static string GetRecentHistory(int maximum = 6) => GetHistoryPage(0, maximum);

    public static string DisplayName(MathRunnerMapRecord record) => RecordPlayerName(record);

    // V45: structured page for the card-based history dialog.
    public static List<MathRunnerMapRecord> GetHistoryRecords(int offset, int maximum, string playerName = null)
    {
        List<MathRunnerMapRecord> visible = VisibleHistory(playerName);
        List<MathRunnerMapRecord> page = new List<MathRunnerMapRecord>();
        if (visible.Count == 0) return page;
        offset = Mathf.Clamp(offset, 0, visible.Count - 1);
        int end = Mathf.Min(offset + Mathf.Max(1, maximum), visible.Count);
        for (int i = offset; i < end; i++) page.Add(visible[i]);
        return page;
    }

    private static List<MathRunnerMapRecord> VisibleHistory(string playerName)
    {
        List<MathRunnerMapRecord> visible = new List<MathRunnerMapRecord>();
        foreach (MathRunnerMapRecord entry in ReadHistory().entries)
            if (string.IsNullOrEmpty(playerName) ||
                AccountKey(RecordPlayerName(entry)) == AccountKey(playerName))
                visible.Add(entry);
        return visible;
    }

    public static string GetHistoryPage(int offset, int maximum = 4, string playerName = null)
    {
        List<MathRunnerMapRecord> visible = VisibleHistory(playerName);
        if (visible.Count == 0) return "Chưa có lịch sử cho người chơi được chọn.\nHãy hoàn thành một bản đồ để lưu thành tích!";
        offset = Mathf.Clamp(offset, 0, visible.Count - 1);
        int end = Mathf.Min(offset + Mathf.Max(1, maximum), visible.Count);
        StringBuilder sb = new StringBuilder();
        for (int i = offset; i < end; i++)
        {
            MathRunnerMapRecord e = visible[i];
            sb.Append(RecordPlayerName(e).ToUpperInvariant())
                .Append("   |   MAP ").Append(e.map)
                .Append("   |   ").Append(e.finishedAt)
                .Append("   |   ").Append(e.score).Append(" điểm\n")
                .Append("Xu ").Append(e.coins)
                .Append("  •  Toán ").Append(e.correctMath).Append("/3")
                .Append("  •  Quái ").Append(e.enemiesDefeated)
                .Append("  •  Chém ").Append(e.hits)
                .Append("  •  D").Append(e.finalDamage)
                .Append("  •  C").Append(e.speedLevel)
                .Append("/N").Append(e.jumpLevel)
                .Append("  •  ").Append(e.seconds).Append("s")
                .Append("\nSai ").Append(e.wrongAnswers)
                .Append(" / Hết giờ ").Append(e.timeouts)
                .Append(" / Mất mạng ").Append(e.deaths)
                .Append("  •  Vàng +").Append(e.goldEarned).Append("/-").Append(e.goldSpent);
            if (i < end - 1) sb.Append("\n\n");
        }
        return sb.ToString();
    }

    private static MathRunnerHistoryData ReadHistory()
    {
        string value = PlayerPrefs.GetString(HistoryKey, "");
        if (string.IsNullOrEmpty(value)) return new MathRunnerHistoryData();
        try
        {
            MathRunnerHistoryData result = JsonUtility.FromJson<MathRunnerHistoryData>(value);
            if (result != null && result.entries != null) return result;
        }
        catch (Exception ex) { Debug.LogWarning("[MathRunner] Lịch sử lưu cục bộ không hợp lệ: " + ex.Message); }
        return new MathRunnerHistoryData();
    }
}
