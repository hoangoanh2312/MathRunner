using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event Action<int, int> CoinsChanged;
    public event Action<int> ScoreChanged;
    public event Action<Vector3> CheckpointChanged;
    public event Action<int, int> MathProgressChanged;

    public const int RequiredMathChallenges = 3;
    private readonly HashSet<int> solvedMathChallenges = new HashSet<int>();

    public int Coins { get; private set; }
    public int TotalCoins { get; private set; }
    public int Score { get; private set; }
    public bool LevelCompleted { get; private set; }
    public Vector3 RespawnPosition { get; private set; }
    public int SolvedMathChallenges => solvedMathChallenges.Count;
    // V38: one rule for every map — all coins AND all three math stations
    // (Map 3 additionally requires the Captain). If a map failed to spawn any
    // coins (TotalCoins == 0) the coin condition is waived instead of soft-locking.
    public bool CanOpenTreasure =>
        SolvedMathChallenges >= RequiredMathChallenges && Coins >= TotalCoins;
    public bool CanOpenMap2Treasure => CanOpenTreasure;
    public const int GoldPerCoin = 5;
    public const int FinalChestFirstClearGold = 250;
    public int FinalChestGoldAwarded { get; private set; }

    private PlayerController playerController;
    private float elapsedTime;
    public const int StartingLives = 3;
    private static int journeyLives = StartingLives;
    public int LivesRemaining => journeyLives;
    public bool IsRecoveringLife { get; private set; }
    public static void ResetJourneyLives() { journeyLives=StartingLives; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetLifeSession() { ResetJourneyLives(); }
    public int Deaths { get; private set; }
    // Set only for the scene reloaded after losing a life. Statistics of the
    // current map survive that reload so history does not always show 0 deaths.
    public bool IsRetryAfterLifeLoss { get; private set; }
    private static string pendingRetryScene;
    private static int pendingDeaths, pendingWrong, pendingTimeouts;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRetryCarry() { pendingRetryScene = null; pendingDeaths = pendingWrong = pendingTimeouts = 0; }
    public int WrongAnswers { get; private set; }
    public int TimeoutAnswers { get; private set; }
    public bool LevelFailed { get; private set; }
    public bool IsOpeningChest { get; private set; }
    public void BeginChestOpening()
    {
        IsOpeningChest = true;
        SetGameplayPaused(true);
    }

    public bool HasStarted { get; private set; }
    public bool IsPaused { get; private set; }
    public bool IsPlaying => HasStarted && !LevelCompleted && !LevelFailed && !IsRecoveringLife && !IsPaused;

    private void Update()
    {
        if (HasStarted && !LevelCompleted && !LevelFailed && Application.isFocused &&
            (!IsPaused || (QuizManager.Instance != null && QuizManager.Instance.IsQuizOpen)))
            elapsedTime += Time.unscaledDeltaTime;
    }

    public void StartAttempt()
    {
        if (LevelCompleted || LevelFailed || HasStarted) return;
        HasStarted = true;
        SetGameplayPaused(false);
        HUDController.Instance?.SetLives(LivesRemaining);
    }

    public void RegisterWrongAnswer(bool timedOut)
    {
        if (LevelCompleted || LevelFailed) return;
        if (timedOut) TimeoutAnswers++; else WrongAnswers++;
    }

    // A life is consumed only when HP reaches zero. Falling always costs a heart.
    public bool ConsumeLife()
    {
        if (LevelCompleted || LevelFailed || IsRecoveringLife) return false;
        Deaths++;
        journeyLives = Mathf.Max(0, journeyLives - 1);
        HUDController.Instance?.SetLives(LivesRemaining);
        if (LivesRemaining > 0) return true;
        LevelFailed = true;
        QuizManager.Instance?.CancelQuiz();
        SetGameplayPaused(true);
        MathRunnerPlayerProfile.RollbackUnfinishedMap();
        HUDController.Instance?.ShowGameOver(Coins, Score, ElapsedTime);
        if (Application.isPlaying) StartCoroutine(ReturnToFirstMapAfterLoss());
        return false;
    }

    public void ReloadAfterLifeLoss()
    {
        if (LevelFailed || IsRecoveringLife) return;
        IsRecoveringLife=true;
        QuizManager.Instance?.CancelQuiz();
        SetGameplayPaused(true);
        MathRunnerPlayerProfile.RollbackUnfinishedMap();
        HUDController.Instance?.ShowToast("HẾT TIM! Chơi lại map này, còn "+LivesRemaining+" mạng",1.2f);
        if(Application.isPlaying) StartCoroutine(ReloadCurrentAfterLifeLoss());
    }
    private IEnumerator ReloadCurrentAfterLifeLoss()
    {
        yield return new WaitForSecondsRealtime(.8f);
        pendingRetryScene = SceneManager.GetActiveScene().name;
        pendingDeaths = Deaths;
        pendingWrong = WrongAnswers;
        pendingTimeouts = TimeoutAnswers;
        RestartLevel();
    }
    public const float GameOverAutoReturnSeconds = 6f;
    private IEnumerator ReturnToFirstMapAfterLoss()
    {
        yield return new WaitForSecondsRealtime(GameOverAutoReturnSeconds);
        if (!SceneLoader.IsLoading) RestartJourney();
    }
    public void RestartJourney()
    {
        const string first="Level01_PirateIsland";
        if(!Application.CanStreamedLevelBeLoaded(first)) { ReturnToMainMenu(); return; }
        MathRunnerPlayerProfile.RollbackUnfinishedMap();
        ResetJourneyLives();
        MathRunnerJourneyStats.BeginNewJourney();
        SceneLoader.Load(first, "Bắt đầu lại hành trình từ Map 1");
    }
    public static int QuizGoldReward(int difficulty)
    {
        return difficulty>=3 ? 110 : difficulty==2 ? 70 : 40;
    }

    public void ReturnToMainMenu()
    {
        const string menu = "MainMenu";
        if (!Application.CanStreamedLevelBeLoaded(menu))
        {
            HUDController.Instance?.ShowToast("Không tìm thấy MainMenu trong Build Settings.", 3f);
            return;
        }
        MathRunnerPlayerProfile.RollbackUnfinishedMap();
        SceneLoader.Load(menu);
    }

    public float ElapsedTime => elapsedTime;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        MathRunnerPlayerProfile.BeginMap();
        if (pendingRetryScene != null && pendingRetryScene == SceneManager.GetActiveScene().name)
        {
            IsRetryAfterLifeLoss = true;
            Deaths = pendingDeaths;
            WrongAnswers = pendingWrong;
            TimeoutAnswers = pendingTimeouts;
        }
        pendingRetryScene = null;
        pendingDeaths = pendingWrong = pendingTimeouts = 0;

        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            RespawnPosition = player.transform.position;
            playerController = player.GetComponent<PlayerController>();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f;
        }
    }

    public void ConfigureLevel(int totalCoins, Vector3 startPosition)
    {
        TotalCoins = Mathf.Max(0, totalCoins);
        RespawnPosition = startPosition;
        CoinsChanged?.Invoke(Coins, TotalCoins);
        ScoreChanged?.Invoke(Score);
        HUDController.Instance?.SetCoins(Coins, TotalCoins);
        HUDController.Instance?.SetScore(Score);
        HUDController.Instance?.SetLives(LivesRemaining);
        HUDController.Instance?.SetMathProgress(SolvedMathChallenges, RequiredMathChallenges);
    }

    public bool RegisterSolvedMathChallenge(int challengeNumber)
    {
        if (challengeNumber < 1 || challengeNumber > RequiredMathChallenges ||
            !solvedMathChallenges.Add(challengeNumber))
        {
            return false;
        }

        MathRunnerPlayerProfile.EarnGold(QuizGoldReward(challengeNumber));
        MathProgressChanged?.Invoke(SolvedMathChallenges, RequiredMathChallenges);
        HUDController.Instance?.SetMathProgress(SolvedMathChallenges, RequiredMathChallenges);
        return true;
    }

    public void AddCoin(int scoreValue = 10)
    {
        if (!IsPlaying) return;
        Coins++;
        MathRunnerPlayerProfile.EarnGold(GoldPerCoin);
        // Defensive: never show a misleading "8/0" when component Start order varies.
        TotalCoins = Mathf.Max(TotalCoins, Coins);
        Score += Mathf.Max(0, scoreValue);
        CoinsChanged?.Invoke(Coins, TotalCoins);
        ScoreChanged?.Invoke(Score);
        HUDController.Instance?.SetCoins(Coins, TotalCoins);
        HUDController.Instance?.SetScore(Score);
    }

    public void AddScore(int amount)
    {
        Score += Mathf.Max(0, amount);
        ScoreChanged?.Invoke(Score);
        HUDController.Instance?.SetScore(Score);
    }

    public void SetCheckpoint(Vector3 position)
    {
        RespawnPosition = position;
        CheckpointChanged?.Invoke(position);
        HUDController.Instance?.ShowToast("Đã lưu điểm hồi sinh!", 1.5f);
    }

    public void RespawnPlayer(Transform player, Rigidbody2D body)
    {
        if (player == null)
        {
            return;
        }

        if (body != null)
        {
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            body.position = new Vector2(RespawnPosition.x, RespawnPosition.y);
        }
        else
        {
            player.position = RespawnPosition;
        }
    }

    public void SetGameplayPaused(bool paused)
    {
        paused = paused || LevelCompleted || LevelFailed || IsRecoveringLife || IsOpeningChest || !HasStarted;
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;

        if (playerController == null)
        {
            GameObject player = GameObject.Find("Player");
            if (player != null)
            {
                playerController = player.GetComponent<PlayerController>();
            }
        }

        playerController?.SetInputEnabled(!paused);
    }

    public void CompleteLevel()
    {
        if (LevelCompleted || LevelFailed || !HasStarted)
        {
            return;
        }

        if (!CanOpenTreasure)
        {
            HUDController.Instance?.ShowToast(GetTreasureLockMessage(), 2.5f);
            return;
        }

        IsOpeningChest = false;
        LevelCompleted = true;
        AddScore(250);
        MathRunnerPlayerProfile.CommitMap();
        MathRunnerJourneyStats.Record(1, Coins, Score, ElapsedTime, SolvedMathChallenges);
        SetGameplayPaused(true);
        HUDController.Instance?.ShowResult(Coins, TotalCoins, Score, ElapsedTime);
        StartCoroutine(AdvanceToMap2());
    }

    private IEnumerator AdvanceToMap2()
    {
        yield return new WaitForSecondsRealtime(1.8f);
        Time.timeScale = 1f;
        const string nextScene = "Level02_PirateCave";
        if (Application.CanStreamedLevelBeLoaded(nextScene))
        {
            SceneLoader.Load(nextScene, "Vàng và đồ đã được lưu");
        }
        else
        {
            Debug.LogError("[MathRunner] Level02_PirateCave is not available in Build Settings.");
            SetGameplayPaused(true);
            HUDController.Instance?.ShowTransitionFailure("Không tìm thấy Map 2 trong Build Settings.");
        }
    }

    public string GetMap2TreasureLockMessage() => GetTreasureLockMessage();

    public string GetTreasureLockMessage()
    {
        int pendingStations = Mathf.Max(0, RequiredMathChallenges - SolvedMathChallenges);
        int pendingCoins = Mathf.Max(0, TotalCoins - Coins);
        if (pendingStations > 0 && pendingCoins > 0)
            return $"Rương còn khóa! Thiếu {pendingStations} trạm toán và {pendingCoins} xu.";
        if (pendingStations > 0)
            return $"Rương còn khóa! Cần giải thêm {pendingStations} trạm toán.";
        if (pendingCoins > 0)
            return $"Rương còn khóa! Cần thu thêm {pendingCoins} xu.";
        return "Đã đủ điều kiện mở kho báu!";
    }

    // Map 2 transitions to Map 3. Map 1's CompleteLevel / AdvanceToMap2 remain unchanged.
    public void CompleteMap2()
    {
        if (LevelCompleted || LevelFailed || !HasStarted || SceneManager.GetActiveScene().name != "Level02_PirateCave") return;
        if (!CanOpenMap2Treasure)
        {
            HUDController.Instance?.ShowToast(GetMap2TreasureLockMessage(), 2f);
            return;
        }
        IsOpeningChest = false;
        LevelCompleted = true;
        AddScore(250);
        MathRunnerPlayerProfile.CommitMap();
        MathRunnerJourneyStats.Record(2, Coins, Score, ElapsedTime, SolvedMathChallenges);
        SetGameplayPaused(true);
        HUDController.Instance?.ShowMap2Transition(Coins, TotalCoins, Score, ElapsedTime);
        StartCoroutine(AdvanceToMap3());
    }

    private IEnumerator AdvanceToMap3()
    {
        yield return new WaitForSecondsRealtime(2.0f);
        const string nextScene = "Level03_GhostShip";
        Time.timeScale = 1f;
        if (Application.CanStreamedLevelBeLoaded(nextScene))
            SceneLoader.Load(nextScene, "Vàng và đồ đã được lưu");
        else
        {
            Debug.LogError("[MathRunner] Map 3 scene absent from Build Settings: " + nextScene);
            SetGameplayPaused(true);
            HUDController.Instance?.ShowTransitionFailure("Không tìm thấy Map 3 trong Build Settings.");
        }
    }

    public bool CanOpenMap3Treasure =>
        SceneManager.GetActiveScene().name == "Level03_GhostShip" &&
        SolvedMathChallenges >= RequiredMathChallenges &&
        TotalCoins > 0 && Coins >= TotalCoins && Map3CaptainSpirit.IsDefeated;

    public string GetMap3TreasureLockMessage()
    {
        int math = Mathf.Max(0, RequiredMathChallenges - SolvedMathChallenges);
        int coin = Mathf.Max(0, TotalCoins - Coins);
        if (math > 0) return $"Kho báu khóa: còn {math} trạm toán chưa giải.";
        if (coin > 0) return $"Kho báu khóa: còn {coin} xu chưa lấy.";
        if (!Map3CaptainSpirit.IsDefeated) return "Kho báu khóa: hãy đánh bại Thuyền Trưởng Ma (phím Q).";
        return "Đã đủ điều kiện mở kho báu cuối!";
    }

    public void CompleteMap3()
    {
        if (LevelCompleted || LevelFailed || !HasStarted || !CanOpenMap3Treasure) return;
        float finishingTime = ElapsedTime;
        IsOpeningChest = false;
        LevelCompleted = true;
        AddScore(400);
        // The big treasure gold is paid once per profile; replaying Map 3 must
        // not become an endless 250-gold farm.
        bool firstClear = !MathRunnerAchievementStore.HasCompletedMap(3);
        if (firstClear) MathRunnerPlayerProfile.EarnGold(FinalChestFirstClearGold);
        MathRunnerPlayerProfile.CommitMap();
        MathRunnerJourneyStats.Record(3, Coins, Score, finishingTime, SolvedMathChallenges);
        SetGameplayPaused(true);
        FinalChestGoldAwarded = firstClear ? FinalChestFirstClearGold : 0;
        HUDController.Instance?.ShowMap3FinalVictory(Coins, TotalCoins, Score, finishingTime);
    }

    public void RestartLevel()
    {
        MathRunnerPlayerProfile.RollbackUnfinishedMap();
        string scene = SceneManager.GetActiveScene().name;
        int map = scene == "Level03_GhostShip" ? 3 : scene == "Level02_PirateCave" ? 2 : 1;
        MathRunnerJourneyStats.ResetMapOnReplay(map);
        SceneLoader.Load(scene, IsRecoveringLife ? "Mất 1 mạng • Còn " + LivesRemaining + " mạng" : "Chơi lại map " + map);
    }
}
