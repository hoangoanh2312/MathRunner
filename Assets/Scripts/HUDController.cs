using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HUDController : MonoBehaviour
{
    public static HUDController Instance { get; private set; }

    private Font uiFont;
    private Canvas canvas;
    private Text healthText;
    private Text coinText;
    private Text mathProgressText;
    private Text scoreText;
    private Text timerText;
    private Text toastText;
    private GameObject toastPanel;
    private Text quizHeaderText;
    private Text quizQuestionText;
    private Text quizFeedbackText;
    private Text npcSpeakerText;
    private Text npcMessageText;
    private Text soundButtonText;
    private GameObject stationHint;
    private Text stationHintText;
    private GameObject startPanel;
    private GameObject quizPanel;
    private GameObject pausePanel;
    private GameObject resultPanel;
    private GameObject npcDialogPanel;
    private GameObject quickGuideBar;
    private GameObject shopPanel;
    private int shopOpenedFrame = -10;
    private Text shopGoldText;
    private Text shopFeedbackText;
    private Text shopIndicatorText;
    private Text quizCountdownText;
    private Image quizTimeFill;
    private Sprite quizFillSprite;
    private int npcOpenedFrame;
    private float quizCountdownMax = 12f;
    // Frame in which a dialog/quiz was closed. World interactions (NPC, station,
    // chest) ignore E/F in that frame so one press cannot both close a panel and
    // immediately reopen another one, regardless of script Update order.
    public static int LastPanelClosedFrame { get; private set; } = -10;
    public static bool InteractionKeyConsumedThisFrame => Time.frameCount <= LastPanelClosedFrame;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetPanelFrame() => LastPanelClosedFrame = -10;   // frameCount restarts on Play
    private Button[] answerButtons = new Button[4];
    private Image[] answerFrames = new Image[4];
    private Action<int> answerCallback;
    private Action npcDialogCallback;
    private Coroutine toastRoutine;
    private bool pauseMenuOpen;
    private Text livesText;
    private bool gameOverOpen;
    private GameObject abandonPanel;

    public bool HasModalOpen => (GameManager.Instance != null && (GameManager.Instance.IsOpeningChest || GameManager.Instance.IsRecoveringLife)) || (startPanel != null && startPanel.activeSelf) ||
        (quizPanel != null && quizPanel.activeSelf) || (npcDialogPanel != null && npcDialogPanel.activeSelf) ||
        (resultPanel != null && resultPanel.activeSelf) || (abandonPanel != null && abandonPanel.activeSelf);

    public void SetLives(int value)
    {
        if (livesText != null) livesText.text = "MẠNG " + value + "/" + GameManager.StartingLives + "   KHIÊN " + MathRunnerPlayerProfile.ShieldCharges;
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused && GameManager.Instance != null && GameManager.Instance.IsPlaying &&
            !HasModalOpen && !pauseMenuOpen && (shopPanel == null || !shopPanel.activeSelf)) TogglePauseMenu();
    }

    public void ShowGameOver(int coins, int score, float seconds)
    {
        gameOverOpen = true;
        pauseMenuOpen = false;
        pausePanel.SetActive(false);
        shopPanel.SetActive(false);
        npcDialogPanel.SetActive(false);
        if (abandonPanel != null) abandonPanel.SetActive(false);
        HideQuizImmediate();
        HideToastNow();
        resultPanel.SetActive(true);
        Transform frame = resultPanel.transform.Find("ResultFrame");
        if (frame != null) frame.gameObject.SetActive(false);

        // V47: dark red-tinted backdrop + framed card in the same style as the map-clear screen.
        GameObject overlay = CreatePanel("GameOverOverlay", resultPanel.transform, new Color(.06f, .01f, .02f, .86f));
        StretchFull(overlay.GetComponent<RectTransform>());
        GameObject card = CreatePanel("GameOverCard", overlay.transform, Color.white);
        Image cardImage = card.GetComponent<Image>();
        cardImage.sprite = Resources.Load<Sprite>("MathRunnerMenu/MenuPanel");
        cardImage.type = Image.Type.Sliced;
        if (cardImage.sprite == null) cardImage.color = navy;
        SetRect(card.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(880f, 590f), Vector2.zero);
        Transform c = card.transform;

        // Three lost hearts above a red title halo.
        Image halo = VictoryArt("TitleHalo", c, "RewardGlowV45", new Vector2(620f, 150f), new Vector2(0f, 168f));
        halo.color = new Color(1f, .25f, .2f, .32f);
        Image[] hearts = new Image[GameManager.StartingLives];
        for (int i = 0; i < hearts.Length; i++)
        {
            float x = (i - (hearts.Length - 1) * .5f) * 62f;
            hearts[i] = VictoryArt("LostHeart" + i, c, "Heart", new Vector2(46f, 46f), new Vector2(x, 236f));
            hearts[i].color = new Color(.32f, .30f, .34f, .95f);
            Text cross = CreateText("Cross", hearts[i].transform, "×", 30, TextAnchor.MiddleCenter);
            cross.fontStyle = FontStyle.Bold;
            cross.color = new Color(1f, .35f, .3f, 1f);
            AddTextEffects(cross, 1.2f);
            SetRect(cross.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(46f, 46f), new Vector2(0f, -2f));
        }
        Text title = CreateText("Title", c, "HẾT MẠNG!", 52, TextAnchor.MiddleCenter);
        title.fontStyle = FontStyle.Bold;
        title.color = new Color(1f, .42f, .32f, 1f);
        title.horizontalOverflow = HorizontalWrapMode.Overflow;
        SetRect(title.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(560f, 70f), new Vector2(0f, 170f));
        AddTextEffects(title, 3f);
        Text sub = CreateText("Subtitle", c,
            $"Đừng bỏ cuộc, hải tặc <color=#5FE3FF>{MathRunnerPlayerProfile.CurrentPlayerName}</color>! Kho báu vẫn đang chờ bạn.",
            19, TextAnchor.MiddleCenter);
        sub.supportRichText = true;
        sub.fontStyle = FontStyle.Bold;
        sub.color = cream;
        sub.horizontalOverflow = HorizontalWrapMode.Overflow;
        SetRect(sub.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(760f, 28f), new Vector2(0f, 118f));
        GameObject divider = CreatePanel("Divider", c, new Color(.72f, .49f, .19f, .8f));
        SetRect(divider.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(620f, 2f), new Vector2(0f, 96f));

        GameManager gm = GameManager.Instance;
        int wrong = gm?.WrongAnswers ?? 0, timeouts = gm?.TimeoutAnswers ?? 0;
        VictoryStatPanel(c, "AttemptStats", "LƯỢT CHƠI VỪA RỒI", new Vector2(0f, 34f),
            new[] { "Coin", "Star", "Clock", "Book" },
            new[] { coins.ToString(), score.ToString(), FormatTime(seconds),
                    $"<color={(wrong == 0 ? "#7DE08A" : "#FF8A7A")}>{wrong}</color> • <color={(timeouts == 0 ? "#7DE08A" : "#FF8A7A")}>{timeouts}</color>" },
            new[] { "XU ĐÃ NHẶT", "ĐIỂM LƯỢT THỬ", "THỜI GIAN", "SAI • HẾT GIỜ" }, 720f);

        // What happens now: reset notice (left) and a helpful tip (right).
        GameObject reset = CreatePanel("ResetNote", c, new Color(.20f, .07f, .06f, 1f));
        SetRect(reset.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(354f, 70f), new Vector2(-183f, -64f));
        VictoryArt("Icon", reset.transform, "RewardGoldV45", new Vector2(40f, 40f), new Vector2(-148f, 0f));
        Text resetText = CreateText("Text", reset.transform,
            "<color=#FFB25A>BẮT ĐẦU LẠI TỪ MAP 1</color>\nVàng và đồ trở về đầu map, nhận lại " + GameManager.StartingLives + " mạng.",
            14, TextAnchor.MiddleLeft);
        resetText.supportRichText = true;
        resetText.color = cream;
        SetRect(resetText.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(286f, 62f), new Vector2(22f, 0f));

        string[] tips = {
            "Nhấn SHIFT để lướt gió khi có Giày Gió.",
            "Khiên tự đỡ 3 đòn từ quái hoặc bẫy.",
            "Nhấn R để uống bình máu khi sắp hết tim.",
            "Chém quái từ xa bằng phím Q, đừng để chúng chạm vào.",
            "Đọc kỹ đề toán: sai hoặc hết giờ đều mất tim."
        };
        GameObject tip = CreatePanel("TipNote", c, new Color(.05f, .16f, .22f, 1f));
        SetRect(tip.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(354f, 70f), new Vector2(183f, -64f));
        VictoryArt("Icon", tip.transform, "Star", new Vector2(36f, 36f), new Vector2(-148f, 0f));
        Text tipText = CreateText("Text", tip.transform,
            "<color=#5FE3FF>MẸO HẢI TẶC</color>\n" + tips[UnityEngine.Random.Range(0, tips.Length)], 14, TextAnchor.MiddleLeft);
        tipText.supportRichText = true;
        tipText.color = cream;
        SetRect(tipText.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(286f, 62f), new Vector2(22f, 0f));

        Button retry = CreateButton("Retry", c, "CHƠI LẠI MAP 1  [ENTER]", 21, () => GameManager.Instance?.RestartJourney());
        SetRect(retry.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(330f, 64f), new Vector2(-180f, -158f));
        Button menu = CreateButton("MainMenu", c, "VỀ MENU  [ESC]", 21, () => GameManager.Instance?.ReturnToMainMenu());
        SetRect(menu.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(330f, 64f), new Vector2(180f, -158f));

        // Auto-return countdown bar.
        GameObject barBack = CreatePanel("CountdownBack", c, new Color(.02f, .06f, .09f, 1f));
        SetRect(barBack.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(560f, 10f), new Vector2(0f, -226f));
        RoundedCorners.ApplyPill(barBack.GetComponent<Image>());
        GameObject barFill = CreatePanel("Fill", barBack.transform, new Color(1f, .62f, .25f, 1f));
        RectTransform fillRect = barFill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero; fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = fillRect.offsetMax = Vector2.zero;
        Text countdown = CreateText("Countdown", c, "", 15, TextAnchor.MiddleCenter);
        countdown.color = new Color(.8f, .86f, .85f, 1f);
        countdown.horizontalOverflow = HorizontalWrapMode.Overflow;
        SetRect(countdown.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(560f, 22f), new Vector2(0f, -246f));

        resultPanel.transform.SetAsLastSibling();
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        StartCoroutine(AnimateGameOver(card.GetComponent<RectTransform>(), title, halo, hearts, fillRect, countdown));
    }

    private IEnumerator AnimateGameOver(RectTransform card, Text title, Image halo, Image[] hearts, RectTransform fill, Text countdown)
    {
        float total = GameManager.GameOverAutoReturnSeconds;
        for (float t = 0f; card != null; t += Time.unscaledDeltaTime)
        {
            // Card drops in with a small bounce, then the title throbs gently.
            float k = Mathf.Clamp01(t / .35f);
            float bounce = k < 1f ? 1f - Mathf.Pow(1f - k, 3f) * Mathf.Cos(k * 9f) * .25f : 1f;
            card.localScale = Vector3.one * Mathf.Lerp(.85f, 1f, bounce);
            if (title != null) title.transform.localScale = Vector3.one * (1f + .035f * Mathf.Sin(t * 3.2f));
            if (halo != null) halo.color = new Color(1f, .25f, .2f, .24f + .1f * Mathf.Sin(t * 2.4f));
            // Hearts break one after another (shake + fade to grey).
            for (int i = 0; i < hearts.Length; i++)
            {
                if (hearts[i] == null) continue;
                float hk = Mathf.Clamp01((t - .15f - i * .18f) / .3f);
                float shake = hk > 0f && hk < 1f ? Mathf.Sin(t * 60f) * 4f * (1f - hk) : 0f;
                hearts[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, shake * 2f);
                hearts[i].color = Color.Lerp(new Color(1f, .3f, .3f, 1f), new Color(.32f, .30f, .34f, .95f), hk);
                hearts[i].transform.GetChild(0).gameObject.SetActive(hk >= 1f);
            }
            float left = Mathf.Max(0f, total - t);
            if (fill != null) fill.anchorMax = new Vector2(left / total, 1f);
            if (countdown != null) countdown.text = "Tự quay về MAP 1 sau " + Mathf.CeilToInt(left) + " giây...";
            yield return null;
        }
    }

    public void ShowTransitionFailure(string message)
    {
        resultPanel.SetActive(true);
        Transform clear = resultPanel.transform.Find(MapClearName);
        if (clear != null) Destroy(clear.gameObject);
        resultPanel.transform.Find("ResultFrame")?.gameObject.SetActive(true);
        Text next = resultPanel.transform.Find("ResultFrame/Card/Next")?.GetComponent<Text>();
        if (next != null) next.text = message;
        Transform card = resultPanel.transform.Find("ResultFrame/Card");
        Button menu = CreateButton("RecoverToMenu", card, "VỀ MENU CHÍNH", 22, () => GameManager.Instance?.ReturnToMainMenu());
        SetRect(menu.GetComponent<RectTransform>(), new Vector2(.5f,.13f), new Vector2(.5f,.13f), new Vector2(320f,55f), Vector2.zero);
        if (next != null) next.gameObject.SetActive(false);
        ShowToast(message, 8f);
    }

    private void ConfirmAbandon(bool restart)
    {
        if (abandonPanel != null) Destroy(abandonPanel);
        abandonPanel = CreatePanel("AbandonConfirmation", canvas.transform, new Color(0f,.02f,.04f,.96f));
        StretchFull(abandonPanel.GetComponent<RectTransform>());
        GameObject card = DecoratedCard("ConfirmCard", abandonPanel.transform, new Vector2(780f,370f), gold);
        Text message = CreateText("Message", card.transform,
            restart ? "CHƠI LẠI MAP?\nVàng và đồ mua trong lượt này sẽ trở về đầu map." :
            "VỀ MENU CHÍNH?\nLượt đang chơi sẽ không được lưu.\nVàng và đồ của các map đã hoàn thành vẫn giữ.", 25, TextAnchor.MiddleCenter);
        SetRect(message.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(710f,170f), new Vector2(0f,50f));
        Button yes = CreateButton("Confirm", card.transform, "ĐỒNG Ý", 22, () =>
        {
            if (restart) GameManager.Instance?.RestartLevel(); else GameManager.Instance?.ReturnToMainMenu();
        });
        SetRect(yes.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(280f,60f), new Vector2(-160f,-100f));
        Button no = CreateButton("Cancel", card.transform, "QUAY LẠI", 22, () => abandonPanel.SetActive(false));
        SetRect(no.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(280f,60f), new Vector2(160f,-100f));
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }

    private readonly Color navy = new Color(0.025f, 0.07f, 0.12f, 0.97f);
    private readonly Color navy2 = new Color(0.055f, 0.15f, 0.22f, 1f);
    private readonly Color gold = new Color(0.96f, 0.66f, 0.15f, 1f);
    private readonly Color cream = new Color(0.96f, 0.93f, 0.80f, 1f);
    private readonly Color answerNormal = new Color(0.08f, 0.28f, 0.43f, 1f);
    private readonly Color answerCorrect = new Color(0.12f, 0.64f, 0.29f, 1f);
    private readonly Color answerWrong = new Color(0.83f, 0.16f, 0.17f, 1f);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        EnsureEventSystem();
        BuildCanvas();
    }

    private void Start()
    {
        // After losing a life the map reloads straight into play: no start
        // screen or intro dialogs again, just a short reminder of lives left.
        if (GameManager.Instance != null && GameManager.Instance.IsRetryAfterLifeLoss)
        {
            startPanel.SetActive(false);
            GameManager.Instance.StartAttempt();
            ShowToast("Chơi lại map này • Còn " + GameManager.Instance.LivesRemaining + " mạng", 2.5f);
            if (quickGuideBar != null) quickGuideBar.SetActive(false);
            return;
        }
        startPanel.SetActive(true);
        GameManager.Instance?.SetGameplayPaused(true);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (quizFillSprite != null) Destroy(quizFillSprite);
    }

    private static readonly Key[] DigitKeys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6 };
    private static readonly Key[] NumpadKeys = { Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4, Key.Numpad5, Key.Numpad6 };

    // index 0 = key "1" (top row or numpad).
    private static bool DigitPressed(Keyboard keyboard, int index) =>
        keyboard[DigitKeys[index]].wasPressedThisFrame || keyboard[NumpadKeys[index]].wasPressedThisFrame;

    // First of the keys "1".."count" pressed this frame, or -1.
    private static int PressedDigit(Keyboard keyboard, int count)
    {
        for (int i = 0; i < count; i++)
            if (DigitPressed(keyboard, i)) return i;
        return -1;
    }

    private static bool EnterPressed(Keyboard keyboard) =>
        keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame;

    private int shownTimerSeconds = -1;

    private void UpdateTimer()
    {
        if (timerText == null || GameManager.Instance == null || GameManager.Instance.LevelCompleted) return;
        // Rebuild the text only when the shown second changes (no string garbage every frame).
        int seconds = Mathf.Max(0, Mathf.FloorToInt(GameManager.Instance.ElapsedTime));
        if (seconds == shownTimerSeconds) return;
        shownTimerSeconds = seconds;
        timerText.text = FormatTime(seconds);
    }

    private void Update()
    {
        UpdateTimer();
        TickWindBadge();

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;
        if (gameOverOpen)
        {
            if (EnterPressed(keyboard))
                GameManager.Instance?.RestartJourney();
            else if (keyboard.escapeKey.wasPressedThisFrame) GameManager.Instance?.ReturnToMainMenu();
            return;
        }
        if (abandonPanel != null && abandonPanel.activeSelf)
        {
            if (keyboard.escapeKey.wasPressedThisFrame) abandonPanel.SetActive(false);
            return;
        }

        if (shopPanel != null && shopPanel.activeSelf)
        {
            if (keyboard.escapeKey.wasPressedThisFrame || keyboard.bKey.wasPressedThisFrame)
            {
                CloseShop();
                return;
            }
            // V43: 1-6 / arrows / WASD choose, TAB switches category, ENTER buys.
            if (Time.frameCount > shopOpenedFrame)
            {
                int item = PressedDigit(keyboard, 6);
                if (item >= 0) SelectShopItem(item, true);
                else if (keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame) MoveShopSelection(1);
                else if (keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame) MoveShopSelection(-1);
                else if (keyboard.downArrowKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame) MoveShopSelection(3);
                else if (keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame) MoveShopSelection(-3);
                else if (keyboard.tabKey.wasPressedThisFrame)
                    SetShopTab(shopTab + (keyboard.shiftKey.isPressed ? -1 : 1));
                else if (EnterPressed(keyboard))
                    BuyShopItem(shopSelected);
            }
            return;
        }

        if (startPanel != null && startPanel.activeSelf &&
            (EnterPressed(keyboard) || keyboard.spaceKey.wasPressedThisFrame))
        {
            StartGame();
            return;
        }

        if (npcDialogPanel != null && npcDialogPanel.activeSelf && Time.frameCount > npcOpenedFrame &&
            (EnterPressed(keyboard) || keyboard.eKey.wasPressedThisFrame))
        {
            ConfirmNpcDialog();
            return;
        }

        if (quizPanel != null && quizPanel.activeSelf)
        {
            // V38: answers use 1-4 (or the mouse) only. A/D are movement keys, so
            // letter shortcuts caused accidental answers while the player was walking.
            int answer = PressedDigit(keyboard, 4);
            if (answer >= 0) answerCallback?.Invoke(answer);
            return;
        }

        // V44: hotbar. R or 3 drinks a potion (V47: Q is now the attack key); other numbers explain the item in that slot.
        if (GameManager.Instance != null && GameManager.Instance.IsPlaying && !HasModalOpen &&
            (npcDialogPanel == null || !npcDialogPanel.activeSelf))
        {
            int slot = keyboard.rKey.wasPressedThisFrame || DigitPressed(keyboard, 2) ? 2
                : DigitPressed(keyboard, 0) ? 0
                : DigitPressed(keyboard, 1) ? 1
                : DigitPressed(keyboard, 3) || keyboard.leftShiftKey.wasPressedThisFrame || keyboard.rightShiftKey.wasPressedThisFrame ? 3
                : DigitPressed(keyboard, 4) ? 4
                : DigitPressed(keyboard, 5) ? 5
                : -1;
            if (slot >= 0) { UseHotbarSlot(slot); return; }
        }

        if (keyboard.bKey.wasPressedThisFrame &&
            startPanel != null && !startPanel.activeSelf &&
            resultPanel != null && !resultPanel.activeSelf &&
            npcDialogPanel != null && !npcDialogPanel.activeSelf)
        {
            OpenShop();
            return;
        }

        if (keyboard.escapeKey.wasPressedThisFrame &&
            startPanel != null && !startPanel.activeSelf &&
            resultPanel != null && !resultPanel.activeSelf &&
            npcDialogPanel != null && !npcDialogPanel.activeSelf)
        {
            TogglePauseMenu();
        }
    }

    public void SetHealth(int current, int max)
    {
        if (healthText != null) healthText.text = $"{current}/{max}";
        RefreshHotbar();
    }

    public void SetCoins(int current, int total)
    {
        if (coinText != null) coinText.text = $"{current}/{total}";
    }

    public void SetMathProgress(int current, int total)
    {
        if (mathProgressText != null) mathProgressText.text = $"{current}/{total}";
    }

    public void SetScore(int score)
    {
        if (scoreText != null) scoreText.text = score.ToString();
    }

    public void ShowQuiz(int stationNumber, string question, string[] answers, Action<int> callback)
    {
        answerCallback = callback;
        shownQuizSeconds = -1;
        quizHeaderText.text = $"TRẠM TOÁN {stationNumber}/3";
        quizQuestionText.text = question;
        quizCountdownMax = QuizManager.AnswerSecondsFor(stationNumber);
        quizFeedbackText.text = "Bấm phím 1–4 hoặc click chuột   Thưởng: " + GameManager.QuizGoldReward(stationNumber) + " vàng";
        quizFeedbackText.color = new Color(0.85f, 0.93f, 1f, 1f);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            Text label = answerButtons[i].GetComponentInChildren<Text>();
            label.text = $"[{i + 1}]    {(i < answers.Length ? answers[i] : "-")}";
            label.color = Color.white;
            answerButtons[i].interactable = true;
            Image image = answerButtons[i].GetComponent<Image>();
            if (image != null) image.color = answerNormal;
            if (answerFrames[i] != null) answerFrames[i].color = gold;
        }

        quizPanel.SetActive(true);
        quizPanel.transform.SetAsLastSibling();
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }

    // V46 demo mode: the correct answer is lit green and labelled.
    public void MarkDemoAnswer(int index)
    {
        if (index < 0 || index >= answerButtons.Length) return;
        if (answerFrames[index] != null) answerFrames[index].color = new Color(.35f, 1f, .45f, 1f);
        Text label = answerButtons[index].GetComponentInChildren<Text>();
        if (label != null) { label.text += "   ✓"; label.color = new Color(.7f, 1f, .75f, 1f); }
        if (quizFeedbackText != null)
        {
            quizFeedbackText.text = $"DEMO: đáp án đúng được tô xanh  •  bấm [{index + 1}] hoặc F10 để giải nhanh";
            quizFeedbackText.color = new Color(.55f, 1f, .62f, 1f);
        }
    }

    private int shownQuizSeconds = -1;

    public void SetQuizCountdown(float seconds)
    {
        if (quizCountdownText == null) return;
        // Called every frame while a quiz is open: rebuild the label only when the whole second changes.
        int whole = Mathf.CeilToInt(Mathf.Max(0f, seconds));
        if (whole != shownQuizSeconds)
        {
            shownQuizSeconds = whole;
            quizCountdownText.text = "CÒN " + whole + "s";
            quizCountdownText.color = seconds <= 3f ? new Color(1f,.35f,.25f) : gold;
        }
        if (quizTimeFill != null)
        {
            quizTimeFill.fillAmount = Mathf.Clamp01(seconds/Mathf.Max(1f, quizCountdownMax));
            quizTimeFill.color = seconds <= 3f ? new Color(1f,.34f,.24f) : new Color(.2f,.86f,.75f);
        }
    }

    public void ShowAnswerResult(int selectedIndex, bool correct)
    {
        foreach (Button button in answerButtons) button.interactable = false;
        if (selectedIndex < 0 || selectedIndex >= answerButtons.Length) return;
        Color color = correct ? answerCorrect : answerWrong;
        Image selected = answerButtons[selectedIndex].GetComponent<Image>();
        if (selected != null) selected.color = color;
        if (answerFrames[selectedIndex] != null) answerFrames[selectedIndex].color = color;

        if (correct)
        {
            for (int i = 0; i < answerButtons.Length; i++) answerButtons[i].interactable = false;
        }
    }

    public void ResetAnswerVisual(int selectedIndex)
    {
        if (selectedIndex < 0 || selectedIndex >= answerButtons.Length) return;
        Image selected = answerButtons[selectedIndex].GetComponent<Image>();
        if (selected != null) selected.color = answerNormal;
        if (answerFrames[selectedIndex] != null) answerFrames[selectedIndex].color = gold;
        answerButtons[selectedIndex].interactable = true;
    }

    public void SetQuizFeedback(string message, bool correct)
    {
        if (quizFeedbackText == null) return;
        quizFeedbackText.text = message;
        quizFeedbackText.color = correct
            ? new Color(0.45f, 1f, 0.58f, 1f)
            : new Color(1f, 0.43f, 0.43f, 1f);
    }

    public void HideQuizImmediate()
    {
        if (quizPanel != null && quizPanel.activeSelf) LastPanelClosedFrame = Time.frameCount;
        if (quizPanel != null) quizPanel.SetActive(false);
        if (quizFeedbackText != null) quizFeedbackText.text = string.Empty;
    }

    public void ShowNpcDialog(string speaker, string message, Action onOk)
    {
        npcDialogCallback = onOk;
        npcSpeakerText.text = speaker;
        npcMessageText.text = message;
        npcOpenedFrame = Time.frameCount;
        npcDialogPanel.SetActive(true);
        npcDialogPanel.transform.SetAsLastSibling();
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }

    public void ShowResult(int coins, int totalCoins, int score, float elapsed)
    {
        ShowMapClear(1, "KHO BÁU ĐÃ MỞ!", "ĐẢO HẢI TẶC", "ĐANG CHUYỂN SANG MAP 2", coins, totalCoins, score, elapsed);
    }

    // Map 2 now advances to Map 3 instead of ending the whole game.
    public void ShowMap2Transition(int coins, int totalCoins, int score, float elapsed)
    {
        ShowMapClear(2, "HANG ĐỘNG ĐÃ CHINH PHỤC!", "HANG ĐỘNG", "ĐANG LÊN TÀU MA HẢI TẶC", coins, totalCoins, score, elapsed);
    }

    // V46: Map 1/2 clear card, same look as the Map 3 victory screen: framed
    // stat panels with pictures plus a 3-map journey track.
    private const string MapClearName = "MapClearOverlayV46";
    private void ShowMapClear(int map, string heading, string mapName, string nextText,
        int coins, int totalCoins, int score, float elapsed)
    {
        if (resultPanel == null) return;
        HideToastNow();   // a stale "chest locked" toast must not sit on top of the result
        resultPanel.SetActive(true);
        Transform frame = resultPanel.transform.Find("ResultFrame");
        if (frame != null) frame.gameObject.SetActive(false);
        Transform existing = resultPanel.transform.Find(MapClearName);
        if (existing != null) Destroy(existing.gameObject);

        GameObject overlay = new GameObject(MapClearName, typeof(RectTransform));
        overlay.transform.SetParent(resultPanel.transform, false);
        StretchFull(overlay.GetComponent<RectTransform>());

        GameObject card = CreatePanel("ClearCard", overlay.transform, Color.white);
        Image cardImage = card.GetComponent<Image>();
        cardImage.sprite = Resources.Load<Sprite>("MathRunnerMenu/MenuPanel");
        cardImage.type = Image.Type.Sliced;
        if (cardImage.sprite == null) cardImage.color = new Color(.033f, .084f, .14f, 1f);
        SetRect(card.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(900f, 580f), Vector2.zero);
        Transform c = card.transform;

        // Title with a warm halo and treasure on both sides.
        Image halo = VictoryArt("TitleHalo", c, "RewardGlowV45", new Vector2(640f, 130f), new Vector2(0f, 212f));
        halo.color = new Color(1f, .75f, .3f, .3f);
        VictoryArt("TitleGold", c, "RewardGoldV45", new Vector2(86f, 86f), new Vector2(-340f, 214f));
        VictoryArt("TitleGem", c, map == 1 ? "RewardGemV45" : "RewardCrownV45", new Vector2(78f, 78f), new Vector2(340f, 214f));
        Text title = CreateText("Title", c, heading, 44, TextAnchor.MiddleCenter);
        title.fontStyle = FontStyle.Bold;
        title.color = gold;
        title.horizontalOverflow = HorizontalWrapMode.Overflow;
        SetRect(title.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(560f, 64f), new Vector2(0f, 214f));
        AddTextEffects(title, 2.5f);

        GameManager gm = GameManager.Instance;
        int wrong = gm?.WrongAnswers ?? 0, timeouts = gm?.TimeoutAnswers ?? 0, deaths = gm?.Deaths ?? 0;
        bool perfect = wrong + timeouts + deaths == 0;
        Text sub = CreateText("Subtitle", c,
            $"MAP {map}  •  {mapName} HOÀN THÀNH     HẢI TẶC <color=#5FE3FF>{MathRunnerPlayerProfile.CurrentPlayerName}</color>",
            18, TextAnchor.MiddleCenter);
        sub.supportRichText = true;
        sub.fontStyle = FontStyle.Bold;
        sub.color = cream;
        sub.horizontalOverflow = HorizontalWrapMode.Overflow;
        SetRect(sub.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(760f, 28f), new Vector2(perfect ? -58f : 0f, 160f));
        if (perfect)
        {
            GameObject tag = CreatePanel("PerfectTag", c, new Color(.13f, .40f, .20f, 1f));
            float subWidth = sub.preferredWidth;
            SetRect(tag.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(104f, 26f),
                new Vector2(-58f + subWidth / 2f + 66f, 160f));
            Text tagText = CreateText("Label", tag.transform, "HOÀN HẢO", 14, TextAnchor.MiddleCenter);
            tagText.fontStyle = FontStyle.Bold;
            tagText.color = new Color(.49f, .88f, .54f, 1f);
            SetRect(tagText.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(104f, 26f), Vector2.zero);
        }

        int solved = gm != null ? gm.SolvedMathChallenges : 0;
        VictoryStatPanel(c, "MapStats", "KẾT QUẢ MAP " + map, new Vector2(0f, 76f),
            new[] { "Coin", "Book", "Star", "Clock" },
            new[] { coins + "/" + totalCoins, solved + "/" + GameManager.RequiredMathChallenges, score.ToString(), FormatTime(elapsed) },
            new[] { "XU THU THẬP", "THỬ THÁCH TOÁN", "ĐIỂM", "THỜI GIAN" }, 720f);
        VictoryStatPanel(c, "BagStats", "TÚI ĐỒ  •  SAI SÓT", new Vector2(0f, -32f),
            new[] { "RewardGoldV45", "#sword", "Book", "Heart" },
            new[] { MathRunnerPlayerProfile.Gold.ToString(), MathRunnerPlayerProfile.Damage.ToString(),
                    $"<color={(wrong == 0 ? "#7DE08A" : "#FF8A7A")}>{wrong}</color> • <color={(timeouts == 0 ? "#7DE08A" : "#FF8A7A")}>{timeouts}</color>",
                    $"<color={(deaths == 0 ? "#7DE08A" : "#FF8A7A")}>{deaths}</color>" },
            new[] { "VÀNG", "SÁT THƯƠNG", "SAI • HẾT GIỜ", "MẤT MẠNG" }, 720f);

        // Journey track: Map 1 → Map 2 → Map 3, finished maps lit.
        string[] mapNames = { "ĐẢO HẢI TẶC", "HANG ĐỘNG", "TÀU MA" };
        for (int i = 0; i < 3; i++)
        {
            bool done = i < map, nextMap = i == map;
            float x = -230f + i * 230f;
            GameObject badge = CreatePanel("Journey" + (i + 1), c,
                done ? new Color(.30f, .21f, .07f, 1f) : nextMap ? new Color(.06f, .20f, .27f, 1f) : new Color(.03f, .08f, .12f, 1f));
            SetRect(badge.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(180f, 54f), new Vector2(x, -132f));
            Image crown = VictoryArt("Crown", badge.transform, "RewardCrownV45", new Vector2(40f, 40f), new Vector2(-62f, 0f));
            crown.color = done ? Color.white : new Color(1f, 1f, 1f, nextMap ? .45f : .18f);
            Text label = CreateText("Label", badge.transform, $"MAP {i + 1}\n<size=11>{mapNames[i]}</size>", 16, TextAnchor.MiddleLeft);
            label.supportRichText = true;
            label.fontStyle = FontStyle.Bold;
            label.color = done ? gold : nextMap ? new Color(.37f, .89f, 1f, 1f) : new Color(.55f, .6f, .62f, 1f);
            SetRect(label.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(110f, 48f), new Vector2(22f, 0f));
            if (i < 2)
            {
                Text arrow = CreateText("Arrow" + i, c, "→", 24, TextAnchor.MiddleCenter);
                arrow.color = i < map - 1 ? gold : i == map - 1 ? new Color(.37f, .89f, 1f, 1f) : new Color(.4f, .45f, .48f, 1f);
                SetRect(arrow.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(40f, 30f), new Vector2(x + 115f, -132f));
            }
        }

        GameObject footer = CreatePanel("NextBar", c, new Color(.04f, .11f, .16f, 1f));
        SetRect(footer.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(560f, 50f), new Vector2(0f, -212f));
        Text next = CreateText("Next", footer.transform, nextText + "...", 22, TextAnchor.MiddleCenter);
        next.fontStyle = FontStyle.Bold;
        next.color = gold;
        SetRect(next.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(540f, 44f), Vector2.zero);
        AddTextEffects(next, 1f);
        StartCoroutine(AnimateNextDots(next, nextText));
        overlay.transform.SetAsLastSibling();
    }

    private IEnumerator AnimateNextDots(Text label, string baseText)
    {
        int dots = 0;
        while (label != null && label.gameObject.activeInHierarchy)
        {
            label.text = baseText + new string('.', dots + 1);
            dots = (dots + 1) % 3;
            yield return new WaitForSecondsRealtime(.4f);
        }
    }

    private void HideToastNow()
    {
        if (toastRoutine != null) StopCoroutine(toastRoutine);
        toastRoutine = null;
        if (toastPanel != null) toastPanel.SetActive(false);
    }

    public void ShowMap3FinalVictory(int coins, int totalCoins, int score, float elapsed)
    {
        if (resultPanel == null) return;
        resultPanel.SetActive(true);
        Transform existing = resultPanel.transform.Find("FinalVictoryOverlay");
        if (existing != null) Destroy(existing.gameObject);
        GameObject overlay = CreatePanel("FinalVictoryOverlay", resultPanel.transform,
            new Color(.012f, .027f, .066f, .995f));
        StretchFull(overlay.GetComponent<RectTransform>());
        Image overlayImage = overlay.GetComponent<Image>();
        Sprite night = Resources.Load<Sprite>("MathRunnerMap3/GhostShip_NightBackground");
        if (night != null) { overlayImage.sprite = night; overlayImage.color = new Color(.32f, .38f, .5f, 1f); }

        // V45: framed card like the main-menu dialogs.
        GameObject card = CreatePanel("VictoryCard", overlay.transform, Color.white);
        Image cardImage = card.GetComponent<Image>();
        cardImage.sprite = Resources.Load<Sprite>("MathRunnerMenu/MenuPanel");
        cardImage.type = Image.Type.Sliced;
        if (cardImage.sprite == null) cardImage.color = new Color(.033f, .084f, .14f, 1f);
        SetRect(card.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f),
            new Vector2(1150f, 690f), Vector2.zero);

        Image halo = VictoryArt("TitleHalo", card.transform, "RewardGlowV45", new Vector2(760f, 150f), new Vector2(0f, 270f));
        halo.color = new Color(1f, .75f, .3f, .28f);
        Text heading = CreateText("FinalTitle", card.transform, "HẢI TẶC HUYỀN THOẠI!", 52,
            TextAnchor.MiddleCenter);
        SetRect(heading.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f),
            new Vector2(1060f, 70f), new Vector2(0f, 276f));
        heading.fontStyle = FontStyle.Bold;
        heading.color = new Color(1f, .78f, .25f, 1f);
        AddTextEffects(heading, 3f);
        VictoryArt("TitleCrownLeft", card.transform, "RewardCrownV45", new Vector2(70f, 70f), new Vector2(-385f, 280f));
        VictoryArt("TitleCrownRight", card.transform, "RewardCrownV45", new Vector2(70f, 70f), new Vector2(385f, 280f));
        Text message = CreateText("FinalStory", card.transform,
            "Bạn đã tìm thấy Ngọc Tri Thức và chinh phục hành trình MathRunner!", 22,
            TextAnchor.MiddleCenter);
        SetRect(message.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f),
            new Vector2(1000f, 40f), new Vector2(0f, 230f));
        message.color = cream;
        AddTextEffects(message, 1f);

        string[] artNames = {"RewardGoldV45", "RewardGemV45", "RewardCrownV45", "RewardOrbV45"};
        string[] labels = {"VÀNG", "ĐÁ QUÝ", "VƯƠNG MIỆN", "NGỌC TRI THỨC"};
        Color[] tints = { new Color(1f, .78f, .3f), new Color(1f, .35f, .45f), new Color(1f, .86f, .45f), new Color(.4f, .9f, 1f) };
        for (int i = 0; i < artNames.Length; i++)
        {
            float x = -390f + i * 260f;
            GameObject frame = CreatePanel("Reward" + i, card.transform, new Color(.86f, .62f, .2f, 1f));
            SetRect(frame.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f),
                new Vector2(236f, 206f), new Vector2(x, 84f));
            GameObject inner = CreatePanel("Inner", frame.transform, new Color(.03f, .07f, .13f, 1f));
            SetRect(inner.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f),
                new Vector2(228f, 198f), Vector2.zero);
            inner.AddComponent<RectMask2D>();
            Image glowTop = CreatePanel("TopLight", inner.transform, new Color(tints[i].r, tints[i].g, tints[i].b, .10f)).GetComponent<Image>();
            SetRect(glowTop.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(228f, 99f), new Vector2(0f, 50f));
            Image rays = VictoryArt("Rays", inner.transform, "RewardRaysV45", new Vector2(260f, 260f), new Vector2(0f, 20f));
            rays.color = new Color(tints[i].r, tints[i].g, tints[i].b, .30f);
            Image glow = VictoryArt("Glow", inner.transform, "RewardGlowV45", new Vector2(190f, 170f), new Vector2(0f, 20f));
            glow.color = new Color(tints[i].r, tints[i].g, tints[i].b, .55f);
            Image icon = VictoryArt("Treasure", inner.transform, artNames[i], new Vector2(140f, 140f), new Vector2(0f, 22f));
            if (icon.sprite == null) icon.sprite = Resources.Load<Sprite>("MathRunnerMap3/" +
                new[] {"GhostGoldPile", "GhostGem", "GhostPirateCrown", "GhostKnowledgeOrb"}[i]);
            GameObject ribbon = CreatePanel("Ribbon", inner.transform, new Color(.36f, .2f, .05f, .95f));
            SetRect(ribbon.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f),
                new Vector2(228f, 40f), new Vector2(0f, -79f));
            GameObject ribbonLine = CreatePanel("RibbonEdge", ribbon.transform, new Color(.95f, .72f, .28f, 1f));
            SetRect(ribbonLine.GetComponent<RectTransform>(), new Vector2(.5f,1f), new Vector2(.5f,1f),
                new Vector2(228f, 3f), new Vector2(0f, -1.5f));
            Text label = CreateText("Name", ribbon.transform, labels[i], 19, TextAnchor.MiddleCenter);
            StretchFull(label.rectTransform);
            label.fontStyle = FontStyle.Bold;
            label.color = new Color(1f, .86f, .45f, 1f);
            AddTextEffects(label, 1f);
            VictoryRewardFx fx = frame.AddComponent<VictoryRewardFx>();
            fx.rays = rays.rectTransform; fx.glow = glow; fx.item = icon.rectTransform; fx.delay = .15f + i * .18f;
        }

        int chestGold = GameManager.Instance?.FinalChestGoldAwarded ?? 0;
        Text player = CreateText("FinalPlayer", card.transform,
            $"THUYỀN TRƯỞNG <color=#5FE3FF>{MathRunnerPlayerProfile.CurrentPlayerName}</color>     " +
            (chestGold > 0 ? $"<color=#FFC65A>RƯƠNG BÁU +{chestGold} VÀNG</color>"
                           : "<color=#B9C4C6>Vàng rương chỉ nhận ở lần thắng đầu</color>"), 20, TextAnchor.MiddleCenter);
        player.supportRichText = true;
        player.fontStyle = FontStyle.Bold;
        player.color = cream;
        SetRect(player.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(1040f, 32f), new Vector2(0f, -40f));

        int solved = GameManager.Instance?.SolvedMathChallenges ?? 0;
        VictoryStatPanel(card.transform, "MapStats", "MAP 3  •  " + FormatTime(elapsed), new Vector2(-268f, -110f),
            new[] { "Coin", "Book", "Star", "Clock" },
            new[] { coins + "/" + totalCoins, solved + "/3", score.ToString(), FormatTime(elapsed) },
            new[] { "XU", "TRẠM TOÁN", "ĐIỂM", "THỜI GIAN" });
        VictoryStatPanel(card.transform, "JourneyStats", "HÀNH TRÌNH  •  " + FormatTime(MathRunnerJourneyStats.TotalTime), new Vector2(268f, -110f),
            new[] { "RewardCrownV45", "Coin", "Book", "Star" },
            new[] { MathRunnerJourneyStats.CompletedMaps + "/3", MathRunnerJourneyStats.TotalCoins.ToString(),
                    MathRunnerJourneyStats.TotalMath.ToString(), MathRunnerJourneyStats.TotalScore.ToString() },
            new[] { "MAP", "XU", "CÂU TOÁN", "ĐIỂM" });

        Text extra = CreateText("FinalStatistics", card.transform,
            $"VÀNG <color=#FFC65A>{MathRunnerPlayerProfile.Gold}</color>   •   SÁT THƯƠNG <color=#FFC65A>{MathRunnerPlayerProfile.Damage}</color>" +
            $"   •   QUÁI HẠ <color=#FFC65A>{MathRunnerPlayerProfile.MapKills}</color>" +
            $"   •   SAI <color=#FF8A7A>{GameManager.Instance?.WrongAnswers ?? 0}</color>" +
            $"   •   HẾT GIỜ <color=#FF8A7A>{GameManager.Instance?.TimeoutAnswers ?? 0}</color>" +
            $"   •   MẤT MẠNG <color=#FF8A7A>{GameManager.Instance?.Deaths ?? 0}</color>", 17, TextAnchor.MiddleCenter);
        extra.supportRichText = true;
        extra.fontStyle = FontStyle.Bold;
        extra.color = new Color(.86f, .9f, .88f, 1f);
        SetRect(extra.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(1040f, 28f), new Vector2(0f, -182f));

        Button replay = CreateButton("ReplayMap3", card.transform, "CHƠI LẠI MAP 3", 22,
            () => GameManager.Instance?.RestartLevel());
        SetRect(replay.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f),
            new Vector2(300f, 62f), new Vector2(-180f, -248f));
        StyleVictoryButton(replay);
        Button menu = CreateButton("MenuExit", card.transform, "MENU / THOÁT", 22,
            () => ShowMap3EndMenu(overlay.transform));
        SetRect(menu.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f),
            new Vector2(300f, 62f), new Vector2(180f, -248f));
        StyleVictoryButton(menu);
        overlay.transform.SetAsLastSibling();
    }

    // "RewardXxx" art lives in MathRunnerUI as do the small Coin/Book/Star/Clock icons.
    private Image VictoryArt(string name, Transform parent, string resource, Vector2 size, Vector2 position)
    {
        GameObject go = CreatePanel(name, parent, Color.white);
        Image image = go.GetComponent<Image>();
        image.sprite = Resources.Load<Sprite>("MathRunnerUI/" + resource);
        image.preserveAspect = true;
        image.raycastTarget = false;
        image.enabled = image.sprite != null;
        SetRect(image.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), size, position);
        return image;
    }

    private void VictoryStatPanel(Transform parent, string name, string title, Vector2 position,
        string[] icons, string[] values, string[] captions, float width = 520f)
    {
        GameObject edge = CreatePanel(name, parent, new Color(.55f, .40f, .16f, 1f));
        SetRect(edge.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f),
            new Vector2(width, 96f), position);
        GameObject panel = CreatePanel("Inner", edge.transform, new Color(.03f, .08f, .13f, 1f));
        SetRect(panel.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f),
            new Vector2(width - 4f, 92f), Vector2.zero);
        Text head = CreateText("Title", panel.transform, title, 14, TextAnchor.MiddleCenter);
        head.fontStyle = FontStyle.Bold;
        head.color = new Color(1f, .78f, .3f, 1f);
        SetRect(head.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(width - 20f, 20f), new Vector2(0f, 33f));
        float spacing = (width - 8f) / values.Length;
        float chipWidth = spacing - 8f;
        for (int i = 0; i < values.Length; i++)
        {
            float x = (i - (values.Length - 1) * .5f) * spacing;
            GameObject chip = CreatePanel("Chip" + i, panel.transform, new Color(.06f, .15f, .21f, 1f));
            SetRect(chip.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f),
                new Vector2(chipWidth, 58f), new Vector2(x, -9f));
            if (icons[i] == "#sword") ShopItemArt.Add(chip.transform, 0, new Vector2(36f, 36f), new Vector2(-chipWidth / 2f + 22f, 0f));
            else VictoryArt("Icon", chip.transform, icons[i], new Vector2(32f, 32f), new Vector2(-chipWidth / 2f + 22f, 0f));
            Text value = CreateText("Value", chip.transform, values[i], 20, TextAnchor.MiddleLeft);
            value.supportRichText = true;
            value.fontStyle = FontStyle.Bold;
            value.color = new Color(1f, .82f, .35f, 1f);
            value.horizontalOverflow = HorizontalWrapMode.Overflow;
            SetRect(value.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(chipWidth - 46f, 28f), new Vector2(19f, 8f));
            Text caption = CreateText("Caption", chip.transform, captions[i], 11, TextAnchor.MiddleLeft);
            caption.fontStyle = FontStyle.Bold;
            caption.color = new Color(.8f, .86f, .85f, 1f);
            caption.horizontalOverflow = HorizontalWrapMode.Overflow;
            SetRect(caption.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(chipWidth - 46f, 16f), new Vector2(19f, -14f));
        }
    }

    private static void AddTextEffects(Text text, float depth)
    {
        Outline outline = text.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(.04f, .03f, .02f, .95f);
        outline.effectDistance = new Vector2(depth * .7f, -depth * .7f);
        Shadow shadow = text.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, .6f);
        shadow.effectDistance = new Vector2(0f, -depth * 1.4f);
    }

    private void StyleVictoryButton(Button button)
    {
        Image art = button.GetComponent<Image>();
        Sprite wood = Resources.Load<Sprite>("MathRunnerMenu/WoodButton");
        if (wood == null) { RoundedCorners.Apply(art); return; }
        RoundedCorners rounded = button.GetComponent<RoundedCorners>();
        if (rounded != null) Destroy(rounded);
        art.sprite = wood; art.type = Image.Type.Sliced; art.color = Color.white;
        art.pixelsPerUnitMultiplier = 1f;
        if (button.GetComponent<MainMenuButtonFeedback>() == null)
            button.gameObject.AddComponent<MainMenuButtonFeedback>().focusScale = 1.05f;
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(1f, .94f, .73f, 1f);
        colors.selectedColor = new Color(1f, .94f, .73f, 1f);
        colors.pressedColor = new Color(.72f, .75f, .82f, 1f);
        button.colors = colors;
        Text label = button.transform.Find("Label")?.GetComponent<Text>();
        if (label == null) return;
        label.color = new Color(1f, .97f, .83f, 1f);
        if (label.GetComponent<Outline>() == null) AddTextEffects(label, 1.4f);
    }

    // Quiz answers change colour (normal / correct / wrong), so they keep the
    // tintable rounded style instead of the wood artwork.
    private void UseRoundedStyle(Button button)
    {
        Image art = button.GetComponent<Image>();
        art.sprite = null;
        RoundedCorners.Apply(art);
    }

    private void ShowMap3EndMenu(Transform parent)
    {
        if (parent.Find("ExitChoices") != null) return;
        // V46: dimmed backdrop + framed card, matching the main-menu dialogs.
        GameObject shade = CreatePanel("ExitChoices", parent, new Color(.005f, .015f, .035f, .78f));
        StretchFull(shade.GetComponent<RectTransform>());
        GameObject panel = CreatePanel("Card", shade.transform, Color.white);
        Image cardImage = panel.GetComponent<Image>();
        cardImage.sprite = Resources.Load<Sprite>("MathRunnerMenu/MenuPanel");
        cardImage.type = Image.Type.Sliced;
        if (cardImage.sprite == null) cardImage.color = navy;
        SetRect(panel.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f),
            new Vector2(700f, 360f), Vector2.zero);

        Image halo = VictoryArt("Halo", panel.transform, "RewardGlowV45", new Vector2(520f, 110f), new Vector2(0f, 112f));
        halo.color = new Color(1f, .75f, .3f, .22f);
        VictoryArt("CrownLeft", panel.transform, "RewardCrownV45", new Vector2(52f, 52f), new Vector2(-246f, 114f));
        VictoryArt("CrownRight", panel.transform, "RewardCrownV45", new Vector2(52f, 52f), new Vector2(246f, 114f));
        Text title = CreateText("MenuTitle", panel.transform, "KẾT THÚC HÀNH TRÌNH", 34, TextAnchor.MiddleCenter);
        title.fontStyle = FontStyle.Bold;
        title.color = gold;
        SetRect(title.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(420f, 60f), new Vector2(0f, 114f));
        AddTextEffects(title, 2f);
        GameObject divider = CreatePanel("Divider", panel.transform, new Color(.72f, .49f, .19f, .8f));
        SetRect(divider.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(560f, 2f), new Vector2(0f, 72f));
        Text hint = CreateText("Hint", panel.transform, "Thành tích đã được lưu. Bạn muốn làm gì tiếp?", 17, TextAnchor.MiddleCenter);
        hint.color = new Color(.86f, .9f, .88f, 1f);
        SetRect(hint.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(600f, 28f), new Vector2(0f, 46f));

        Button home = CreateButton("ReplayFull", panel.transform, "VỀ MENU CHÍNH", 21, () => GameManager.Instance?.ReturnToMainMenu());
        SetRect(home.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f),
            new Vector2(280f, 62f), new Vector2(-150f, -20f));
        Button quit = CreateButton("QuitGame", panel.transform, "×  THOÁT GAME", 21, () =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });
        SetRect(quit.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f),
            new Vector2(280f, 62f), new Vector2(150f, -20f));
        Button back = CreateButton("Back", panel.transform, "←  QUAY LẠI", 18, () => Destroy(shade));
        SetRect(back.GetComponent<RectTransform>(), new Vector2(.5f,.5f), new Vector2(.5f,.5f),
            new Vector2(220f, 52f), new Vector2(0f, -106f));
    }

    public void ShowToast(string message, float duration)
    {
        if (toastRoutine != null) StopCoroutine(toastRoutine);
        toastRoutine = StartCoroutine(ToastRoutine(message, duration));
    }

    public void SetStationHint(int stationNumber, bool isRetry = false)
    {
        if (stationHint == null || stationHintText == null) return;
        stationHintText.text = isRetry
            ? $"TRẠM TOÁN {stationNumber}    NHẤN E ĐỂ THỬ LẠI"
            : $"TRẠM TOÁN {stationNumber}    NHẤN E ĐỂ BẮT ĐẦU";
        stationHint.SetActive(true);
    }

    public void ClearStationHint()
    {
        if (stationHint != null) stationHint.SetActive(false);
    }

    private IEnumerator ToastRoutine(string message, float duration)
    {
        toastText.text = message;
        if (toastPanel != null) toastPanel.SetActive(true);
        yield return new WaitForSecondsRealtime(duration);
        if (toastPanel != null) toastPanel.SetActive(false);
    }

    private void BuildCanvas()
    {
        GameObject canvasObject = new GameObject("MathRunnerHUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvas.pixelPerfect = true;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        BuildTopHud(canvasObject.transform);
        BuildHotbar(canvasObject.transform);
        BuildInstructions(canvasObject.transform);
        BuildStationHint(canvasObject.transform);
        BuildStartPanel(canvasObject.transform);
        BuildQuizPanel(canvasObject.transform);
        BuildNpcDialogPanel(canvasObject.transform);
        BuildStatusStrip(canvasObject.transform);
        BuildPausePanel(canvasObject.transform);
        BuildResultPanel(canvasObject.transform);
        BuildShopPanel(canvasObject.transform);

        toastPanel = CreatePanel("ToastBg", canvasObject.transform, new Color(0.02f, 0.07f, 0.11f, 0.95f));
        SetRect(toastPanel.GetComponent<RectTransform>(), new Vector2(0.5f, 0.79f), new Vector2(0.5f, 0.79f), new Vector2(720f, 62f), Vector2.zero);
        toastText = CreateText("Toast", toastPanel.transform, string.Empty, 26, TextAnchor.MiddleCenter);
        StretchFull(toastText.rectTransform);
        toastText.fontStyle = FontStyle.Bold;
        toastPanel.SetActive(false);
        RoundedCorners.Apply(toastPanel.GetComponent<Image>(), 16f);
        // V46: every flat button (shop, quiz, pause, hotbar...) gets rounded, bevelled corners.
        RoundedCorners.StyleButtons(canvasObject.transform);
    }

    private void BuildTopHud(Transform parent)
    {
        GameObject panel = CreatePanel("TopHUD", parent, new Color(0.015f, 0.055f, 0.095f, 0.95f));
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(0f, 68f);
        rect.anchoredPosition = Vector2.zero;

        healthText = CreateMetricChip(panel.transform, "HealthChip", "Heart", new Color(.42f, .13f, .19f, 1f), 77f, "3/3", 136f);
        coinText = CreateMetricChip(panel.transform, "CoinChip", "Coin", new Color(.35f, .27f, .10f, 1f), 220f, "0/20", 136f);
        mathProgressText = CreateMetricChip(panel.transform, "MathChip", "Book", new Color(.08f, .31f, .43f, 1f), 363f, "0/3", 136f);
        scoreText = CreateMetricChip(panel.transform, "ScoreChip", "Star", new Color(.28f, .32f, .14f, 1f), 506f, "0", 136f);

        Button shop = CreateButton("ShopTopButton", panel.transform, "CỬA HÀNG [B]", 14, OpenShop);
        SetRect(shop.GetComponent<RectTransform>(), new Vector2(0f, .5f), new Vector2(0f, .5f),
            new Vector2(142f, 46f), new Vector2(653f, 0f));
        ShopItemArt.Add(shop.transform, 5, new Vector2(38f, 38f), new Vector2(-49f, 0f));
        shopIndicatorText = shop.GetComponentInChildren<Text>();
        shopIndicatorText.rectTransform.offsetMin = new Vector2(36f, 0f);
        RefreshShopIndicator();

        Text playerLabel = CreateText("ActivePlayerName", panel.transform,
            "NGƯỜI CHƠI: " + (string.IsNullOrEmpty(MathRunnerPlayerProfile.CurrentPlayerName)
            ? "CHƯA ĐẶT TÊN" : MathRunnerPlayerProfile.CurrentPlayerName), 14, TextAnchor.MiddleCenter);
        SetRect(playerLabel.rectTransform, new Vector2(0f, .5f), new Vector2(0f, .5f),
            new Vector2(182f, 46f), new Vector2(830f, 0f));
        playerLabel.color = cream;

        GameObject timerChip = CreatePanel("TimerChip", panel.transform, new Color(0.06f, 0.14f, 0.20f, 0.96f));
        SetRect(timerChip.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),             new Vector2(144f, 46f), new Vector2(-139f, 0f));
        GameObject timerIcon = CreateIconImage("TimerIcon", timerChip.transform, "Clock");
        SetRect(timerIcon.GetComponent<RectTransform>(), new Vector2(0f, .5f), new Vector2(0f, .5f),
            new Vector2(33f, 33f), new Vector2(24f, 0f));
        timerText = CreateText("Timer", timerChip.transform, "00:00", 20, TextAnchor.MiddleCenter);
        SetRect(timerText.rectTransform, new Vector2(0.62f, 0.5f), new Vector2(0.62f, 0.5f),             new Vector2(92f, 40f), new Vector2(18f, 0f));
        timerText.fontStyle = FontStyle.Bold;

        Button pause = CreateButton("PauseButton", panel.transform, "II", 22, TogglePauseMenu);
        SetRect(pause.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),             new Vector2(48f, 46f), new Vector2(-32f, 0f));
    }

    private Text CreateMetricChip(Transform parent, string name, string iconResource, Color badgeColor, float x, string value, float width)
    {
        GameObject chip = CreatePanel(name, parent, new Color(.055f, .13f, .19f, .97f));
        SetRect(chip.GetComponent<RectTransform>(), new Vector2(0f, .5f), new Vector2(0f, .5f),
            new Vector2(width, 46f), new Vector2(x, 0f));
        GameObject iconBack = CreatePanel("Badge", chip.transform, badgeColor);
        SetRect(iconBack.GetComponent<RectTransform>(), new Vector2(0f, .5f), new Vector2(0f, .5f),
            new Vector2(39f, 38f), new Vector2(23f, 0f));
        GameObject icon = CreateIconImage("Icon", iconBack.transform, iconResource);
        SetRect(icon.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f),
            new Vector2(31f, 31f), Vector2.zero);
        Text text = CreateText("Value", chip.transform, value, 20, TextAnchor.MiddleCenter);
        SetRect(text.rectTransform, new Vector2(.68f, .5f), new Vector2(.68f, .5f),
            new Vector2(81f, 40f), Vector2.zero);
        text.fontStyle = FontStyle.Bold;
        return text;
    }

    private static GameObject CreateIconImage(string name, Transform parent, string resource)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        Image img = obj.GetComponent<Image>();
        img.sprite = Resources.Load<Sprite>("MathRunnerUI/" + resource);
        img.preserveAspect = true;
        img.raycastTarget = false;
        if (img.sprite == null)
            Debug.LogWarning("[V27 HUD] Missing icon MathRunnerUI/" + resource);
        return obj;
    }

    private void BuildInstructions(Transform parent)
    {
        quickGuideBar = CreatePanel("QuickGuide", parent, new Color(0.02f, 0.07f, 0.11f, 0.91f));
        SetRect(quickGuideBar.GetComponent<RectTransform>(), new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f), new Vector2(1210f, 48f), new Vector2(0f, 28f));   // Keep the guide at the bottom, below the character.

        // No alignment through variable-length spaces in a proportional font.
        // Each command owns a fixed-width column, with an independently placed
        // colon at the same offset in every column.
        string[] keys = { "← →", "SPACE", "Q", "SHIFT", "E/F", "B", "R" };
        string[] descriptions = { "Di chuyển", "Nhảy", "Chém", "Lướt gió", "Tương tác", "Cửa hàng", "Uống máu" };
        for (int i = 0; i < keys.Length; i++)
        {
            GameObject column = new GameObject("GuideColumn_" + i, typeof(RectTransform));
            column.transform.SetParent(quickGuideBar.transform, false);
            RectTransform col = column.GetComponent<RectTransform>();
            SetRect(col, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(168f, 46f), new Vector2(-510f + 170f * i, 0f));

            Text key = CreateText("Key", column.transform, keys[i], 17, TextAnchor.MiddleRight);
            SetRect(key.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(64f, 42f), new Vector2(-50f, 0f));
            key.fontStyle = FontStyle.Bold;
            key.color = gold;

            Text colon = CreateText("Colon", column.transform, ":", 19, TextAnchor.MiddleCenter);
            SetRect(colon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(12f, 42f), new Vector2(-12f, 0f));
            colon.color = cream;

            Text description = CreateText("Description", column.transform, descriptions[i],
                16, TextAnchor.MiddleLeft);
            SetRect(description.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(100f, 42f), new Vector2(48f, 0f));
            description.color = cream;
        }
    }

    private void BuildStatusStrip(Transform parent)
    {
        GameObject strip = CreatePanel("AttemptStatus", parent, new Color(.02f,.07f,.12f,.92f));
        SetRect(strip.GetComponent<RectTransform>(), new Vector2(.5f,1f), new Vector2(.5f,1f), new Vector2(1100f,30f), new Vector2(0f,-85f));
        livesText = CreateText("Lives", strip.transform, "MẠNG 3/3", 17, TextAnchor.MiddleLeft);
        livesText.color = gold;
        SetRect(livesText.rectTransform, new Vector2(0f,.5f), new Vector2(0f,.5f), new Vector2(290f,28f), new Vector2(155f,0f));
        string scene = SceneManager.GetActiveScene().name;
        string objective = scene == "Level03_GhostShip" ? "MỤC TIÊU: 20 XU + 3 TRẠM + HẠ BOSS" :
            scene == "Level02_PirateCave" ? "MỤC TIÊU: 20 XU + 3 TRẠM" : "MỤC TIÊU: GIẢI 3 TRẠM TOÁN";
        Text text = CreateText("Objective", strip.transform, objective + "   •   Qua map để lưu", 16, TextAnchor.MiddleCenter);
        SetRect(text.rectTransform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(780f,28f), new Vector2(155f,0f));
    }

    private void BuildStationHint(Transform parent)
    {
        stationHint = CreatePanel("MathStationPrompt", parent, new Color(0.02f, 0.09f, 0.15f, 0.97f));
        SetRect(stationHint.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(690f, 64f), new Vector2(0f, 90f));   // Above the bottom guide.
        stationHintText = CreateText("Prompt", stationHint.transform, string.Empty, 27, TextAnchor.MiddleCenter);
        stationHintText.fontStyle = FontStyle.Bold;
        stationHintText.color = gold;
        StretchFull(stationHintText.rectTransform);
        stationHint.SetActive(false);
    }

    private void Picture(Transform parent, string name, string resource, Vector2 size, Vector2 at)
    {
        Sprite sprite = Resources.Load<Sprite>(resource);
        if (sprite == null) return;
        GameObject go = new GameObject(name,typeof(RectTransform),typeof(Image));
        go.transform.SetParent(parent,false);
        Image image = go.GetComponent<Image>(); image.sprite=sprite; image.preserveAspect=true; image.raycastTarget=false;
        SetRect(go.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),size,at);
    }

    private GameObject DecoratedCard(string name, Transform parent, Vector2 size, Color accent)
    {
        GameObject frame=CreatePanel(name+"Frame",parent,accent);
        SetRect(frame.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),size,Vector2.zero);
        GameObject card=CreatePanel(name,frame.transform,new Color(.025f,.10f,.17f,1f));
        SetRect(card.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),size-new Vector2(8f,8f),Vector2.zero);
        GameObject band=CreatePanel("HeaderBand",card.transform,new Color(.06f,.24f,.33f,1f));
        SetRect(band.GetComponent<RectTransform>(),new Vector2(.5f,1f),new Vector2(.5f,1f),
            new Vector2(size.x-8f,8f),new Vector2(0f,-4f));
        frame.AddComponent<UIPanelMotion>();
        return card;
    }

    private void BuildStartPanel(Transform parent)
    {
        startPanel=CreatePanel("StartPanel",parent,new Color(.005f,.025f,.05f,.82f));
        StretchFull(startPanel.GetComponent<RectTransform>());
        GameObject card=DecoratedCard("StartCard",startPanel.transform,new Vector2(1000f,600f),gold);
        string scene=SceneManager.GetActiveScene().name;
        int map=scene=="Level03_GhostShip"?3:scene=="Level02_PirateCave"?2:1;
        string name=map==3?"TÀU MA HẢI TẶC":map==2?"HANG ĐỘNG HẢI TẶC":"ĐẢO HẢI TẶC";
        Text badge=CreateText("MapText",card.transform,"HẢI TRÌNH 0"+map,20,TextAnchor.MiddleCenter);
        badge.color=new Color(.35f,.92f,.85f);
        SetRect(badge.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(800f,32f),new Vector2(0f,250f));
        Text title=CreateText("Title",card.transform,name,36,TextAnchor.MiddleCenter);
        title.color=gold; title.fontStyle=FontStyle.Bold;
        SetRect(title.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(900f,60f),new Vector2(0f,200f));
        Picture(card.transform,"PirateHero","MathRunnerMenu/PirateCatHero",new Vector2(245f,250f),new Vector2(-340f,25f));
        Text intro=CreateText("Intro",card.transform,"Sẵn sàng khám phá, giải toán và săn kho báu?",21,TextAnchor.MiddleCenter);
        SetRect(intro.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(635f,42f),new Vector2(115f,135f));
        string[] keys={"←   →","SPACE / ↑","Q / J","E / F"};
        string[] labels={"DI CHUYỂN","NHẢY / LƯỚT","TẤN CÔNG","TƯƠNG TÁC"};
        Color[] colors={new Color(.12f,.48f,.72f),new Color(.12f,.56f,.44f),new Color(.72f,.29f,.23f),new Color(.43f,.32f,.66f)};
        for(int i=0;i<4;i++)
        {
            GameObject tile=CreatePanel("Control_"+i,card.transform,colors[i]);
            SetRect(tile.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(280f,88f),new Vector2(-40f+(i%2)*302f,65f-(i/2)*104f));
            Text key=CreateText("Key",tile.transform,keys[i],27,TextAnchor.MiddleCenter); key.fontStyle=FontStyle.Bold;
            SetRect(key.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(270f,40f),new Vector2(0f,16f));
            Text label=CreateText("Action",tile.transform,labels[i],17,TextAnchor.MiddleCenter);
            SetRect(label.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(270f,30f),new Vector2(0f,-23f));
        }
        Text mission=CreateText("Mission",card.transform,map==1?"Thu 20 xu và giải 3 trạm toán để mở rương":
            map==2?"Thu 20 xu và giải 3 trạm toán để mở rương":"Thu 20 xu, giải 3 trạm toán và hạ Thuyền Trưởng Ma",21,TextAnchor.MiddleCenter);
        mission.color=cream;
        SetRect(mission.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(900f,52f),new Vector2(0f,-126f));
        Button start=CreateButton("StartButton",card.transform,"KHỞI HÀNH",27,StartGame);
        SetRect(start.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(380f,64f),new Vector2(0f,-202f));
        Text hint=CreateText("Hint",card.transform,"3 mạng/hành trình • Hết tim: lại map này • Hết mạng: Map 1\nENTER / SPACE để bắt đầu",16,TextAnchor.MiddleCenter);
        hint.color=new Color(.63f,.83f,.91f);
        SetRect(hint.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(920f,46f),new Vector2(0f,-257f));
    }

    private void BuildQuizPanel(Transform parent)
    {
        quizPanel=CreatePanel("MathChallengeOverlay",parent,new Color(.005f,.025f,.05f,.85f));
        StretchFull(quizPanel.GetComponent<RectTransform>());
        GameObject card=DecoratedCard("QuizCard",quizPanel.transform,new Vector2(940f,580f),new Color(.13f,.76f,.71f));
        Picture(card.transform,"BookDecor","MathRunnerUI/Book",new Vector2(60f,60f),new Vector2(-383f,224f));
        quizHeaderText=CreateText("Header",card.transform,"TRẠM TOÁN 1/3",28,TextAnchor.MiddleLeft);
        quizHeaderText.color=gold; quizHeaderText.fontStyle=FontStyle.Bold;
        SetRect(quizHeaderText.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(500f,50f),new Vector2(-85f,224f));
        quizCountdownText=CreateText("Countdown",card.transform,"CÒN 10s",25,TextAnchor.MiddleCenter);
        SetRect(quizCountdownText.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(155f,50f),new Vector2(342f,224f));
        GameObject track=CreatePanel("TimeTrack",card.transform,new Color(.08f,.22f,.30f));
        SetRect(track.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(820f,9f),new Vector2(0f,182f));
        GameObject fill=CreatePanel("TimeRemaining",track.transform,Color.white); StretchFull(fill.GetComponent<RectTransform>());
        quizTimeFill=fill.GetComponent<Image>();
        Texture2D white=Texture2D.whiteTexture;
        quizFillSprite=Sprite.Create(white,new Rect(0,0,white.width,white.height),new Vector2(.5f,.5f),white.width);
        quizTimeFill.sprite=quizFillSprite; quizTimeFill.type=Image.Type.Filled;
        quizTimeFill.fillMethod=Image.FillMethod.Horizontal; quizTimeFill.fillOrigin=0;
        GameObject plate=CreatePanel("QuestionPlate",card.transform,new Color(.92f,.98f,1f));
        SetRect(plate.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(820f,104f),new Vector2(0f,103f));
        quizQuestionText=CreateText("Question",plate.transform,"?",48,TextAnchor.MiddleCenter); StretchFull(quizQuestionText.rectTransform);
        quizQuestionText.color=new Color(.03f,.12f,.2f); quizQuestionText.fontStyle=FontStyle.Bold;
        for(int i=0;i<4;i++)
        {
            int index=i;
            GameObject rim=CreatePanel("AnswerFrame_"+i,card.transform,new Color(.22f,.65f,.75f));
            SetRect(rim.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(392f,86f),new Vector2(i%2==0?-211f:211f,-13f-(i/2)*104f));
            Button answer=CreateButton("Answer_"+i,rim.transform,"",34,()=>answerCallback?.Invoke(index));
            SetRect(answer.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(384f,78f),Vector2.zero);
            UseRoundedStyle(answer);
            answer.GetComponent<Image>().color=answerNormal;
            answer.GetComponentInChildren<Text>().color=Color.white;
            answerButtons[i]=answer; answerFrames[i]=rim.GetComponent<Image>();
        }
        quizFeedbackText=CreateText("FeedbackText",card.transform,"",20,TextAnchor.MiddleCenter);
        quizFeedbackText.resizeTextForBestFit = true;
        quizFeedbackText.resizeTextMinSize = 16;
        quizFeedbackText.resizeTextMaxSize = 20;
        SetRect(quizFeedbackText.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(820f,68f),new Vector2(0f,-209f));
        quizFeedbackText.fontStyle=FontStyle.Bold;
        quizPanel.SetActive(false);
    }

    private void BuildNpcDialogPanel(Transform parent)
    {
        npcDialogPanel = CreatePanel("NpcDialog", parent, new Color(0f,0f,0f,0.35f));
        StretchFull(npcDialogPanel.GetComponent<RectTransform>());

        // Keep the whole dialog safely inside the 1280x720 reference canvas.
        // Older builds anchored the text at X=0 while SetRect always uses a
        // centered pivot, which pushed the first 30-40 pixels outside the card.
        GameObject frame = CreatePanel("DialogFrame", npcDialogPanel.transform, gold);
        SetRect(frame.GetComponent<RectTransform>(), new Vector2(0.5f,0f), new Vector2(0.5f,0f), new Vector2(930f, 255f), new Vector2(0f, 145f));
        GameObject card = CreatePanel("DialogCard", frame.transform, navy);
        SetRect(card.GetComponent<RectTransform>(), new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), new Vector2(914f, 239f), Vector2.zero);

        GameObject portrait = CreatePanel("Portrait", card.transform, new Color(0.14f,0.36f,0.47f,1f));
        SetRect(portrait.GetComponent<RectTransform>(), new Vector2(0f,0.5f), new Vector2(0f,0.5f), new Vector2(118f, 154f), new Vector2(78f, 2f));
        Text portraitText = CreateText("PortraitText", portrait.transform, "NPC", 27, TextAnchor.MiddleCenter);
        StretchFull(portraitText.rectTransform);
        portraitText.fontStyle = FontStyle.Bold;
        portraitText.color = gold;
        Sprite guide = SceneManager.GetActiveScene().name == "Level03_GhostShip" ? Map3CharacterSprites.Navigator :
            Resources.Load<Sprite>("MathRunnerMap2/Map2_NPCGuide_V16");
        if (guide != null)
        {
            Image image=portrait.GetComponent<Image>(); image.sprite=guide; image.preserveAspect=true; image.color=Color.white;
            portraitText.gameObject.SetActive(false);
        }

        // Centered anchors make the layout deterministic at every Game-view size.
        npcSpeakerText = CreateText("Speaker", card.transform, "ÔNG LÃO HẢI TẶC", 25, TextAnchor.MiddleLeft);
        SetRect(npcSpeakerText.rectTransform, new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), new Vector2(610f, 46f), new Vector2(63f, 71f));
        npcSpeakerText.fontStyle = FontStyle.Bold;
        npcSpeakerText.color = gold;

        npcMessageText = CreateText("Message", card.transform, string.Empty, 21, TextAnchor.UpperLeft);
        SetRect(npcMessageText.rectTransform, new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), new Vector2(650f, 104f), new Vector2(83f, 0f));
        npcMessageText.color = cream;
        npcMessageText.lineSpacing = 1.02f;
        npcMessageText.fontSize = 19;
        npcMessageText.resizeTextForBestFit = true;
        npcMessageText.resizeTextMinSize = 17;
        npcMessageText.resizeTextMaxSize = 19;

        Button ok = CreateButton("OK", card.transform, "OK [ENTER]", 20, ConfirmNpcDialog);
        SetRect(ok.GetComponent<RectTransform>(), new Vector2(1f,0f), new Vector2(1f,0f), new Vector2(178f, 46f), new Vector2(-112f, 31f));
        npcDialogPanel.SetActive(false);
    }

    private void BuildPausePanel(Transform parent)
    {
        pausePanel=CreatePanel("PausePanel",parent,new Color(.005f,.025f,.05f,.82f)); StretchFull(pausePanel.GetComponent<RectTransform>());
        GameObject card=DecoratedCard("PauseCard",pausePanel.transform,new Vector2(640f,590f),gold);
        Picture(card.transform,"Crown","MathRunnerMenu/TreasureCrown",new Vector2(68f,68f),new Vector2(0f,226f));
        Text title=CreateText("PauseTitle",card.transform,"NGHỈ CHÂN MỘT CHÚT",29,TextAnchor.MiddleCenter); title.color=gold; title.fontStyle=FontStyle.Bold;
        SetRect(title.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(570f,48f),new Vector2(0f,167f));
        string[] names={"Resume","Sound","ShopFromPause","Restart","ReturnMainMenu"};
        string[] labels={"TIẾP TỤC [ESC]","ÂM THANH: BẬT","CỬA HÀNG [B]","CHƠI LẠI MAP","VỀ MÀN HÌNH CHÍNH"};
        UnityEngine.Events.UnityAction[] actions={TogglePauseMenu,ToggleSound,OpenShop,
            ()=>ConfirmAbandon(true),()=>ConfirmAbandon(false)};
        for(int i=0;i<5;i++)
        {
            Button button=CreateButton(names[i],card.transform,labels[i],22,actions[i]);
            SetRect(button.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(480f,57f),new Vector2(0f,99f-i*69f));
            if(i==0) button.GetComponent<Image>().color=new Color(.78f,1f,.9f);   // V46: green-tinted wood = main action
            if(i==4) button.GetComponent<Image>().color=new Color(.72f,.8f,.9f);
            if(i==1) soundButtonText=button.GetComponentInChildren<Text>();
        }
        Text hint=CreateText("PauseHint",card.transform,"Hành trình sẽ tiếp tục ngay khi bạn sẵn sàng",17,TextAnchor.MiddleCenter);
        hint.color=new Color(.6f,.8f,.87f);
        SetRect(hint.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(560f,30f),new Vector2(0f,-242f));
        pausePanel.SetActive(false);
    }

    private PlayerHealth ShopPlayer()
    {
        PlayerController actor = CachedRunner();
        return actor != null ? actor.GetComponent<PlayerHealth>() : null;
    }

    // ===================== V43: three-column shop (equipment | goods | details) =====================
    private static readonly string[] ShopNames = { "KIẾM THÉP", "GIÁP HẢI TẶC", "BÌNH MÁU", "GIÀY GIÓ", "ỦNG LÒ XO", "KHIÊN HỘ VỆ" };
    private static readonly int[] ShopCategory = { 1, 1, 3, 2, 2, 1 };   // 1 trang bị, 2 nâng cấp, 3 tiêu hao
    private static readonly string[] ShopTabNames = { "TẤT CẢ", "TRANG BỊ", "NÂNG CẤP", "TIÊU HAO" };
    private static readonly string[] ShopCategoryNames = { "", "Trang bị", "Nâng cấp", "Tiêu hao" };
    private int shopSelected;
    private int shopTab;
    private int shopLastClickItem = -1;
    private float shopLastClickTime = -10f;
    private readonly GameObject[] shopCells = new GameObject[6];
    private readonly Image[] shopCellBorders = new Image[6];
    private readonly Image[] shopCellPriceBars = new Image[6];
    private readonly Text[] shopCellPrices = new Text[6];
    private readonly CanvasGroup[] shopCellIcons = new CanvasGroup[6];
    private readonly Image[] shopTabImages = new Image[4];
    private readonly Text[] shopTabTexts = new Text[4];
    private readonly GameObject[] shopDetailIcons = new GameObject[6];
    private readonly CanvasGroup[] shopEquipIcons = new CanvasGroup[6];
    private readonly Text[] shopEquipBadges = new Text[6];
    private Text shopDetailName, shopDetailStatus, shopDetailDescription, shopDetailPrice, shopStatsText;
    private Button shopBuyButton;
    private Text shopBuyLabel;
    private readonly Color shopBorder = new Color(.55f, .40f, .16f, 1f);
    private readonly Color shopInner = new Color(.035f, .085f, .14f, 1f);
    private readonly Color shopCellColor = new Color(.06f, .14f, .21f, 1f);
    private readonly Color shopMuted = new Color(.62f, .76f, .84f, 1f);

    private static string ShopDescription(int item)
    {
        switch (item)
        {
            case 0: return "Thanh kiếm thép rèn chắc chắn. Sát thương mỗi nhát chém tăng từ 1 lên 5. Có kiếm, hạ Thuyền Trưởng Ma (35 máu) chỉ cần 7 nhát thay vì 35.";
            case 1: return "Giáp da của hải tặc lão luyện. Tăng tim tối đa thêm 1 (3 → 4). Mua một lần, dùng cho cả hành trình.";
            case 2: return "Cho vào túi, mang theo tối đa " + MathRunnerPlayerProfile.MaxPotionsCarried + " bình. Khi chơi nhấn R hoặc phím 3 để uống, hồi 1 tim. Uống được cả lúc đánh boss, tối đa " + MathRunnerPlayerProfile.MaxPotionsPerMap + " bình mỗi map.";
            case 3: return "Đôi giày nhẹ như gió. Mỗi cấp tăng tốc độ chạy 6%. Nhấn SHIFT (hoặc phím 4) để LƯỚT GIÓ: chạy siêu tốc 3/4/5 giây theo cấp, nạp lại sau 8 giây. Tối đa 3 cấp.";
            case 4: return "Ủng gắn lò xo. Mỗi cấp tăng lực nhảy 6,5%, tối đa 3 cấp. Giá tăng theo cấp.";
            default: return "Tự động đỡ 3 đòn từ quái hoặc bẫy. Không đỡ câu trả lời sai hay rơi vực. Dùng hết mới mua lại được.";
        }
    }

    // price, and a non-null status when the item cannot be bought for a reason other than gold.
    private static int ShopItemState(int item, PlayerHealth health, out string status)
    {
        switch (item)
        {
            case 0: status = MathRunnerPlayerProfile.SwordOwned ? "ĐÃ SỞ HỮU" : null; return 80;
            case 1: status = MathRunnerPlayerProfile.ArmorOwned ? "ĐÃ SỞ HỮU" : null; return 100;
            case 2:
                status = MathRunnerPlayerProfile.PotionStock >= MathRunnerPlayerProfile.MaxPotionsCarried ? "ĐẦY TÚI" : null;
                return 30;
            case 3: status = MathRunnerPlayerProfile.SpeedLevel >= 3 ? "TỐI ĐA" : null; return MathRunnerPlayerProfile.NextSpeedPrice;
            case 4: status = MathRunnerPlayerProfile.JumpLevel >= 3 ? "TỐI ĐA" : null; return MathRunnerPlayerProfile.NextJumpPrice;
            default:
                status = MathRunnerPlayerProfile.ShieldCharges > 0 ? "CÒN " + MathRunnerPlayerProfile.ShieldCharges + " ĐÒN" : null;
                return 90;
        }
    }

    private static string ShopOwnedLine(int item)
    {
        switch (item)
        {
            case 0: return MathRunnerPlayerProfile.SwordOwned ? "Đã trang bị" : "Chưa có";
            case 1: return MathRunnerPlayerProfile.ArmorOwned ? "Đã trang bị" : "Chưa có";
            case 2: return "Trong túi " + MathRunnerPlayerProfile.PotionStock + "/" + MathRunnerPlayerProfile.MaxPotionsCarried + " • uống được " + MathRunnerPlayerProfile.PotionsLeftThisMap + " lần nữa";
            case 3: return "Cấp " + MathRunnerPlayerProfile.SpeedLevel + "/3";
            case 4: return "Cấp " + MathRunnerPlayerProfile.JumpLevel + "/3";
            default: return MathRunnerPlayerProfile.ShieldCharges > 0 ? "Còn " + MathRunnerPlayerProfile.ShieldCharges + " lượt đỡ" : "Chưa có";
        }
    }

    public void RefreshShopIndicator()
    {
        if (shopIndicatorText != null)
            shopIndicatorText.text = "SHOP [B]\n" + MathRunnerPlayerProfile.Gold + " vàng";
        SetLives(GameManager.Instance != null ? GameManager.Instance.LivesRemaining : GameManager.StartingLives);
        RefreshHotbar();
        if (shopPanel == null) return;
        if (!shopPanel.activeSelf) return;   // rebuilt on open; skip work while hidden
        if (shopGoldText != null) shopGoldText.text = "VÀNG: " + MathRunnerPlayerProfile.Gold;
        PlayerHealth health = ShopPlayer();

        for (int i = 0; i < 6; i++)
        {
            if (shopCells[i] == null) continue;
            string status;
            int price = ShopItemState(i, health, out status);
            bool affordable = MathRunnerPlayerProfile.Gold >= price;
            shopCellPrices[i].text = status ?? (price + " VÀNG");
            shopCellPriceBars[i].color = status != null ? new Color(.30f, .37f, .40f) :
                affordable ? gold : new Color(.62f, .32f, .17f);
            shopCellPrices[i].color = status != null || !affordable ? Color.white : new Color(.035f, .055f, .065f);
            shopCellIcons[i].alpha = status != null ? .55f : 1f;
            shopCellBorders[i].color = i == shopSelected ? gold : shopBorder * new Color(1f, 1f, 1f, .7f);
        }
        for (int t = 0; t < 4; t++)
        {
            if (shopTabImages[t] == null) continue;
            shopTabImages[t].color = t == shopTab ? gold : shopCellColor;
            shopTabTexts[t].color = t == shopTab ? new Color(.035f, .055f, .065f) : shopMuted;
        }

        // Details of the selected item.
        for (int i = 0; i < 6; i++) if (shopDetailIcons[i] != null) shopDetailIcons[i].SetActive(i == shopSelected);
        string selStatus;
        int selPrice = ShopItemState(shopSelected, health, out selStatus);
        if (shopDetailName != null) shopDetailName.text = ShopNames[shopSelected];
        if (shopDetailStatus != null)
            shopDetailStatus.text = ShopCategoryNames[ShopCategory[shopSelected]] + "  •  " + ShopOwnedLine(shopSelected);
        if (shopDetailDescription != null) shopDetailDescription.text = ShopDescription(shopSelected);
        if (shopDetailPrice != null)
            shopDetailPrice.text = selStatus != null ? "Giá: " + selPrice + " vàng" :
                MathRunnerPlayerProfile.Gold >= selPrice ? "Giá: " + selPrice + " vàng" :
                "Giá: " + selPrice + " vàng  (thiếu " + (selPrice - MathRunnerPlayerProfile.Gold) + ")";
        if (shopBuyButton != null)
        {
            bool canBuy = selStatus == null && MathRunnerPlayerProfile.Gold >= selPrice;
            shopBuyLabel.text = selStatus ?? (canBuy ? "MUA  [ENTER]" : "CHƯA ĐỦ VÀNG");
            shopBuyButton.GetComponent<Image>().color = canBuy ? Color.white : new Color(.45f, .48f, .52f, 1f);
            shopBuyLabel.color = canBuy ? new Color(1f, .97f, .83f, 1f) : new Color(.8f, .82f, .84f, 1f);
        }

        // Equipment column.
        SetEquip(0, MathRunnerPlayerProfile.SwordOwned, "");
        SetEquip(1, MathRunnerPlayerProfile.ArmorOwned, "");
        SetEquip(2, MathRunnerPlayerProfile.PotionStock > 0,
            MathRunnerPlayerProfile.PotionStock > 0 ? "x" + MathRunnerPlayerProfile.PotionStock : "");
        SetEquip(3, MathRunnerPlayerProfile.SpeedLevel > 0, MathRunnerPlayerProfile.SpeedLevel + "/3");
        SetEquip(4, MathRunnerPlayerProfile.JumpLevel > 0, MathRunnerPlayerProfile.JumpLevel + "/3");
        SetEquip(5, MathRunnerPlayerProfile.ShieldCharges > 0,
            MathRunnerPlayerProfile.ShieldCharges > 0 ? "x" + MathRunnerPlayerProfile.ShieldCharges : "");
        if (shopStatsText != null)
        {
            int maxHearts = health != null ? health.MaxHealth : (MathRunnerPlayerProfile.ArmorOwned ? 4 : 3);
            int heartsNow = health != null ? health.CurrentHealth : maxHearts;
            shopStatsText.text =
                "Tim:  " + heartsNow + "/" + maxHearts + "\n" +
                "Sát thương:  " + MathRunnerPlayerProfile.Damage + "/5\n" +
                "Tốc độ chạy:  +" + (6 * MathRunnerPlayerProfile.SpeedLevel) + "%\n" +
                "Lực nhảy:  +" + (6.5f * MathRunnerPlayerProfile.JumpLevel).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + "%\n" +
                "Khiên:  " + MathRunnerPlayerProfile.ShieldCharges + " lượt đỡ";
        }
    }

    private void SetEquip(int item, bool active, string badge)
    {
        if (shopEquipIcons[item] == null) return;
        shopEquipIcons[item].alpha = active ? 1f : .22f;
        shopEquipBadges[item].text = badge;
    }

    private void OpenShop()
    {
        if (shopPanel == null || (startPanel != null && startPanel.activeSelf) ||
            (quizPanel != null && quizPanel.activeSelf) ||
            (npcDialogPanel != null && npcDialogPanel.activeSelf) ||
            (resultPanel != null && resultPanel.activeSelf) || HasModalOpen ||
            GameManager.Instance == null || GameManager.Instance.LevelCompleted || GameManager.Instance.LevelFailed) return;
        if (Map3CaptainSpirit.IsEngaged)
        {
            ShowToast("Không thể mở cửa hàng khi đang đánh Thuyền Trưởng Ma!", 1.8f);
            return;
        }
        GameManager.Instance?.SetGameplayPaused(true);
        shopOpenedFrame = Time.frameCount;
        shopPanel.SetActive(true);
        shopPanel.transform.SetAsLastSibling();
        if (shopFeedbackText != null)
            shopFeedbackText.text = "Vàng và đồ chỉ được lưu khi mở rương cuối map.";
        SelectShopItem(shopSelected, false);
    }

    private void CloseShop()
    {
        if (shopPanel == null) return;
        shopPanel.SetActive(false);
        // If the shop was opened from Pause, leave the game paused.
        GameManager.Instance?.SetGameplayPaused(pauseMenuOpen);
    }

    private bool ShopItemVisible(int item) => shopTab == 0 || ShopCategory[item] == shopTab;

    private void SetShopTab(int tab)
    {
        shopTab = (tab % 4 + 4) % 4;
        LayoutShopCells();
        if (!ShopItemVisible(shopSelected))
            for (int i = 0; i < 6; i++) if (ShopItemVisible(i)) { shopSelected = i; break; }
        RefreshShopIndicator();
    }

    private void SelectShopItem(int item, bool playSound)
    {
        if (item < 0 || item > 5) return;
        if (!ShopItemVisible(item)) { shopTab = 0; LayoutShopCells(); }
        if (playSound && item != shopSelected) AudioManager.Instance?.PlayUI();
        shopSelected = item;
        RefreshShopIndicator();
    }

    // Arrow keys move through the visible cells in reading order (3 per row).
    private void MoveShopSelection(int delta)
    {
        System.Collections.Generic.List<int> visible = new System.Collections.Generic.List<int>();
        for (int i = 0; i < 6; i++) if (ShopItemVisible(i)) visible.Add(i);
        int at = Mathf.Max(0, visible.IndexOf(shopSelected));
        int next = Mathf.Clamp(at + delta, 0, visible.Count - 1);
        SelectShopItem(visible[next], true);
    }

    private void ShopCellClicked(int item)
    {
        bool doubleClick = item == shopLastClickItem && Time.unscaledTime - shopLastClickTime < .35f;
        shopLastClickItem = item;
        shopLastClickTime = Time.unscaledTime;
        SelectShopItem(item, true);
        if (doubleClick) BuyShopItem(item);
    }

    private void LayoutShopCells()
    {
        int slot = 0;
        for (int i = 0; i < 6; i++)
        {
            if (shopCells[i] == null) continue;
            bool show = ShopItemVisible(i);
            shopCells[i].SetActive(show);
            if (!show) continue;
            shopCells[i].GetComponent<RectTransform>().anchoredPosition =
                new Vector2(-142f + (slot % 3) * 142f, 58f - (slot / 3) * 166f);
            slot++;
        }
    }

    private void BuyShopItem(int item)
    {
        if (shopPanel == null || !shopPanel.activeSelf || GameManager.Instance == null ||
            GameManager.Instance.LevelCompleted || GameManager.Instance.LevelFailed) return;
        PlayerHealth health = ShopPlayer();
        string message;
        bool ok;
        switch (item)
        {
            case 0: ok = MathRunnerPlayerProfile.BuySword(out message); break;
            case 1: ok = MathRunnerPlayerProfile.BuyArmor(health, out message); break;
            case 2: ok = MathRunnerPlayerProfile.BuyPotion(health, out message); break;
            case 3: ok = MathRunnerPlayerProfile.BuySpeed(out message); break;
            case 4: ok = MathRunnerPlayerProfile.BuyJump(out message); break;
            case 5: ok = MathRunnerPlayerProfile.BuyShield(out message); break;
            default: ok = false; message = "Vật phẩm không hợp lệ."; break;
        }
        if (shopFeedbackText != null)
        {
            shopFeedbackText.text = message;
            shopFeedbackText.color = ok ? new Color(.45f, .95f, .55f) : new Color(1f, .62f, .45f);
        }
        if (ok) AudioManager.Instance?.PlayUI();
        RefreshShopIndicator();
    }

    // ===================== V44: item hotbar (right side of the screen) =====================
    private GameObject hotbar;
    private readonly CanvasGroup[] hotIcons = new CanvasGroup[6];
    private readonly Text[] hotBadges = new Text[6];
    private readonly Image[] hotFrames = new Image[6];
    private readonly float[] hotFlashUntil = new float[6];

    private void BuildHotbar(Transform parent)
    {
        hotbar = CreatePanel("ItemHotbar", parent, new Color(.02f, .06f, .10f, .92f));
        SetRect(hotbar.GetComponent<RectTransform>(), new Vector2(1f, .5f), new Vector2(1f, .5f), new Vector2(84f, 472f), new Vector2(-50f, 0f));
        GameObject edge = CreatePanel("Edge", hotbar.transform, shopBorder);
        SetRect(edge.GetComponent<RectTransform>(), new Vector2(0f, .5f), new Vector2(0f, .5f), new Vector2(3f, 472f), new Vector2(1.5f, 0f));
        string[] keys = { "1", "2", "3 / Q", "4", "5", "6" };
        for (int i = 0; i < 6; i++)
        {
            int slot = i;
            GameObject border = CreatePanel("Slot" + i, hotbar.transform, shopBorder);
            SetRect(border.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(68f, 68f), new Vector2(0f, 195f - 78f * i));
            Button button = border.AddComponent<Button>();
            button.targetGraphic = border.GetComponent<Image>();
            button.onClick.AddListener(() => UseHotbarSlot(slot));
            GameObject inside = CreatePanel("Inside", border.transform, shopCellColor);
            SetRect(inside.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(62f, 62f), Vector2.zero);
            inside.GetComponent<Image>().raycastTarget = false;
            hotIcons[i] = ShopIcon(inside.transform, i, new Vector2(48f, 48f), new Vector2(0f, 2f));
            Text key = CreateText("Key", inside.transform, keys[i], 13, TextAnchor.UpperLeft);
            key.color = gold;
            key.fontStyle = FontStyle.Bold;
            key.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, .9f);
            SetRect(key.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(58f, 58f), Vector2.zero);
            Text badge = CreateText("Badge", inside.transform, "", 14, TextAnchor.LowerRight);
            badge.fontStyle = FontStyle.Bold;
            badge.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, .9f);
            SetRect(badge.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(58f, 58f), Vector2.zero);
            hotBadges[i] = badge;
            hotFrames[i] = border.GetComponent<Image>();
        }
        RefreshHotbar();
    }

    public void RefreshHotbar()
    {
        if (hotbar == null) return;
        int stock = MathRunnerPlayerProfile.PotionStock;
        bool[] owned = { MathRunnerPlayerProfile.SwordOwned, MathRunnerPlayerProfile.ArmorOwned, stock > 0,
                         MathRunnerPlayerProfile.SpeedLevel > 0, MathRunnerPlayerProfile.JumpLevel > 0, MathRunnerPlayerProfile.ShieldCharges > 0 };
        string[] badges = { "", "", stock > 0 ? "x" + stock : "0",
                            MathRunnerPlayerProfile.SpeedLevel > 0 ? MathRunnerPlayerProfile.SpeedLevel + "/3" : "",
                            MathRunnerPlayerProfile.JumpLevel > 0 ? MathRunnerPlayerProfile.JumpLevel + "/3" : "",
                            MathRunnerPlayerProfile.ShieldCharges > 0 ? "x" + MathRunnerPlayerProfile.ShieldCharges : "" };
        // V47: wind boots show sprint time left (cyan) or recharge (grey) live.
        PlayerController windRunner = MathRunnerPlayerProfile.SpeedLevel > 0 ? CachedRunner() : null;
        float windLeft = windRunner != null ? windRunner.WindRemaining : 0f;
        float windWait = windRunner != null ? windRunner.WindCooldownRemaining : 0f;
        if (windLeft > 0f) badges[3] = Mathf.CeilToInt(windLeft) + "s";
        else if (windWait > 0f) badges[3] = Mathf.CeilToInt(windWait).ToString();
        else if (MathRunnerPlayerProfile.SpeedLevel > 0) badges[3] = "LƯỚT";
        for (int i = 0; i < 6; i++)
        {
            if (hotIcons[i] == null) continue;
            hotIcons[i].alpha = owned[i] ? 1f : .22f;
            hotBadges[i].text = badges[i];
            hotBadges[i].color = i == 2 && stock == 0 ? new Color(1f, .5f, .4f) :
                i == 3 && windLeft > 0f ? new Color(.55f, .95f, 1f) :
                i == 3 && windWait > 0f ? new Color(.7f, .72f, .76f) : Color.white;
            if (i == 3) hotBadges[i].fontSize = badges[3] == "LƯỚT" ? 12 : 15;
            if (i == 3 && windWait > 0f) hotIcons[i].alpha = .45f;
            bool flash = Time.unscaledTime < hotFlashUntil[i];
            // The potion slot is the only one you press to use; keep it highlighted when it can be drunk.
            hotFrames[i].color = flash ? new Color(.45f, .95f, .55f) :
                i == 3 && windLeft > 0f ? new Color(.45f, .9f, 1f) :
                i == 3 && windWait <= 0f && MathRunnerPlayerProfile.SpeedLevel > 0 ? gold :
                i == 2 && stock > 0 ? gold : shopBorder * new Color(1f, 1f, 1f, .75f);
        }
    }

    private PlayerController cachedRunner;
    private float nextWindBadge;
    private PlayerController CachedRunner()
    {
        if (cachedRunner == null) cachedRunner = FindAnyObjectByType<PlayerController>();
        return cachedRunner;
    }

    // Called every frame from Update: refresh the boots badge a few times a second while it counts.
    private void TickWindBadge()
    {
        if (hotbar == null || MathRunnerPlayerProfile.SpeedLevel <= 0 || Time.unscaledTime < nextWindBadge) return;
        nextWindBadge = Time.unscaledTime + .2f;
        PlayerController r = CachedRunner();
        if (r != null && (r.WindRemaining > 0f || r.WindCooldownRemaining > 0f || hotBadges[3] == null || hotBadges[3].text != "LƯỚT"))
            RefreshHotbar();
    }

    private void UseHotbarSlot(int slot)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying || HasModalOpen) return;
        string message;
        if (slot == 2)
        {
            PlayerHealth health = ShopPlayer();
            bool ok = MathRunnerPlayerProfile.UsePotion(health, out message);
            if (ok) { AudioManager.Instance?.PlayUI(); StartCoroutine(FlashHotbarSlot(2)); }
            if (!string.IsNullOrEmpty(message)) ShowToast(message, ok ? 1.4f : 1.8f);
            RefreshHotbar();
            return;
        }
        switch (slot)
        {
            case 0: message = MathRunnerPlayerProfile.SwordOwned ? "Kiếm Thép: đang trang bị, sát thương 5 mỗi nhát." : "Chưa có Kiếm Thép, mua ở cửa hàng (B)."; break;
            case 1: message = MathRunnerPlayerProfile.ArmorOwned ? "Giáp Hải Tặc: đang trang bị, tim tối đa 4." : "Chưa có Giáp, mua ở cửa hàng (B)."; break;
            case 3:
            {
                PlayerController runner = CachedRunner();
                message = "Chưa có Giày Gió, mua ở cửa hàng (B).";
                bool ok = runner != null && runner.TryWindSprint(out message);
                if (message == null) message = "";
                if (ok) { StartCoroutine(FlashHotbarSlot(3)); ShowToast(message, 1.4f); RefreshHotbar(); return; }
                break;
            }
            case 4: message = MathRunnerPlayerProfile.JumpLevel > 0 ? "Ủng Lò Xo cấp " + MathRunnerPlayerProfile.JumpLevel + "/3: tự động nhảy cao hơn." : "Chưa có Ủng Lò Xo, mua ở cửa hàng (B)."; break;
            default: message = MathRunnerPlayerProfile.ShieldCharges > 0 ? "Khiên tự đỡ đòn, còn " + MathRunnerPlayerProfile.ShieldCharges + " lượt." : "Chưa có Khiên, mua ở cửa hàng (B)."; break;
        }
        ShowToast(message, 1.6f);
    }

    private System.Collections.IEnumerator FlashHotbarSlot(int slot)
    {
        hotFlashUntil[slot] = Time.unscaledTime + .35f;
        RefreshHotbar();
        yield return new WaitForSecondsRealtime(.36f);
        RefreshHotbar();
    }

    // A gold-edged frame with a dark inside; returns the inside.
    private Transform ShopFrame(string name, Transform parent, Vector2 size, Vector2 position, string title)
    {
        GameObject edge = CreatePanel(name, parent, shopBorder);
        SetRect(edge.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), size, position);
        GameObject inner = CreatePanel("Inner", edge.transform, shopInner);
        SetRect(inner.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), size - new Vector2(6f, 6f), Vector2.zero);
        if (!string.IsNullOrEmpty(title))
        {
            Text t = CreateText("Title", inner.transform, title, 17, TextAnchor.MiddleLeft);
            t.color = gold;
            t.fontStyle = FontStyle.Bold;
            SetRect(t.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(size.x - 36f, 30f),
                new Vector2(0f, size.y / 2f - 24f));
            GameObject rule = CreatePanel("Rule", inner.transform, shopBorder);
            SetRect(rule.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(size.x - 36f, 2f),
                new Vector2(0f, size.y / 2f - 42f));
        }
        return inner.transform;
    }

    // Item picture (atlas icon, or the drawn shield) inside a CanvasGroup so it can be dimmed.
    private CanvasGroup ShopIcon(Transform parent, int item, Vector2 size, Vector2 position)
    {
        GameObject holder = new GameObject("Icon" + item, typeof(RectTransform), typeof(CanvasGroup));
        holder.transform.SetParent(parent, false);
        SetRect(holder.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), size, position);
        CanvasGroup group = holder.GetComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;
        if (item < 5) ShopItemArt.Add(holder.transform, item, size, Vector2.zero);
        else
        {
            GameObject badge = new GameObject("ShieldIllustration", typeof(RectTransform), typeof(CanvasRenderer), typeof(ShieldBadge));
            badge.transform.SetParent(holder.transform, false);
            SetRect(badge.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), size * .95f, Vector2.zero);
            badge.GetComponent<Graphic>().raycastTarget = false;
        }
        return group;
    }

    private void BuildShopPanel(Transform parent)
    {
        shopPanel = CreatePanel("MathRunnerShop", parent, new Color(.005f, .02f, .04f, .9f));
        StretchFull(shopPanel.GetComponent<RectTransform>());
        GameObject cardEdge = CreatePanel("ShopCardEdge", shopPanel.transform, shopBorder);
        SetRect(cardEdge.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(1196f, 656f), Vector2.zero);
        GameObject card = CreatePanel("ShopCard", cardEdge.transform, navy);
        SetRect(card.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(1188f, 648f), Vector2.zero);
        Transform c = card.transform;

        // Header: title, gold, close.
        Text title = CreateText("ShopTitle", c, "CỬA HÀNG HẢI TẶC", 28, TextAnchor.MiddleLeft);
        title.color = gold;
        title.fontStyle = FontStyle.Bold;
        SetRect(title.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(520f, 46f), new Vector2(-262f, 290f));
        ShopItemArt.Add(c, 5, new Vector2(46f, 46f), new Vector2(-552f, 290f));   // market-stall icon
        GameObject goldPill = CreatePanel("GoldPill", c, navy2);
        SetRect(goldPill.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(230f, 40f), new Vector2(250f, 290f));
        shopGoldText = CreateText("ShopGold", goldPill.transform, "", 20, TextAnchor.MiddleCenter);
        shopGoldText.color = gold;
        shopGoldText.fontStyle = FontStyle.Bold;
        SetRect(shopGoldText.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(220f, 36f), Vector2.zero);
        Button close = CreateButton("ShopClose", c, "ĐÓNG  [ESC]", 16, CloseShop);
        SetRect(close.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(170f, 40f), new Vector2(490f, 290f));

        // ---- Left: equipment.
        Transform left = ShopFrame("EquipFrame", c, new Vector2(330f, 492f), new Vector2(-414f, 12f), "TRANG BỊ");
        GameObject portrait = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
        portrait.transform.SetParent(left, false);
        SetRect(portrait.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(120f, 150f), new Vector2(0f, 98f));
        Image portraitImage = portrait.GetComponent<Image>();
        portraitImage.sprite = PlayerSceneVisual.PortraitSprite;
        portraitImage.preserveAspect = true;
        portraitImage.raycastTarget = false;
        portraitImage.enabled = portraitImage.sprite != null;
        string[] slotLabels = { "VŨ KHÍ", "GIÁP", "BÌNH MÁU", "GIÀY", "ỦNG", "KHIÊN" };
        // left column: weapon, armor, shield; right column: boots, spring boots, potion
        Vector2[] slotPos = { new Vector2(-112f, 150f), new Vector2(-112f, 66f), new Vector2(112f, -18f),
                              new Vector2(112f, 150f), new Vector2(112f, 66f), new Vector2(-112f, -18f) };
        for (int i = 0; i < 6; i++)
        {
            GameObject slotEdge = CreatePanel("Slot" + i, left, shopBorder * new Color(1f, 1f, 1f, .8f));
            SetRect(slotEdge.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(62f, 62f), slotPos[i]);
            GameObject slot = CreatePanel("Inside", slotEdge.transform, shopCellColor);
            SetRect(slot.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(56f, 56f), Vector2.zero);
            shopEquipIcons[i] = ShopIcon(slot.transform, i, new Vector2(46f, 46f), Vector2.zero);
            Text badge = CreateText("Badge", slot.transform, "", 13, TextAnchor.LowerRight);
            badge.color = Color.white;
            badge.fontStyle = FontStyle.Bold;
            SetRect(badge.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(52f, 52f), Vector2.zero);
            badge.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, .9f);
            shopEquipBadges[i] = badge;
            Text label = CreateText("Label", left, slotLabels[i], 13, TextAnchor.MiddleCenter);
            label.color = shopMuted;
            SetRect(label.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(90f, 18f), slotPos[i] + new Vector2(0f, -42f));
        }
        GameObject statsBox = CreatePanel("Stats", left, shopCellColor);
        SetRect(statsBox.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(290f, 132f), new Vector2(0f, -163f));
        shopStatsText = CreateText("StatsText", statsBox.transform, "", 16, TextAnchor.MiddleLeft);
        shopStatsText.lineSpacing = 1.1f;
        SetRect(shopStatsText.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(262f, 124f), Vector2.zero);

        // ---- Middle: goods grid with tabs.
        Transform mid = ShopFrame("GoodsFrame", c, new Vector2(456f, 492f), new Vector2(-16f, 12f), "HÀNG HÓA");
        for (int t = 0; t < 4; t++)
        {
            int tab = t;
            GameObject tabObject = CreatePanel("Tab" + t, mid, shopCellColor);
            SetRect(tabObject.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(100f, 32f), new Vector2(-159f + t * 106f, 181f));
            Button tabButton = tabObject.AddComponent<Button>();
            tabButton.targetGraphic = tabObject.GetComponent<Image>();
            tabButton.onClick.AddListener(() => { AudioManager.Instance?.PlayUI(); SetShopTab(tab); });
            Text tabText = CreateText("Label", tabObject.transform, ShopTabNames[t], 14, TextAnchor.MiddleCenter);
            tabText.fontStyle = FontStyle.Bold;
            StretchFull(tabText.rectTransform);
            shopTabImages[t] = tabObject.GetComponent<Image>();
            shopTabTexts[t] = tabText;
        }
        for (int i = 0; i < 6; i++)
        {
            int item = i;
            GameObject border = CreatePanel("Cell" + i, mid, shopBorder);
            SetRect(border.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(132f, 156f), Vector2.zero);
            Button cellButton = border.AddComponent<Button>();
            cellButton.targetGraphic = border.GetComponent<Image>();
            ColorBlock colors = cellButton.colors;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
            colors.pressedColor = new Color(.85f, .85f, .85f, 1f);
            cellButton.colors = colors;
            cellButton.onClick.AddListener(() => ShopCellClicked(item));
            GameObject inside = CreatePanel("Inside", border.transform, shopCellColor);
            SetRect(inside.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(124f, 148f), Vector2.zero);
            inside.GetComponent<Image>().raycastTarget = false;
            shopCellIcons[i] = ShopIcon(inside.transform, i, new Vector2(78f, 74f), new Vector2(0f, 26f));
            Text key = CreateText("Key", inside.transform, (i + 1).ToString(), 15, TextAnchor.UpperLeft);
            key.color = gold;
            key.fontStyle = FontStyle.Bold;
            SetRect(key.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(112f, 138f), Vector2.zero);
            Text nameText = CreateText("Name", inside.transform, ShopNames[i], 14, TextAnchor.MiddleCenter);
            nameText.fontStyle = FontStyle.Bold;
            SetRect(nameText.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(120f, 20f), new Vector2(0f, -27f));
            GameObject priceBar = CreatePanel("Price", inside.transform, gold);
            SetRect(priceBar.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(112f, 28f), new Vector2(0f, -56f));
            priceBar.GetComponent<Image>().raycastTarget = false;
            Text price = CreateText("PriceText", priceBar.transform, "", 14, TextAnchor.MiddleCenter);
            price.fontStyle = FontStyle.Bold;
            StretchFull(price.rectTransform);
            shopCells[i] = border;
            shopCellBorders[i] = border.GetComponent<Image>();
            shopCellPriceBars[i] = priceBar.GetComponent<Image>();
            shopCellPrices[i] = price;
        }
        LayoutShopCells();
        Text gridHint = CreateText("GridHint", mid, "Nhấp một ô để xem • nhấp đúp để mua nhanh", 14, TextAnchor.MiddleCenter);
        gridHint.color = shopMuted;
        SetRect(gridHint.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(420f, 22f), new Vector2(0f, -224f));

        // ---- Right: details.
        Transform right = ShopFrame("DetailFrame", c, new Vector2(346f, 492f), new Vector2(404f, 12f), "CHI TIẾT VẬT PHẨM");
        GameObject iconEdge = CreatePanel("IconEdge", right, shopBorder);
        SetRect(iconEdge.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(116f, 116f), new Vector2(0f, 135f));
        GameObject iconInside = CreatePanel("Inside", iconEdge.transform, shopCellColor);
        SetRect(iconInside.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(110f, 110f), Vector2.zero);
        for (int i = 0; i < 6; i++)
            shopDetailIcons[i] = ShopIcon(iconInside.transform, i, new Vector2(92f, 92f), Vector2.zero).gameObject;
        shopDetailName = CreateText("Name", right, "", 22, TextAnchor.MiddleCenter);
        shopDetailName.color = gold;
        shopDetailName.fontStyle = FontStyle.Bold;
        SetRect(shopDetailName.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(310f, 30f), new Vector2(0f, 56f));
        shopDetailStatus = CreateText("Status", right, "", 15, TextAnchor.MiddleCenter);
        shopDetailStatus.color = new Color(.55f, .88f, .95f);
        SetRect(shopDetailStatus.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(310f, 22f), new Vector2(0f, 28f));
        shopDetailDescription = CreateText("Description", right, "", 15, TextAnchor.UpperLeft);
        shopDetailDescription.lineSpacing = 1.05f;
        SetRect(shopDetailDescription.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(300f, 96f), new Vector2(0f, -40f));
        shopDetailPrice = CreateText("Price", right, "", 17, TextAnchor.MiddleCenter);
        shopDetailPrice.fontStyle = FontStyle.Bold;
        SetRect(shopDetailPrice.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(310f, 26f), new Vector2(0f, -106f));
        shopBuyButton = CreateButton("Buy", right, "MUA", 18, () => BuyShopItem(shopSelected));
        SetRect(shopBuyButton.GetComponent<RectTransform>(), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(250f, 46f), new Vector2(0f, -150f));
        shopBuyLabel = shopBuyButton.GetComponentInChildren<Text>();
        shopFeedbackText = CreateText("ShopFeedback", right, "", 14, TextAnchor.MiddleCenter);
        shopFeedbackText.color = gold;
        SetRect(shopFeedbackText.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(310f, 44f), new Vector2(0f, -208f));

        // Footer: keyboard help.
        Text help = CreateText("ShopHelp", c, "1–6 hoặc mũi tên: chọn   •   TAB: đổi mục   •   ENTER: mua   •   ESC / B: đóng   •   Khi chơi: R uống bình máu", 15, TextAnchor.MiddleCenter);
        help.color = shopMuted;
        SetRect(help.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(1100f, 26f), new Vector2(0f, -274f));
        shopPanel.SetActive(false);
    }

    private void BuildResultPanel(Transform parent)
    {
        resultPanel = CreatePanel("ResultPanel", parent, new Color(0.005f,0.025f,0.05f,0.82f));
        StretchFull(resultPanel.GetComponent<RectTransform>());
        GameObject frame = CreatePanel("ResultFrame", resultPanel.transform, gold);
        SetRect(frame.GetComponent<RectTransform>(), new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), new Vector2(720f, 500f), Vector2.zero);
        GameObject card = CreatePanel("Card", frame.transform, navy);
        SetRect(card.GetComponent<RectTransform>(), new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), new Vector2(704f, 484f), Vector2.zero);
        Text title = CreateText("ResultTitle", card.transform, "KHO BÁU ĐÃ MỞ!", 43, TextAnchor.MiddleCenter);
        SetRect(title.rectTransform, new Vector2(0.5f,0.82f), new Vector2(0.5f,0.82f), new Vector2(620f, 70f), Vector2.zero);
        title.fontStyle = FontStyle.Bold;
        title.color = gold;
        Text result = CreateText("ResultText", card.transform, string.Empty, 26, TextAnchor.MiddleCenter);
        SetRect(result.rectTransform, new Vector2(0.5f,0.47f), new Vector2(0.5f,0.47f), new Vector2(610f, 250f), Vector2.zero);
        Text next = CreateText("Next", card.transform, "ĐANG CHUYỂN SANG MAP 2...", 24, TextAnchor.MiddleCenter);
        SetRect(next.rectTransform, new Vector2(0.5f,0.13f), new Vector2(0.5f,0.13f), new Vector2(600f, 50f), Vector2.zero);
        next.fontStyle = FontStyle.Bold;
        next.color = gold;
        resultPanel.SetActive(false);
    }

    private void StartGame()
    {
        startPanel.SetActive(false);
        GameManager.Instance?.StartAttempt();
        string sceneName = SceneManager.GetActiveScene().name;
        ShowToast(sceneName == "Level03_GhostShip"
            ? "Map cuối: B mở SHOP (khóa khi đang đánh boss), E giải toán, Q hạ quái và boss!"
            : sceneName == "Level02_PirateCave"
                ? "Hãy tiến vào hang, vượt bẫy và giải 3 thử thách toán!"
                : "Thu 20 xu, giải 3 trạm toán rồi chạm vào rương. Ông lão đang chờ bạn!", 3f);
        if (quickGuideBar != null) StartCoroutine(HideQuickGuideAfter(10f));
    }

    private IEnumerator HideQuickGuideAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (quickGuideBar != null) quickGuideBar.SetActive(false);
    }

    private void ConfirmNpcDialog()
    {
        if (npcDialogPanel == null || !npcDialogPanel.activeSelf) return;
        npcDialogPanel.SetActive(false);
        LastPanelClosedFrame = Time.frameCount;
        Action callback = npcDialogCallback;
        npcDialogCallback = null;
        callback?.Invoke();
    }

    private void TogglePauseMenu()
    {
        if (HasModalOpen || GameManager.Instance == null ||
            GameManager.Instance.LevelCompleted || GameManager.Instance.LevelFailed) return;
        if (shopPanel != null && shopPanel.activeSelf) { CloseShop(); return; }
        pauseMenuOpen = !pauseMenuOpen;
        pausePanel.SetActive(pauseMenuOpen);
        if (pauseMenuOpen) pausePanel.transform.SetAsLastSibling();
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        GameManager.Instance?.SetGameplayPaused(pauseMenuOpen);
    }

    private void ToggleSound()
    {
        AudioManager.Instance?.ToggleMute();
        if (soundButtonText != null)
            soundButtonText.text = AudioManager.Instance != null && AudioManager.Instance.IsMuted ? "ÂM THANH: TẮT" : "ÂM THANH: BẬT";
    }

    private Button CreateButton(string name, Transform parent, string label, int fontSize, UnityEngine.Events.UnityAction callback)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        image.color = gold;
        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlayUI();
            callback?.Invoke();
        });
        Text text = CreateText("Label", go.transform, label, fontSize, TextAnchor.MiddleCenter);
        StretchFull(text.rectTransform);
        text.color = new Color(0.035f, 0.055f, 0.065f, 1f);
        text.fontStyle = FontStyle.Bold;
        StyleVictoryButton(button);   // V46: carved-wood button like the main menu
        return button;
    }

    private GameObject CreatePanel(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        return go;
    }

    private Text CreateText(string name, Transform parent, string value, int fontSize, TextAnchor alignment)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        Text text = go.GetComponent<Text>();
        text.raycastTarget = false;
        text.supportRichText = false;
        text.font = uiFont;
        text.text = value;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.resizeTextForBestFit = false;
        return text;
    }

    private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 size, Vector2 position)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }

    private static void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static string FormatTime(float seconds)
    {
        int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
        return $"{total / 60:00}:{total % 60:00}";
    }

    private static void EnsureEventSystem()
    {
        EventSystem events = FindAnyObjectByType<EventSystem>();
        if (events == null)
            events = new GameObject("EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();
        events.enabled = true;
        InputSystemUIInputModule input = events.GetComponent<InputSystemUIInputModule>();
        if (input == null) input = events.gameObject.AddComponent<InputSystemUIInputModule>();
        foreach (BaseInputModule other in events.GetComponents<BaseInputModule>())
            if (other != input) other.enabled = false;
        input.enabled = true;
        if (input.point == null || input.leftClick == null) input.AssignDefaultActions();
    }
}
