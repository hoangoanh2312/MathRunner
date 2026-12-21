using System.Collections.Generic;
using UnityEngine;

// All-time achievements persisted in PlayerPrefs, one set per player account.
// The existing MathRunnerJourneyStats still owns its current-run totals and reset rules.
public static class MathRunnerAchievementStore
{
    private const string Section = "Achievements.";
    private static string Prefix => MathRunnerPlayerProfile.AccountPrefix + Section;
    private static string PrefixFor(string playerName) => MathRunnerPlayerProfile.AccountKey(playerName) + Section;

    public static int TotalScore => PlayerPrefs.GetInt(Prefix + "TotalScore", 0);
    public static int TotalCoins => PlayerPrefs.GetInt(Prefix + "TotalCoins", 0);
    public static int CorrectAnswers => PlayerPrefs.GetInt(Prefix + "CorrectMath", 0);
    public static int CompletedRuns => PlayerPrefs.GetInt(Prefix + "CompletedRuns", 0);
    public static int BestMapScore => PlayerPrefs.GetInt(Prefix + "BestMapScore", 0);
    public static int CompletedMapMask => PlayerPrefs.GetInt(Prefix + "MapMask", 0);
    public static int DistinctMapsCompleted => CountMaps(CompletedMapMask);

    private static int CountMaps(int mask)
    {
        int count = 0;
        for (int i = 0; i < 3; i++) if ((mask & (1 << i)) != 0) count++;
        return count;
    }

    public static bool HasCompletedMap(int number)
    {
        return number >= 1 && number <= 3 && (CompletedMapMask & (1 << (number - 1))) != 0;
    }

    public static void RecordCompletedMap(int map, int coins, int score, int correctMath, float seconds)
    {
        if (map < 1 || map > 3) return;
        coins = Mathf.Max(0, coins);
        score = Mathf.Max(0, score);
        correctMath = Mathf.Clamp(correctMath, 0, GameManager.RequiredMathChallenges);
        PlayerPrefs.SetInt(Prefix + "TotalScore", TotalScore + score);
        PlayerPrefs.SetInt(Prefix + "TotalCoins", TotalCoins + coins);
        PlayerPrefs.SetInt(Prefix + "CorrectMath", CorrectAnswers + correctMath);
        PlayerPrefs.SetInt(Prefix + "CompletedRuns", CompletedRuns + 1);
        PlayerPrefs.SetInt(Prefix + "BestMapScore", Mathf.Max(BestMapScore, score));
        PlayerPrefs.SetInt(Prefix + "MapMask", CompletedMapMask | (1 << (map - 1)));
        PlayerPrefs.Save();
    }

    // ---- Leaderboard across every player name used on this device ------------
    public sealed class LeaderboardEntry
    {
        public string Name;
        public int TotalScore, BestMapScore, MapsCompleted, CompletedRuns;
        public bool IsCurrentPlayer;
    }

    // Players who have finished at least one map, best first:
    // total score, then best single-map score, then maps completed.
    public static List<LeaderboardEntry> Leaderboard()
    {
        string current = MathRunnerPlayerProfile.CurrentPlayerName;
        string currentKey = string.IsNullOrEmpty(current) ? null : MathRunnerPlayerProfile.AccountKey(current);
        List<LeaderboardEntry> board = new List<LeaderboardEntry>();
        foreach (string name in MathRunnerPlayerProfile.GetPlayerNames())
        {
            if (string.IsNullOrEmpty(name)) continue;
            string prefix = PrefixFor(name);
            int runs = PlayerPrefs.GetInt(prefix + "CompletedRuns", 0);
            int total = PlayerPrefs.GetInt(prefix + "TotalScore", 0);
            if (runs <= 0 && total <= 0) continue;
            board.Add(new LeaderboardEntry
            {
                Name = name,
                TotalScore = total,
                BestMapScore = PlayerPrefs.GetInt(prefix + "BestMapScore", 0),
                MapsCompleted = CountMaps(PlayerPrefs.GetInt(prefix + "MapMask", 0)),
                CompletedRuns = runs,
                IsCurrentPlayer = currentKey != null && MathRunnerPlayerProfile.AccountKey(name) == currentKey
            });
        }
        board.Sort((a, b) =>
        {
            int order = b.TotalScore.CompareTo(a.TotalScore);
            if (order == 0) order = b.BestMapScore.CompareTo(a.BestMapScore);
            if (order == 0) order = b.MapsCompleted.CompareTo(a.MapsCompleted);
            return order != 0 ? order : string.CompareOrdinal(a.Name, b.Name);
        });
        return board;
    }
}
