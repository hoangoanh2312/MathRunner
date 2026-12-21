using UnityEngine;

// Persist only real completed-map results; avoid invented campaign totals.
public static class MathRunnerJourneyStats
{
    private static readonly bool[] recorded = new bool[4];
    private static readonly int[] mapCoins = new int[4];
    private static readonly int[] mapScore = new int[4];
    private static readonly int[] mapMath = new int[4];
    private static readonly float[] mapTime = new float[4];
    public static int TotalCoins { get; private set; }
    public static int TotalScore { get; private set; }
    public static int TotalMath { get; private set; }
    public static float TotalTime { get; private set; }
    public static int CompletedMaps { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRuntimeStatics() { BeginNewJourney(); }

    public static void BeginNewJourney()
    {
        for (int i=0;i<recorded.Length;i++)
        {
            recorded[i]=false;mapCoins[i]=0;mapScore[i]=0;mapMath[i]=0;mapTime[i]=0f;
        }
        TotalCoins=0;TotalScore=0;TotalMath=0;TotalTime=0f;CompletedMaps=0;
    }
    public static void Record(int map, int coins, int score, float time, int math)
    {
        if (map<1 || map>3 || recorded[map]) return;
        recorded[map]=true;
        CompletedMaps++;
        mapCoins[map]=Mathf.Max(0,coins);
        mapScore[map]=Mathf.Max(0,score);
        mapMath[map]=Mathf.Clamp(math,0,GameManager.RequiredMathChallenges);
        mapTime[map]=Mathf.Max(0f,time);
        TotalCoins+=mapCoins[map];
        TotalScore+=mapScore[map];
        TotalMath+=mapMath[map];
        TotalTime+=mapTime[map];
        // Keep the in-memory journey summary unchanged; store only results
        // from genuinely completed maps for the main menu across app launches.
        MathRunnerAchievementStore.RecordCompletedMap(map,mapCoins[map],mapScore[map],mapMath[map],mapTime[map]);
        MathRunnerPlayerProfile.RecordCompletedMap(map,mapCoins[map],mapScore[map],mapMath[map],mapTime[map]);
    }
    public static void ResetMapOnReplay(int map)
    {
        if (map < 1 || map > 3 || !recorded[map]) return;
        recorded[map]=false;CompletedMaps=Mathf.Max(0,CompletedMaps-1);
        TotalCoins-=mapCoins[map];TotalScore-=mapScore[map];
        TotalMath-=mapMath[map];TotalTime=Mathf.Max(0f,TotalTime-mapTime[map]);
        mapCoins[map]=0;mapScore[map]=0;mapMath[map]=0;mapTime[map]=0f;
    }
}
