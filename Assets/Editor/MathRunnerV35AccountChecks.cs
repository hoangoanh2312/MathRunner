#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

public static class MathRunnerV35AccountChecks
{
    [MenuItem("MathRunner/Validate V35 Separate Accounts")]
    public static void ValidateAccounts()
    {
        if (Application.isPlaying) throw new Exception("Stop Play Mode before running account checks");
        const string active="MathRunner.CurrentPlayerName.V25", registry="MathRunner.AccountNames.V35";
        bool hadActive=PlayerPrefs.HasKey(active), hadRegistry=PlayerPrefs.HasKey(registry);
        string oldActive=PlayerPrefs.GetString(active,""), oldRegistry=PlayerPrefs.GetString(registry,"");
        string a="TestA_"+Guid.NewGuid().ToString("N").Substring(0,10);
        string b="TestB_"+Guid.NewGuid().ToString("N").Substring(0,10);
        try
        {
            Check(MathRunnerPlayerProfile.SelectPlayerName(a),"Select A");
            Check(MathRunnerPlayerProfile.Gold==0 && !MathRunnerPlayerProfile.SwordOwned,"Fresh A");
            MathRunnerPlayerProfile.EarnGold(200);
            Check(MathRunnerPlayerProfile.BuySword(out _) && MathRunnerPlayerProfile.Gold==120,"A sword transaction");
            Check(!MathRunnerPlayerProfile.BuySword(out _) && MathRunnerPlayerProfile.Gold==120,"No double spend");
            MathRunnerAchievementStore.RecordCompletedMap(1,20,300,3,60f);
            Check(MathRunnerPlayerProfile.SelectPlayerName(b),"Select B");
            Check(MathRunnerPlayerProfile.Gold==0 && !MathRunnerPlayerProfile.SwordOwned &&
                MathRunnerPlayerProfile.SpeedLevel==0 && MathRunnerAchievementStore.TotalScore==0,"B isolated from A");
            Check(!MathRunnerPlayerProfile.BuySword(out _) && MathRunnerPlayerProfile.Gold==0,"Reject poor purchase");
            MathRunnerPlayerProfile.EarnGold(90);
            Check(MathRunnerPlayerProfile.BuySword(out _) && MathRunnerPlayerProfile.Gold==10,"B buys independently");
            MathRunnerPlayerProfile.SelectPlayerName("  "+a.ToLowerInvariant()+"  ");
            Check(MathRunnerPlayerProfile.Gold==120 && MathRunnerPlayerProfile.SwordOwned &&
                MathRunnerAchievementStore.TotalScore==300,"Returning A retains its own data");
            Check(MathRunnerPlayerProfile.AccountKey("Oa\u0300nh")==MathRunnerPlayerProfile.AccountKey("Oành"),"Unicode identity");
            Debug.Log("[V35] Account isolation and real sword transactions passed. Test accounts removed; previous active name restored.");
        }
        finally
        {
            string[] keys={"Gold","Sword","Armor","SpeedLevel","JumpLevel","SwordHits","EnemiesDefeated",
                "Achievements.TotalScore","Achievements.TotalCoins","Achievements.CorrectMath","Achievements.CompletedRuns",
                "Achievements.BestMapScore","Achievements.MapMask"};
            foreach(string name in new[]{a,b}) foreach(string key in keys) PlayerPrefs.DeleteKey(MathRunnerPlayerProfile.AccountKey(name)+key);
            if(hadActive) PlayerPrefs.SetString(active,oldActive); else PlayerPrefs.DeleteKey(active);
            if(hadRegistry) PlayerPrefs.SetString(registry,oldRegistry); else PlayerPrefs.DeleteKey(registry);
            PlayerPrefs.Save();
            MathRunnerPlayerProfile.BeginJourney();
        }
    }
    private static void Check(bool value,string message) { if(!value) throw new Exception("[V35] "+message); }
}
#endif
