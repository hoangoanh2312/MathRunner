using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuizManager : MonoBehaviour
{
    public static QuizManager Instance { get; private set; }
    public bool IsQuizOpen { get; private set; }

    // Longer questions get more time: one-step 12s, multiply 15s, two-step 18s.
    public static float AnswerSecondsFor(int difficulty) => difficulty >= 3 ? 18f : difficulty == 2 ? 15f : 12f;
    private float AnswerSeconds => AnswerSecondsFor(currentDifficulty);
    private float deadline;
    private int openedFrame;
    private Action onCorrect;
    private int correctIndex;
    private int currentDifficulty;
    private string currentQuestion;
    private bool resolvingAnswer;
    private string[] currentAnswers;
    private float focusLostAt = -1f;

    private void OnApplicationFocus(bool focused)
    {
        if (!focused) focusLostAt = Time.unscaledTime;
        else if (focusLostAt >= 0f)
        {
            if (IsQuizOpen && !resolvingAnswer) deadline += Time.unscaledTime - focusLostAt;
            focusLostAt = -1f;
        }
    }

    public void CancelQuiz()
    {
        StopAllCoroutines();
        IsQuizOpen = resolvingAnswer = false;
        onCorrect = null;
        HUDController.Instance?.HideQuizImmediate();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void ShowQuiz(int difficulty, Action correctCallback)
    {
        if (IsQuizOpen || GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;

        IsQuizOpen = true;
        openedFrame = Time.frameCount;
        resolvingAnswer = false;
        onCorrect = correctCallback;
        currentDifficulty = Mathf.Clamp(difficulty, 1, 3);
        deadline = Time.unscaledTime + AnswerSeconds;
        BuildQuestion(currentDifficulty, out currentQuestion, out currentAnswers, out correctIndex);

        GameManager.Instance?.SetGameplayPaused(true);
        HUDController.Instance?.ShowQuiz(currentDifficulty, currentQuestion, currentAnswers, SubmitAnswer);
        HUDController.Instance?.SetQuizCountdown(AnswerSeconds);
        if (DemoMode.Invincible) HUDController.Instance?.MarkDemoAnswer(correctIndex);
    }

    private void Update()
    {
        if (!IsQuizOpen || resolvingAnswer || !Application.isFocused) return;
        if (DemoMode.Invincible)
        {
            // V46 demo: no time pressure, and F10 answers correctly.
            deadline = Time.unscaledTime + AnswerSeconds;
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null && keyboard.f10Key.wasPressedThisFrame) SubmitAnswer(correctIndex);
            if (!IsQuizOpen || resolvingAnswer) return;
        }
        float remaining = Mathf.Max(0f, deadline - Time.unscaledTime);
        HUDController.Instance?.SetQuizCountdown(remaining);
        if (remaining <= 0f) SubmitAnswer(-1);
    }

    private void SubmitAnswer(int selectedIndex)
    {
        if (!IsQuizOpen || resolvingAnswer || !Application.isFocused || Time.frameCount == openedFrame) return;

        // An input delivered on/after the deadline must not beat the timer by Update order.
        if (Time.unscaledTime >= deadline) selectedIndex = -1;
        if (selectedIndex < -1 || selectedIndex >= 4) return;
        if (selectedIndex == correctIndex)
        {
            resolvingAnswer = true;
            AudioManager.Instance?.PlayCorrect();
            HUDController.Instance?.ShowAnswerResult(selectedIndex, true);
            HUDController.Instance?.SetQuizFeedback("CHÍNH XÁC! " + ExplainQuestion(currentQuestion), true);
            StartCoroutine(CompleteCorrectAnswer());
            return;
        }

        resolvingAnswer = true;
        AudioManager.Instance?.PlayWrong();
        HUDController.Instance?.ShowAnswerResult(selectedIndex, false);
        GameManager.Instance?.RegisterWrongAnswer(selectedIndex < 0);
        HUDController.Instance?.SetQuizFeedback((selectedIndex < 0 ? "HẾT GIỜ! −1 tim. " : "SAI! −1 tim. ") +
            ExplainQuestion(currentQuestion) + "\nĐọc lời giải, sau đó thử một câu mới.", false);

        GameObject player = GameObject.Find("Player");
        PlayerHealth health = player != null ? player.GetComponent<PlayerHealth>() : null;
        // The last heart is removed only AFTER the explanation has been read;
        // otherwise the map reload would close the panel before the player sees it.
        bool lethal = health != null && health.CurrentHealth <= 1;
        if (lethal)
            HUDController.Instance?.SetQuizFeedback((selectedIndex < 0 ? "HẾT GIỜ! Hết tim. " : "SAI! Hết tim. ") +
                ExplainQuestion(currentQuestion) + "\nBạn sẽ chơi lại map này.", false);
        else if (health != null)
            health.TakeQuizDamage();
        StartCoroutine(ResolveWrongAnswer(lethal ? health : null));
    }

    private IEnumerator ResolveWrongAnswer(PlayerHealth lethalTarget)
    {
        float readingTime = lethalTarget != null ? 3.2f : 2.8f;
        while (readingTime > 0f)
        {
            if (Application.isFocused) readingTime -= Time.unscaledDeltaTime;
            yield return null;
        }

        if (lethalTarget != null)
        {
            // Consumes a life: GameManager cancels this quiz and reloads the map
            // (or shows Game Over). Close defensively if that did not happen.
            lethalTarget.TakeQuizDamage();
            if (IsQuizOpen)
            {
                CancelQuiz();
                GameManager.Instance?.SetGameplayPaused(false);
            }
            yield break;
        }
        if (GameManager.Instance != null && (GameManager.Instance.LevelFailed || GameManager.Instance.IsRecoveringLife))
        {
            CancelQuiz();
            yield break;
        }

        string previous = currentQuestion;
        for (int i = 0; i < 8; i++)
        {
            BuildQuestion(currentDifficulty, out currentQuestion, out currentAnswers, out correctIndex);
            if (currentQuestion != previous) break;
        }
        HUDController.Instance?.ShowQuiz(currentDifficulty, currentQuestion, currentAnswers, SubmitAnswer);
        openedFrame = Time.frameCount;
        deadline = Time.unscaledTime + AnswerSeconds;
        HUDController.Instance?.SetQuizCountdown(AnswerSeconds);
        if (DemoMode.Invincible) HUDController.Instance?.MarkDemoAnswer(correctIndex);
        resolvingAnswer = false;
    }

    private IEnumerator CompleteCorrectAnswer()
    {
        float readingTime = 1.6f;
        while (readingTime > 0f)
        {
            if (Application.isFocused) readingTime -= Time.unscaledDeltaTime;
            yield return null;
        }
        IsQuizOpen = false;
        resolvingAnswer = false;
        HUDController.Instance?.HideQuizImmediate();
        onCorrect?.Invoke();
        onCorrect = null;
        GameManager.Instance?.SetGameplayPaused(false);
        HUDController.Instance?.ShowToast("Chính xác! +100 điểm, +"+GameManager.QuizGoldReward(currentDifficulty)+" vàng", 1.8f);
    }

    // Uses the generated expression itself, so the explanation cannot drift from its answer.
    public static string ExplainQuestion(string question)
    {
        var matches = System.Text.RegularExpressions.Regex.Matches(question, @"\d+");
        if (matches.Count < 2) return "Hãy tính từng bước.";
        int a = int.Parse(matches[0].Value), b = int.Parse(matches[1].Value);
        if (matches.Count == 2)
        {
            int value = question.Contains("×") ? a * b : question.Contains("−") ? a - b : a + b;
            return question.Replace("?", value.ToString());
        }
        int c = int.Parse(matches[2].Value);
        if (question.Contains("("))
            return $"{a} + {b} = {a+b}; {a+b} × {c} = {(a+b)*c}.";
        if (question.IndexOf("×", StringComparison.Ordinal) < question.IndexOf("+", StringComparison.Ordinal))
            return $"{a} × {b} = {a*b}; {a*b} + {c} = {a*b+c}.";
        return $"{b} × {c} = {b*c}; {a} + {b*c} = {a+b*c}.";
    }

    private static string BuildHint(string question, int difficulty)
    {
        if (question.Contains("(")) return "Gợi ý: tính trong ngoặc trước, sau đó làm bước còn lại.";
        if (question.Contains("×") && (question.Contains("+") || question.Contains("−")))
            return "Gợi ý: làm phép nhân trước, rồi mới cộng hoặc trừ.";
        if (question.Contains("×")) return "Gợi ý: hãy cộng lặp lại một thừa số.";
        if (question.Contains("−")) return "Gợi ý: bắt đầu từ số lớn rồi đếm lùi.";
        if (question.Contains("+")) return "Gợi ý: tách số nhỏ thành phần dễ cộng trước.";
        return difficulty >= 3 ? "Gợi ý: tính từng bước, đừng vội." : "Gợi ý: thử tính lại thật chậm.";
    }

    private static void BuildQuestion(int difficulty, out string question, out string[] answers, out int answerIndex)
    {
        string scene = SceneManager.GetActiveScene().name;
        int level = scene == "Level03_GhostShip" ? 3 : scene == "Level02_PirateCave" ? 2 : 1;
        BuildForLevel(level, difficulty, out question, out answers, out answerIndex);
    }

    private static void BuildForLevel(int level, int difficulty, out string question, out string[] answers, out int answerIndex)
    {
        int correct;
        int a, b, c;
        if (difficulty == 1)
        {
            a = UnityEngine.Random.Range(28 + 35 * level, 95 + 65 * level);
            b = UnityEngine.Random.Range(17, 39 + 20 * level);
            bool subtract = UnityEngine.Random.value < .5f;
            if (a < b) (a,b) = (b,a);
            correct = subtract ? a-b : a+b;
            question = a + (subtract ? " − " : " + ") + b + " = ?";
        }
        else if (difficulty == 2)
        {
            a = UnityEngine.Random.Range(6, 11 + level * 2);
            b = UnityEngine.Random.Range(4, 10 + level);
            c = level >= 2 ? UnityEngine.Random.Range(7, 25) : 0;
            correct = a*b+c;
            question = a + " × " + b + (c > 0 ? " + " + c : "") + " = ?";
        }
        else
        {
            a = UnityEngine.Random.Range(15, 30 + level * 5);
            b = UnityEngine.Random.Range(3, 7 + level);
            c = UnityEngine.Random.Range(3, 8 + level);
            bool brackets = UnityEngine.Random.value < .5f;
            correct = brackets ? (a+b)*c : a+b*c;
            question = brackets ? "(" + a + " + " + b + ") × " + c + " = ?" : a + " + " + b + " × " + c + " = ?";
        }
        answers = MakeChoices(correct, 1, out answerIndex);
    }

    // Distractors share the correct answer's units digit (typical carry/borrow
    // mistakes of ±10/±20/+30), so the units digit alone cannot reveal the answer.
    private static readonly int[] DistractorOffsets = { -20, -10, 10, 20, 30 };
    private static string[] MakeChoices(int correct, int step, out int answerIndex)
    {
        correct = Mathf.Max(0, correct);
        List<int> pool = new List<int>();
        foreach (int offset in DistractorOffsets)
            if (correct + offset >= 0) pool.Add(correct + offset);
        Shuffle(pool);
        List<int> options = new List<int> { correct };
        for (int i = 0; i < pool.Count && options.Count < 4; i++) options.Add(pool[i]);
        Shuffle(options);
        answerIndex = options.IndexOf(correct);
        string[] answers = new string[4];
        for (int i = 0; i < answers.Length; i++) answers[i] = options[i].ToString();
        return answers;
    }

    private static void Shuffle(List<int> items)
    {
        for (int i = items.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (items[i], items[j]) = (items[j], items[i]);
        }
    }

}
