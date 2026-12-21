using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Main menu is authored as real Unity UI objects (Canvas, Image, Button, Text,
// Slider, EventSystem). The scene contains this component; it creates the UI
// automatically so no manual drag/drop setup is required after ZIP import.
// All measurements/visual resources are centralized and editable here.
public sealed class MainMenuController : MonoBehaviour
{
    [Header("Reference layout – 16:9")]
    public Vector2 referenceResolution = new Vector2(1280f, 720f);
    public Vector2 logoPosition = new Vector2(32f, 270f);
    public Vector2 heroPosition = new Vector2(-377f, -118f);
    public Vector2 menuPosition = new Vector2(166f, -62f);
    public float hoverScale = 1.055f;

    private readonly Color gold = new Color(1f, .76f, .29f, 1f);
    private readonly Color cream = new Color(1f, .97f, .83f, 1f);
    private readonly Color ink = new Color(.045f, .085f, .13f, 1f);
    private readonly Color cyan = new Color(.31f, .88f, 1f, 1f);
    private Font font;
    private Canvas canvas;
    private RectTransform canvasRect;
    private GameObject activeModal;
    private GameObject helpModal;
    private GameObject settingsModal;
    private GameObject achievementsModal;
    private GameObject historyModal;
    private GameObject leaderboardModal;
    private GameObject exitModal;
    private GameObject playerNameModal;
    private InputField playerNameInput;
    private Text playerNameError;
    private Text historyFilterText;
    private string historyFilter;
    private Button playButton;
    private Button musicToggle;
    private Button demoToggle;
    private Button sfxToggle;
    private Slider musicSlider;
    private Slider sfxSlider;
    private Text achievementHighlight;
    private Text historyText;
    private Text historyPageText;
    private int historyPage;
    private RectTransform hero;
    private RectTransform glow;
    private float animationTime;

    private void Awake()
    {
        Time.timeScale = 1f;
        MathRunnerPlayerProfile.RollbackUnfinishedMap();
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        MakeEventSystem();
        EnsureMenuCamera();
        if (transform.Find("MainMenuCanvas") == null)
            BuildUI();
        else
            BindBakedUI();
    }

#if UNITY_EDITOR
    // One-click editor baking creates real, serialized Canvas/Image/Button/Text/Slider
    // objects in the scene for subsequent visual editing in the Unity Inspector.
    // Awake() rebinds event callbacks after a baked scene is reloaded.
    public void BakeEditableUI()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        Transform existing = transform.Find("MainMenuCanvas");
        if (existing != null) DestroyImmediate(existing.gameObject);
        MakeEventSystem();
        BuildUI();
    }
#endif

    private void BindBakedUI()
    {
        Transform root = transform.Find("MainMenuCanvas");
        canvasRect = root.GetComponent<RectTransform>();
        canvas = root.GetComponent<Canvas>();
        hero = root.Find("PirateCatHero").GetComponent<RectTransform>();
        glow = root.Find("HeroGlow").GetComponent<RectTransform>();
        playButton = RebindButton(root, "Button_1", OpenPlayerName);
        RebindButton(root, "Button_2", OpenHelp);
        RebindButton(root, "Button_3", OpenSettings);
        RebindButton(root, "Button_4", OpenAchievements);
        RebindButton(root, "Button_5", OpenExit);
        helpModal = root.Find("HelpModal").gameObject;
        settingsModal = root.Find("SettingsModal").gameObject;
        achievementsModal = root.Find("AchievementModal").gameObject;
        exitModal = root.Find("ExitModal").gameObject;
        Transform existingNameModal = root.Find("PlayerNameModal");
        playerNameModal = existingNameModal == null ? BuildPlayerName() : existingNameModal.gameObject;
        Transform nameCard = playerNameModal.transform.Find("EditablePanel");
        playerNameInput = nameCard.Find("PlayerNameInput").GetComponent<InputField>();
        playerNameError = nameCard.Find("PlayerNameError").GetComponent<Text>();
        RebindButton(nameCard, "PlayerNameContinue", ConfirmPlayerName);
        FixCompactCloseButton(RebindButton(nameCard, "Close", CloseModal));
        Transform existingHistory = root.Find("HistoryModal");
        historyModal = existingHistory == null ? BuildHistory() : existingHistory.gameObject;
        RebindModalClose(helpModal);
        RebindModalClose(settingsModal);
        RebindModalClose(achievementsModal);
        RebindModalClose(historyModal);
        RebindModalClose(exitModal);
        Transform settingsCard = settingsModal.transform.Find("EditablePanel");
        musicToggle = RebindButton(settingsCard, "MusicEnabled", ToggleMusic);
        sfxToggle = RebindButton(settingsCard, "SoundEnabled", ToggleSfx);
        // V46: demo invincibility switch.
        Transform demo = settingsCard.Find("DemoMode");
        demoToggle = demo == null
            ? MenuButton("DemoMode", settingsCard, "✦", "DEMO BẤT TỬ: TẮT", new Vector2(-12f, -196f), new Vector2(515f, 54f), ToggleDemo, 21)
            : RebindButton(settingsCard, "DemoMode", ToggleDemo);
        Transform settingsHint = settingsCard.Find("SettingsHint");
        if (settingsHint != null)
        {
            Text hintText = settingsHint.GetComponent<Text>();
            hintText.text = "Tự lưu trên thiết bị này  •  F9: bật/tắt Demo bất tử khi đang chơi";
            hintText.fontSize = 16;
            Place(hintText.rectTransform, Anchor.Middle, new Vector2(0f, -246f), new Vector2(720f, 28f));
        }
        musicSlider = settingsCard.Find("MusicVolume").GetComponent<Slider>();
        sfxSlider = settingsCard.Find("SoundVolume").GetComponent<Slider>();
        StyleSlider(musicSlider);
        StyleSlider(sfxSlider);
        musicSlider.onValueChanged.AddListener(value => AudioManager.Instance?.SetMusicVolume(value));
        sfxSlider.onValueChanged.AddListener(value => AudioManager.Instance?.SetSfxVolume(value));
        Transform achievementsCard = achievementsModal.transform.Find("EditablePanel");
        achievementHighlight = achievementsCard.Find("Highlight").GetComponent<Text>();
        if (achievementsCard.Find("ViewHistory") == null)
            MenuButton("ViewHistory", achievementsCard, "≡", "LỊCH SỬ", new Vector2(0f,-204f),
                new Vector2(262f,51f), OpenHistory, 18);
        else RebindButton(achievementsCard, "ViewHistory", OpenHistory);
        Transform existingLeaderboard = root.Find("LeaderboardModal");
        if (existingLeaderboard == null) leaderboardModal = BuildLeaderboard();
        else
        {
            leaderboardModal = existingLeaderboard.gameObject;
            RebindModalClose(leaderboardModal);
        }
        leaderboardModal.SetActive(false);
        AddLeaderboardButton(achievementsCard);
        Transform historyCard = historyModal.transform.Find("EditablePanel");
        historyText = historyCard.Find("HistoryList").GetComponent<Text>();
        Place(historyText.rectTransform, Anchor.Middle, new Vector2(0f, -52f), new Vector2(715f, 282f));
        historyText.fontSize = 17;
        historyText.lineSpacing = 1.10f;
        historyPageText = historyCard.Find("HistoryPage").GetComponent<Text>();
        RebindButton(historyCard, "HistoryPrev", () => ChangeHistoryPage(-1));
        RebindButton(historyCard, "HistoryNext", () => ChangeHistoryPage(1));
        Transform filter = historyCard.Find("HistoryFilter");
        if (filter == null)
        {
            MenuButton("HistoryFilter", historyCard, "⌕", "LỌC NGƯỜI CHƠI",
                new Vector2(0f, 149f), new Vector2(362f, 46f), ChangeHistoryFilter, 16);
        }
        else RebindButton(historyCard, "HistoryFilter", ChangeHistoryFilter);
        Transform filterInfo = historyCard.Find("HistoryFilterInfo");
        if (filterInfo == null)
        {
            Text view = Label("HistoryFilterInfo", historyCard, "", 18, cyan, TextAnchor.MiddleCenter);
            Place(view.rectTransform, Anchor.Middle, new Vector2(0f, 108f), new Vector2(730f, 34f));
            historyFilterText = view;
        }
        else historyFilterText = filterInfo.GetComponent<Text>();
        Transform exitCard = exitModal.transform.Find("EditablePanel");
        RebindButton(exitCard, "Cancel", CloseModal);
        RebindButton(exitCard, "Quit", QuitApplication);
        helpModal.SetActive(false);
        settingsModal.SetActive(false);
        achievementsModal.SetActive(false);
        historyModal.SetActive(false);
        playerNameModal.SetActive(false);
        exitModal.SetActive(false);
    }

    private Button RebindButton(Transform parent, string name, System.Action handler)
    {
        Button button = parent.Find(name).GetComponent<Button>();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => { AudioManager.Instance?.PlayUI(); handler?.Invoke(); });
        return button;
    }
    private void RebindModalClose(GameObject modal)
    {
        FixCompactCloseButton(RebindButton(modal.transform.Find("EditablePanel"), "Close", CloseModal));
    }

    // V26 allocated only 28 px to the word "ĐÓNG" on a 133 px button.
    // Re-layout both newly built and baked UI: remove the glyph, center the label.
    private static void FixCompactCloseButton(Button button)
    {
        if (button == null) return;
        Transform icon = button.transform.Find("Icon");
        if (icon != null) icon.gameObject.SetActive(false);
        Transform label = button.transform.Find("Label");
        if (label == null) return;
        Text text = label.GetComponent<Text>();
        RectTransform r = label.GetComponent<RectTransform>();
        if (text == null || r == null) return;
        text.text = "ĐÓNG";
        text.fontSize = 18;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        r.anchorMin = r.anchorMax = new Vector2(.5f, .5f);
        r.pivot = new Vector2(.5f, .5f);
        r.anchoredPosition = Vector2.zero;
        r.sizeDelta = new Vector2(117f, 43f);
    }

    private void Start()
    {
        if (AudioManager.Instance == null)
            new GameObject("AudioManager").AddComponent<AudioManager>();
        AudioManager.Instance?.ClearTemporaryMute();
        RefreshSettings();
        // Apply current help and sizing to both authored and runtime-created menus.
        Transform helpCard = helpModal.transform.Find("EditablePanel");
        if (helpCard != null) DecorateHelp(helpCard);
        DecorateAchievementCards();
        CanvasScaler scaler = canvas != null ? canvas.GetComponent<CanvasScaler>() : null;
        if (scaler != null) scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        SelectAfterFrame(playButton);
    }

    private void Update()
    {
        animationTime += Time.unscaledDeltaTime;
        if (hero != null)
            hero.anchoredPosition = heroPosition + new Vector2(0f, Mathf.Sin(animationTime * 1.3f) * 3f);
        if (glow != null)
            glow.localScale = Vector3.one * (1f + Mathf.Sin(animationTime * 1.9f) * .025f);

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            if (activeModal != null) CloseModal();
            else OpenExit();
        }
    }

    // An Overlay Canvas is not a Camera. Without a camera Unity draws the
    // large "Display 1 / No cameras rendering" diagnostic over every modal.
    private static void EnsureMenuCamera()
    {
        Camera ready = null;
        foreach (Camera cam in FindObjectsByType<Camera>())
            if (cam.isActiveAndEnabled && cam.targetDisplay == 0) { ready = cam; break; }
        if (ready == null)
        {
            GameObject go = new GameObject("MainMenuCamera");
            go.tag = "MainCamera";
            go.transform.position = new Vector3(0f, 0f, -10f);
            ready = go.AddComponent<Camera>();
            ready.orthographic = true;
            ready.orthographicSize = 5f;
            ready.clearFlags = CameraClearFlags.SolidColor;
            ready.backgroundColor = new Color(.025f, .08f, .13f, 1f);
            ready.cullingMask = 0; // all menu art is inside the Overlay Canvas
            ready.targetDisplay = 0;
        }
        if (FindAnyObjectByType<AudioListener>() == null)
            ready.gameObject.AddComponent<AudioListener>();
    }

    private void MakeEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null) return;
        GameObject go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        go.GetComponent<EventSystem>().sendNavigationEvents = true;
    }

    private void BuildUI()
    {
        GameObject root = new GameObject("MainMenuCanvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.transform.SetParent(transform, false);
        canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        canvasRect = root.GetComponent<RectTransform>();
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = referenceResolution;
        scaler.matchWidthOrHeight = .5f;

        Image background = CreateUIImage("HarborBackground", canvasRect, "HarborBackdrop", Color.white);
        Stretch(background.rectTransform);
        background.raycastTarget = false;
        background.preserveAspect = false;

        Image shade = CreateUIImage("SoftTint", canvasRect, null, new Color(.025f, .075f, .11f, .21f));
        Stretch(shade.rectTransform);
        shade.raycastTarget = false;

        Image treasure = CreateUIImage("TreasureDecor", canvasRect, "TreasureGold", Color.white);
        Place(treasure.rectTransform, Anchor.Middle, new Vector2(500f, -279f), new Vector2(165f, 112f));
        treasure.raycastTarget = false;
        treasure.preserveAspect = true;

        Image circleGlow = CreateUIImage("HeroGlow", canvasRect, "SeaGlow", new Color(.7f, 1f, 1f, .8f));
        Place(circleGlow.rectTransform, Anchor.Middle, new Vector2(-371f, -179f), new Vector2(470f, 370f));
        circleGlow.raycastTarget = false;
        glow = circleGlow.rectTransform;

        Image cat = CreateUIImage("PirateCatHero", canvasRect, "PirateCatHero", Color.white);
        Place(cat.rectTransform, Anchor.Middle, heroPosition, new Vector2(303f, 307f));
        cat.preserveAspect = true;
        cat.raycastTarget = false;
        hero = cat.rectTransform;

        Image logo = CreateUIImage("LogoWoodPlaque", canvasRect, "WoodButton", Color.white);
        logo.type = Image.Type.Sliced;
        Place(logo.rectTransform, Anchor.Middle, logoPosition, new Vector2(814f, 137f));
        logo.raycastTarget = false;
        Text title = Label("MathRunnerTitle", logo.transform, "MATHRUNNER", 67, gold, TextAnchor.MiddleCenter);
        Place(title.rectTransform, Anchor.Middle, new Vector2(0f, 22f), new Vector2(770f, 84f));
        Outline(title, ink, new Vector2(2f, -3f));
        Text subtitle = Label("Subtitle", logo.transform, "HÀNH TRÌNH TRI THỨC", 27, cream, TextAnchor.MiddleCenter);
        Place(subtitle.rectTransform, Anchor.Middle, new Vector2(0f, -37f), new Vector2(760f, 40f));
        Outline(subtitle, ink, new Vector2(1f, -1f));

        Image menuBackdrop = CreateUIImage("MenuWoodFrame", canvasRect, "MenuPanel", new Color(1f, 1f, 1f, .94f));
        menuBackdrop.type = Image.Type.Sliced;
        Place(menuBackdrop.rectTransform, Anchor.Middle, menuPosition, new Vector2(450f, 490f));
        menuBackdrop.raycastTarget = false;
        string[] captions = {"BẮT ĐẦU", "HƯỚNG DẪN", "CÀI ĐẶT", "THÀNH TÍCH", "THOÁT"};
        string[] symbols = {"▶", "?", "⚙", "★", "×"};
        System.Action[] actions = { OpenPlayerName, OpenHelp, OpenSettings, OpenAchievements, OpenExit };
        for (int i = 0; i < captions.Length; i++)
        {
            Button btn = MenuButton("Button_" + (i + 1), canvasRect, symbols[i], captions[i],
                menuPosition + new Vector2(0f, 163f - i * 87f), new Vector2(390f, 75f), actions[i]);
            if (i == 0) playButton = btn;
        }

        Text slogan = Label("Slogan", canvasRect, "KHÁM PHÁ  •  THU THẬP  •  CHINH PHỤC TRI THỨC", 19, cream,
            TextAnchor.MiddleCenter);
        Place(slogan.rectTransform, Anchor.Middle, new Vector2(0f, -328f), new Vector2(945f, 34f));
        Outline(slogan, ink, new Vector2(1f, -1f));

        helpModal = BuildHelp();
        settingsModal = BuildSettings();
        achievementsModal = BuildAchievements();
        historyModal = BuildHistory();
        leaderboardModal = BuildLeaderboard();
        AddLeaderboardButton(achievementsModal.transform.Find("EditablePanel"));
        playerNameModal = BuildPlayerName();
        exitModal = BuildExit();
    }

    private GameObject CreateModal(string name, string heading, out Transform card)
    {
        GameObject layer = new GameObject(name, typeof(RectTransform), typeof(Image));
        layer.transform.SetParent(canvasRect, false);
        RectTransform layerRect = layer.GetComponent<RectTransform>();
        Stretch(layerRect);
        layer.GetComponent<Image>().color = new Color(.01f, .02f, .06f, .80f);

        Image panel = CreateUIImage("EditablePanel", layer.transform, "MenuPanel", Color.white);
        panel.type = Image.Type.Sliced;
        Place(panel.rectTransform, Anchor.Middle, Vector2.zero, new Vector2(830f, 550f));
        card = panel.transform;
        Text headingText = Label("Heading", card, heading, 34, gold, TextAnchor.MiddleCenter);
        Place(headingText.rectTransform, Anchor.Middle, new Vector2(-67f, 210f), new Vector2(590f, 60f));
        Outline(headingText, ink, new Vector2(1f, -2f));
        MenuButton("Close", card, "×", "ĐÓNG", new Vector2(304f, 206f), new Vector2(133f, 47f), CloseModal, 18);
        layer.SetActive(false);
        return layer;
    }

    private static Image InnerPanel(string name, Transform parent, Vector2 at, Vector2 size)
    {
        GameObject backdrop = new GameObject(name, typeof(RectTransform), typeof(Image));
        backdrop.transform.SetParent(parent, false);
        RectTransform rect = backdrop.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = at;
        Image image = backdrop.GetComponent<Image>();
        image.color = new Color(.018f, .075f, .12f, .93f);
        image.raycastTarget = false;
        // Text and buttons are drawn later above this opaque reading surface.
        return image;
    }

    private GameObject BuildPlayerName()
    {
        Transform card;
        GameObject layer = CreateModal("PlayerNameModal", "ĐĂNG NHẬP HẢI TRÌNH", out card);
        InnerPanel("NameReadableBackground", card, new Vector2(0f, -19f), new Vector2(740f, 352f));
        Text prompt = Label("NamePrompt", card,
            "Mỗi tên là một hồ sơ riêng trên máy này.\nTên mới bắt đầu với 0 vàng và chưa mua vật phẩm.",
            22, cream, TextAnchor.MiddleCenter);
        Place(prompt.rectTransform, Anchor.Middle, new Vector2(0f, 111f), new Vector2(685f, 100f));
        GameObject input = new GameObject("PlayerNameInput", typeof(RectTransform),
            typeof(Image), typeof(InputField));
        input.transform.SetParent(card, false);
        RectTransform r = input.GetComponent<RectTransform>();
        Place(r, Anchor.Middle, new Vector2(0f, 0f), new Vector2(620f, 65f));
        input.GetComponent<Image>().color = new Color(.93f, .98f, 1f, 1f);
        Text value = Label("Text", input.transform, "", 28, ink, TextAnchor.MiddleLeft);
        value.fontStyle = FontStyle.Normal;
        Place(value.rectTransform, Anchor.Middle, Vector2.zero, new Vector2(554f, 54f));
        Text place = Label("Placeholder", input.transform, "Ví dụ: Phát, Oanh, Nhi...", 24,
            new Color(.34f, .45f, .53f, 1f), TextAnchor.MiddleLeft);
        Place(place.rectTransform, Anchor.Middle, Vector2.zero, new Vector2(554f, 54f));
        playerNameInput = input.GetComponent<InputField>();
        playerNameInput.textComponent = value;
        playerNameInput.placeholder = place;
        playerNameInput.characterLimit = 20;
        playerNameInput.contentType = InputField.ContentType.Standard;
        playerNameError = Label("PlayerNameError", card, "", 18,
            new Color(1f, .65f, .48f, 1f), TextAnchor.MiddleCenter);
        Place(playerNameError.rectTransform, Anchor.Middle, new Vector2(0f, -63f), new Vector2(670f, 35f));
        MenuButton("PlayerNameContinue", card, "▶", "ĐĂNG NHẬP & CHƠI",
            new Vector2(0f, -148f), new Vector2(340f, 67f), ConfirmPlayerName, 24);
        return layer;
    }

    private void OpenPlayerName()
    {
        playerNameInput.text = MathRunnerPlayerProfile.CurrentPlayerName;
        playerNameError.text = "";
        OpenModal(playerNameModal);
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(playerNameInput.gameObject);
            playerNameInput.ActivateInputField();
        }
    }

    private void ConfirmPlayerName()
    {
        string name = playerNameInput != null ? playerNameInput.text.Trim() : "";
        if (!MathRunnerPlayerProfile.SelectPlayerName(name))
        {
            playerNameError.text = "Vui lòng nhập tên từ 1 đến 20 ký tự.";
            if (playerNameInput != null) playerNameInput.ActivateInputField();
            return;
        }
        CloseModal();
        StartJourney();
    }

    private const string HelpText =
        "← / → hoặc A / D: Di chuyển   •   SPACE / W / ↑: Nhảy\n" +
        "Q / J: Chém   •   E / F: Tương tác   •   B: Cửa hàng   •   R: Uống máu\n" +
        "Phím 1–4 / chuột: Chọn đáp án (12–18 giây)   •   ESC: Tạm dừng\n" +
        "Mỗi map: đủ 20 xu + 3 trạm toán để mở rương. Map 3: thêm hạ boss.\n" +
        "Bình máu: tối đa 2 bình mỗi map; shop khóa khi đang đánh boss.\n" +
        "Cả hành trình có 3 mạng; mỗi mạng có 3 tim (giáp: 4).\n" +
        "Sai toán hoặc rơi: mất 1 tim. Hết tim: mất 1 mạng.\n" +
        "Hết tim: chơi lại map đó. Hết mạng: quay về Map 1.\n" +
        "Hoàn thành map mới lưu vàng và đồ; bỏ lượt sẽ hoàn tác.\n" +
        "Kiếm: sát thương 5. Khiên: đỡ 3 đòn, giá 90 vàng.\n" +
        "Toán thưởng 40/70/110 vàng. Sai có lời giải.";

    private GameObject BuildHelp()
    {
        Transform card;
        GameObject layer = CreateModal("HelpModal", "HƯỚNG DẪN CHƠI", out card);
        DecorateHelp(card);
        return layer;
    }

    // ---------------------------------------------------------------------
    // V45: picture-based layouts for the Help and Achievement dialogs.
    // Everything lives under one container so older/baked layouts can be
    // hidden and the new one is built exactly once.
    // ---------------------------------------------------------------------
    private const string HelpLayoutName = "HelpLayoutV45";
    private const string AchievementLayoutName = "AchievementLayoutV45";
    private static readonly Color TileColor = new Color(.045f, .14f, .20f, 1f);
    private static readonly Color KeyColor = new Color(.12f, .24f, .29f, 1f);
    private static readonly Color DividerColor = new Color(.72f, .49f, .19f, .7f);
    private static readonly Color SoftCream = new Color(.86f, .90f, .88f, 1f);

    // Shop atlas order: 0 sword, 1 armor, 2 potion, 3 wind boots, 4 spring boots, 5 shop stall.
    // Index 6 draws the procedural shield.
    private const int ArtSword = 0, ArtArmor = 1, ArtPotion = 2, ArtBoots = 3, ArtSpring = 4, ArtShop = 5, ArtShield = 6;

    private void DecorateHelp(Transform card)
    {
        if (card.Find(HelpLayoutName) != null) return;
        HideChildren(card, "GuideContents", "GuideReadableBackground", "HelpControls", "HelpGoal", "HelpSurvival", "HelpSaveNote");
        Transform root = LayoutRoot(card, HelpLayoutName);

        // 01 – controls: one row per key, keycap + action + picture.
        Transform controls = Section(root, "HelpControls", "01  ĐIỀU KHIỂN", "UI/Book", new Vector2(-187f, -24f), new Vector2(358f, 358f));
        string[] keys = { "A D / ← →", "SPACE / W / ↑", "Q / J", "E / F", "B", "R", "1–4 / Chuột", "ESC" };
        string[] actions = { "Di chuyển", "Nhảy", "Chém", "Tương tác", "Cửa hàng", "Uống bình máu", "Chọn đáp án", "Tạm dừng" };
        int[] items = { ArtBoots, ArtSpring, ArtSword, -1, ArtShop, ArtPotion, -1, -1 };
        string[] symbols = { null, null, null, "UI/Star", null, null, "UI/Book", "UI/Clock" };
        for (int i = 0; i < keys.Length; i++)
        {
            float y = 106f - i * 37f;
            Transform row = Panel(controls, "Row" + i, new Vector2(0f, y), new Vector2(330f, 33f),
                i % 2 == 0 ? new Color(.05f, .13f, .18f, 1f) : new Color(.03f, .10f, .15f, 1f));
            Panel(row, "Keycap", new Vector2(-90f, 0f), new Vector2(138f, 27f), KeyColor);
            Txt(row, "Key", keys[i], 14, gold, TextAnchor.MiddleCenter, new Vector2(-90f, 0f), new Vector2(138f, 27f));
            Txt(row, "Action", actions[i], 15, cream, TextAnchor.MiddleLeft, new Vector2(52f, 0f), new Vector2(170f, 30f));
            if (items[i] >= 0) Item(row, items[i], new Vector2(145f, 0f), 28f);
            else Art(row, symbols[i], new Vector2(145f, 0f), new Vector2(24f, 24f));
        }

        // 02 – goal as a picture formula: coins + quiz stations -> treasure.
        Transform goal = Section(root, "HelpGoal", "02  MỤC TIÊU", "UI/Coin", new Vector2(187f, 80f), new Vector2(358f, 150f));
        Art(goal, "UI/Coin", new Vector2(-150f, 7f), new Vector2(30f, 30f));
        Txt(goal, "Coins", "20 xu", 15, gold, TextAnchor.MiddleLeft, new Vector2(-104f, 7f), new Vector2(60f, 30f));
        Txt(goal, "Plus", "+", 20, cream, TextAnchor.MiddleCenter, new Vector2(-66f, 7f), new Vector2(20f, 30f));
        Art(goal, "UI/Book", new Vector2(-38f, 7f), new Vector2(30f, 30f));
        Txt(goal, "Stations", "3 trạm", 15, gold, TextAnchor.MiddleLeft, new Vector2(10f, 7f), new Vector2(66f, 30f));
        Txt(goal, "Arrow", "→", 20, cream, TextAnchor.MiddleCenter, new Vector2(56f, 7f), new Vector2(24f, 30f));
        Art(goal, "Menu/TreasureGold", new Vector2(112f, 9f), new Vector2(78f, 46f));
        Txt(goal, "Boss", "Map 3: hạ thêm Thuyền Trưởng Ma", 13, cyan, TextAnchor.MiddleCenter, new Vector2(0f, -20f), new Vector2(330f, 22f));
        Art(goal, "UI/Clock", new Vector2(-150f, -42f), new Vector2(20f, 20f));
        Txt(goal, "Time", "<color=#FFC65A>12–18 giây</color> mỗi câu • sai có lời giải", 13, SoftCream, TextAnchor.MiddleLeft,
            new Vector2(18f, -42f), new Vector2(300f, 22f), true);
        Art(goal, "UI/Star", new Vector2(-150f, -63f), new Vector2(20f, 20f));
        Txt(goal, "Reward", "Thưởng toán: <color=#FFC65A>40 / 70 / 110 vàng</color>", 13, SoftCream, TextAnchor.MiddleLeft,
            new Vector2(18f, -63f), new Vector2(300f, 22f), true);

        // 03 – survival: hearts row, rules, and an equipment strip with pictures.
        Transform survival = Section(root, "HelpSurvival", "03  SINH TỒN & TRANG BỊ", "UI/Heart", new Vector2(187f, -106f), new Vector2(358f, 194f));
        for (int i = 0; i < 3; i++) Art(survival, "UI/Heart", new Vector2(-152f + i * 22f, 30f), new Vector2(22f, 22f));
        Txt(survival, "Lives", "<color=#FFC65A>3 mạng</color> • 3 tim/mạng (giáp: 4)", 14, cream, TextAnchor.MiddleLeft,
            new Vector2(37f, 30f), new Vector2(250f, 24f), true);
        Txt(survival, "Damage", "Sai toán / rơi vực: <color=#FF8A7A>−1 tim</color>", 13, SoftCream, TextAnchor.MiddleLeft,
            new Vector2(0f, 6f), new Vector2(326f, 22f), true);
        Txt(survival, "Restart", "Hết tim: chơi lại map • Hết mạng: về Map 1", 13, SoftCream, TextAnchor.MiddleLeft,
            new Vector2(0f, -14f), new Vector2(326f, 22f));
        int[] gear = { ArtSword, ArtArmor, ArtPotion, ArtShield, ArtShop };
        string[] gearText = { "ĐÁNH 5", "+1 TIM", "R: +1 TIM", "ĐỠ 3 ĐÒN", "B: SHOP" };
        for (int i = 0; i < gear.Length; i++)
        {
            Transform tile = Panel(survival, "Gear" + i, new Vector2(-132f + i * 66f, -62f), new Vector2(62f, 58f), TileColor);
            Item(tile, gear[i], new Vector2(0f, 8f), 32f);
            Txt(tile, "Caption", gearText[i], 10, gold, TextAnchor.MiddleCenter, new Vector2(0f, -19f), new Vector2(62f, 16f));
        }

        Txt(root, "HelpSaveNote", "Shop khóa khi đánh boss  •  Vàng & đồ chỉ lưu khi hoàn thành map  •  Bỏ lượt sẽ hoàn tác",
            14, gold, TextAnchor.MiddleCenter, new Vector2(0f, -225f), new Vector2(760f, 28f));
    }

    private void DecorateAchievementCards()
    {
        Transform card = achievementsModal.transform.Find("EditablePanel");
        if (card == null || card.Find(AchievementLayoutName) != null) return;
        HideChildren(card, "SavedStatistics", "AchievementReadableBackground", "StatGrid", "StatsPlayer", "StatsGear", "StatsArmor",
            "ItemIllustration");
        for (int i = 0; i < 9; i++) HideChildren(card, "Stat" + i);
        Transform root = LayoutRoot(card, AchievementLayoutName);

        // Profile banner: cat portrait, player name, and the three map crowns.
        Transform banner = Panel(root, "ProfileBanner", new Vector2(0f, 136f), new Vector2(744f, 64f), TileColor);
        Art(banner, "Menu/PirateCatHero", new Vector2(-336f, 0f), new Vector2(58f, 58f));
        Txt(banner, "Caption", "HỒ SƠ THUYỀN TRƯỞNG", 12, SoftCream, TextAnchor.MiddleLeft, new Vector2(-170f, 13f), new Vector2(260f, 20f));
        Txt(banner, "PlayerName", "", 22, cyan, TextAnchor.MiddleLeft, new Vector2(-170f, -10f), new Vector2(260f, 30f));
        Txt(banner, "MapCount", "", 14, gold, TextAnchor.MiddleCenter, new Vector2(118f, 0f), new Vector2(90f, 44f)).horizontalOverflow =
            HorizontalWrapMode.Wrap;
        for (int i = 0; i < 3; i++)
        {
            Transform badge = Panel(banner, "Map" + (i + 1), new Vector2(208f + i * 60f, 0f), new Vector2(52f, 52f), new Color(.03f, .09f, .13f, 1f));
            Art(badge, "Menu/TreasureCrown", new Vector2(0f, 7f), new Vector2(38f, 26f));
            Txt(badge, "Label", "MAP " + (i + 1), 10, cream, TextAnchor.MiddleCenter, new Vector2(0f, -16f), new Vector2(52f, 14f));
        }

        // 4 x 2 stat tiles, each with its own picture.
        string[] labels = { "TỔNG ĐIỂM", "ĐIỂM MAP CAO NHẤT", "CÂU TOÁN ĐÚNG", "LƯỢT HOÀN THÀNH",
            "TỔNG XU", "VÀNG ĐANG CÓ", "QUÁI ĐÃ HẠ", "LƯỢT CHÉM TRÚNG" };
        string[] art = { "UI/Star", "Menu/TreasureCrown", "UI/Book", "UI/Clock", "UI/Coin", "Menu/TreasureGold", null, "UI/BossSlash" };
        for (int i = 0; i < labels.Length; i++)
        {
            Vector2 at = new Vector2(-279f + i % 4 * 186f, 62f - i / 4 * 74f);
            Transform tile = Panel(root, "Stat" + i, at, new Vector2(176f, 66f), TileColor);
            if (art[i] == null) Item(tile, ArtSword, new Vector2(-60f, 0f), 40f);
            else Art(tile, art[i], new Vector2(-60f, 0f), new Vector2(40f, 40f));
            Txt(tile, "Caption", labels[i], 11, SoftCream, TextAnchor.MiddleLeft, new Vector2(26f, 15f), new Vector2(118f, 18f));
            Txt(tile, "Value", "0", 24, gold, TextAnchor.MiddleLeft, new Vector2(26f, -9f), new Vector2(118f, 32f));
        }

        // Equipment strip: owned gear is bright, missing gear is faded.
        Transform strip = Panel(root, "GearStrip", new Vector2(0f, -100f), new Vector2(744f, 70f), new Color(.03f, .10f, .15f, 1f));
        Txt(strip, "Title", "TRANG BỊ", 15, gold, TextAnchor.MiddleCenter, new Vector2(-318f, 0f), new Vector2(96f, 30f));
        int[] gear = { ArtSword, ArtArmor, ArtPotion, ArtBoots, ArtSpring, ArtShield };
        for (int i = 0; i < gear.Length; i++)
        {
            Transform slot = Panel(strip, "Gear" + i, new Vector2(-200f + i * 104f, 0f), new Vector2(92f, 58f), TileColor);
            GameObject holder = new GameObject("Art", typeof(RectTransform), typeof(CanvasGroup));
            holder.transform.SetParent(slot, false);
            Place(holder.GetComponent<RectTransform>(), Anchor.Middle, Vector2.zero, new Vector2(92f, 58f));
            Item(holder.transform, gear[i], new Vector2(-22f, 0f), 42f);
            Txt(slot, "Status", "", 14, cream, TextAnchor.MiddleCenter, new Vector2(24f, 0f), new Vector2(46f, 30f));
        }

        achievementHighlight.fontSize = 18;
        achievementHighlight.horizontalOverflow = HorizontalWrapMode.Overflow;
        Place(achievementHighlight.rectTransform, Anchor.Middle, new Vector2(0f, -158f), new Vector2(710f, 30f));
    }

    private void RefreshAchievementLayout()
    {
        Transform root = achievementsModal.transform.Find("EditablePanel/" + AchievementLayoutName);
        if (root == null) return;
        string player = MathRunnerPlayerProfile.CurrentPlayerName;
        root.Find("ProfileBanner/PlayerName").GetComponent<Text>().text = string.IsNullOrEmpty(player) ? "CHƯA NHẬP TÊN" : player;
        int maps = MathRunnerAchievementStore.DistinctMapsCompleted;
        root.Find("ProfileBanner/MapCount").GetComponent<Text>().text = "BẢN ĐỒ\n" + maps + " / 3";
        for (int i = 1; i <= 3; i++)
        {
            bool done = MathRunnerAchievementStore.HasCompletedMap(i);
            Transform badge = root.Find("ProfileBanner/Map" + i);
            badge.GetComponent<Image>().color = done ? new Color(.32f, .22f, .06f, 1f) : new Color(.03f, .09f, .13f, 1f);
            badge.Find("Art_Menu_TreasureCrown").GetComponent<Image>().color = done ? Color.white : new Color(1f, 1f, 1f, .18f);
            badge.Find("Label").GetComponent<Text>().color = done ? gold : new Color(.6f, .66f, .66f, 1f);
        }

        string[] values = {
            MathRunnerAchievementStore.TotalScore.ToString(), MathRunnerAchievementStore.BestMapScore.ToString(),
            MathRunnerAchievementStore.CorrectAnswers.ToString(), MathRunnerAchievementStore.CompletedRuns.ToString(),
            MathRunnerAchievementStore.TotalCoins.ToString(), MathRunnerPlayerProfile.Gold.ToString(),
            MathRunnerPlayerProfile.TotalEnemiesDefeated.ToString(), MathRunnerPlayerProfile.TotalSwordHits.ToString() };
        for (int i = 0; i < values.Length; i++) root.Find("Stat" + i + "/Value").GetComponent<Text>().text = values[i];

        int maxLevel = MathRunnerPlayerProfile.MaxMobilityLevel;
        bool[] owned = { MathRunnerPlayerProfile.SwordOwned, MathRunnerPlayerProfile.ArmorOwned,
            MathRunnerPlayerProfile.PotionStock > 0, MathRunnerPlayerProfile.SpeedLevel > 0,
            MathRunnerPlayerProfile.JumpLevel > 0, MathRunnerPlayerProfile.ShieldCharges > 0 };
        string[] status = { owned[0] ? "CÓ" : "—", owned[1] ? "CÓ" : "—",
            "x" + MathRunnerPlayerProfile.PotionStock, MathRunnerPlayerProfile.SpeedLevel + "/" + maxLevel,
            MathRunnerPlayerProfile.JumpLevel + "/" + maxLevel, "x" + MathRunnerPlayerProfile.ShieldCharges };
        for (int i = 0; i < owned.Length; i++)
        {
            Transform slot = root.Find("GearStrip/Gear" + i);
            slot.Find("Art").GetComponent<CanvasGroup>().alpha = owned[i] ? 1f : .28f;
            Text text = slot.Find("Status").GetComponent<Text>();
            text.text = status[i];
            text.color = owned[i] ? gold : new Color(.55f, .6f, .6f, 1f);
        }
    }

    // ---- small layout helpers ------------------------------------------------
    private static Transform LayoutRoot(Transform card, string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(card, false);
        Place(go.GetComponent<RectTransform>(), Anchor.Middle, Vector2.zero, new Vector2(830f, 550f));
        return go.transform;
    }

    private static void HideChildren(Transform card, params string[] names)
    {
        foreach (Transform child in card)
            if (System.Array.IndexOf(names, child.name) >= 0) child.gameObject.SetActive(false);
    }

    private static Transform Panel(Transform parent, string name, Vector2 at, Vector2 size, Color color)
    {
        Image image = InnerPanel(name, parent, at, size);
        image.color = color;
        return image.transform;
    }

    private Transform Section(Transform parent, string name, string title, string icon, Vector2 at, Vector2 size)
    {
        Transform section = InnerPanel(name, parent, at, size).transform;
        float top = size.y / 2f;
        Art(section, icon, new Vector2(-size.x / 2f + 30f, top - 24f), new Vector2(26f, 26f));
        Txt(section, "Title", title, 17, gold, TextAnchor.MiddleLeft, new Vector2(22f, top - 24f), new Vector2(size.x - 76f, 30f));
        Panel(section, "Divider", new Vector2(0f, top - 45f), new Vector2(size.x - 32f, 2f), DividerColor);
        return section;
    }

    private Text Txt(Transform parent, string name, string content, int size, Color color, TextAnchor align,
        Vector2 at, Vector2 box, bool rich = false)
    {
        Text text = Label(name, parent, content, size, color, align);
        text.supportRichText = rich;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        Place(text.rectTransform, Anchor.Middle, at, box);
        return text;
    }

    // Some decorative textures keep their picture in one corner with a lot of
    // transparent padding; crop them (pixel rect, bottom-left origin) so they
    // fill the icon box like the other pictures.
    private static readonly System.Collections.Generic.Dictionary<string, Rect> ArtCrops =
        new System.Collections.Generic.Dictionary<string, Rect>
        {
            { "Menu/TreasureGold", new Rect(12f, 126f, 160f, 89f) },
            { "Menu/TreasureCrown", new Rect(6f, 106f, 133f, 91f) },
            { "UI/BossSlash", new Rect(130f, 10f, 106f, 236f) },
        };
    private static readonly System.Collections.Generic.Dictionary<string, Sprite> CroppedArt =
        new System.Collections.Generic.Dictionary<string, Sprite>();

    private static Sprite LoadArt(string resource)
    {
        Sprite sprite = Resources.Load<Sprite>("MathRunner" + resource);
        Rect crop;
        if (sprite == null || !ArtCrops.TryGetValue(resource, out crop)) return sprite;
        Sprite cropped;
        if (CroppedArt.TryGetValue(resource, out cropped) && cropped != null) return cropped;
        Texture2D texture = sprite.texture;
        if (crop.xMax > texture.width || crop.yMax > texture.height) return sprite;
        cropped = Sprite.Create(texture, crop, new Vector2(.5f, .5f), sprite.pixelsPerUnit);
        cropped.name = sprite.name + "_Cropped";
        cropped.hideFlags = HideFlags.DontSave;
        CroppedArt[resource] = cropped;
        return cropped;
    }

    // resource is "UI/<name>" (Resources/MathRunnerUI) or "Menu/<name>" (Resources/MathRunnerMenu).
    private Image Art(Transform parent, string resource, Vector2 at, Vector2 size)
    {
        Image icon = CreateUIImage("Art_" + resource.Replace('/', '_'), parent, null, Color.white);
        icon.sprite = LoadArt(resource);
        icon.enabled = icon.sprite != null;
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        Place(icon.rectTransform, Anchor.Middle, at, size);
        return icon;
    }

    private static void Item(Transform parent, int index, Vector2 at, float size)
    {
        if (index != ArtShield)
        {
            ShopItemArt.Add(parent, index, new Vector2(size, size), at);
            return;
        }
        GameObject badge = new GameObject("ShieldIllustration", typeof(RectTransform), typeof(CanvasRenderer), typeof(ShieldBadge));
        badge.transform.SetParent(parent, false);
        badge.GetComponent<ShieldBadge>().raycastTarget = false;
        Place(badge.GetComponent<RectTransform>(), Anchor.Middle, at, new Vector2(size * .85f, size));
    }

    private GameObject BuildSettings()
    {
        Transform card;
        GameObject layer = CreateModal("SettingsModal", "CÀI ĐẶT ÂM THANH", out card);
        musicToggle = MenuButton("MusicEnabled", card, "♫", "NHẠC NỀN: BẬT",
            new Vector2(-12f, 115f), new Vector2(515f, 65f), ToggleMusic, 24);
        musicSlider = CreateSlider("MusicVolume", card, new Vector2(0f, 40f), value =>
        {
            if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(value);
        });
        sfxToggle = MenuButton("SoundEnabled", card, "♪", "HIỆU ỨNG: BẬT",
            new Vector2(-12f, -50f), new Vector2(515f, 65f), ToggleSfx, 24);
        sfxSlider = CreateSlider("SoundVolume", card, new Vector2(0f, -130f), value =>
        {
            if (AudioManager.Instance != null) AudioManager.Instance.SetSfxVolume(value);
        });
        Text hint = Label("SettingsHint", card, "Mọi thay đổi được lưu tự động trên thiết bị này.", 20, cream, TextAnchor.MiddleCenter);
        Place(hint.rectTransform, Anchor.Middle, new Vector2(0f, -202f), new Vector2(700f, 38f));
        return layer;
    }

    private GameObject BuildAchievements()
    {
        Transform card;
        GameObject layer = CreateModal("AchievementModal", "THÀNH TÍCH HẢI TẶC", out card);
        achievementHighlight = Label("Highlight", card, "", 23, gold, TextAnchor.MiddleCenter);
        Place(achievementHighlight.rectTransform, Anchor.Middle, new Vector2(0f, -155f), new Vector2(680f, 44f));
        MenuButton("ViewHistory", card, "≡", "XEM LỊCH SỬ", new Vector2(0f,-211f),
            new Vector2(280f,54f), OpenHistory, 19);
        return layer;
    }

    private GameObject BuildHistory()
    {
        Transform card;
        GameObject layer = CreateModal("HistoryModal", "LỊCH SỬ NGƯỜI CHƠI", out card);
        InnerPanel("HistoryReadableBackground", card, new Vector2(0f, -27f), new Vector2(746f, 375f));
        MenuButton("HistoryFilter", card, "⌕", "LỌC NGƯỜI CHƠI",
            new Vector2(0f, 149f), new Vector2(362f, 46f), ChangeHistoryFilter, 16);
        historyFilterText = Label("HistoryFilterInfo", card, "", 18, cyan, TextAnchor.MiddleCenter);
        Place(historyFilterText.rectTransform, Anchor.Middle, new Vector2(0f, 105f), new Vector2(730f, 30f));
        historyText = Label("HistoryList", card, "", 17, cream, TextAnchor.UpperLeft);
        Place(historyText.rectTransform, Anchor.Middle, new Vector2(0f, -52f), new Vector2(715f, 282f));
        historyText.lineSpacing = 1.10f;
        MenuButton("HistoryPrev", card, "←", "TRƯỚC", new Vector2(-245f,-219f),
            new Vector2(180f,52f), () => ChangeHistoryPage(-1), 18);
        historyPageText = Label("HistoryPage", card, "", 20, gold, TextAnchor.MiddleCenter);
        Place(historyPageText.rectTransform, Anchor.Middle, new Vector2(0f,-219f), new Vector2(165f,45f));
        MenuButton("HistoryNext", card, "→", "TIẾP", new Vector2(245f,-219f),
            new Vector2(180f,52f), () => ChangeHistoryPage(1), 18);
        return layer;
    }

    // ---------------------------------------------------------------------
    // V48: leaderboard of every player name used on this device. Top 3 stand
    // on a podium (gold in the middle, silver left, bronze right); a strip
    // below shows where the current player ranks.
    // ---------------------------------------------------------------------
    private const string LeaderboardLayoutName = "LeaderboardLayoutV48";
    private const float PodiumBottom = -132f;
    private static readonly float[] PodiumX = { 0f, -245f, 245f };
    private static readonly float[] PodiumHeights = { 150f, 120f, 100f };
    private static readonly Color[] MedalColors = {
        new Color(1f, .80f, .30f, 1f),     // 1 – gold
        new Color(.80f, .87f, .94f, 1f),   // 2 – silver
        new Color(.88f, .56f, .30f, 1f) }; // 3 – bronze
    private static readonly Color PodiumColor = new Color(.05f, .15f, .21f, 1f);

    private GameObject BuildLeaderboard()
    {
        return CreateModal("LeaderboardModal", "BẢNG XẾP HẠNG HẢI TẶC", out _);
    }

    // Puts "XẾP HẠNG" next to "LỊCH SỬ" at the bottom of the achievement card.
    private void AddLeaderboardButton(Transform achievementsCard)
    {
        RectTransform history = (RectTransform)achievementsCard.Find("ViewHistory");
        float y = history.anchoredPosition.y;
        float half = history.sizeDelta.x / 2f + 10f;
        history.anchoredPosition = new Vector2(-half, y);
        Transform existing = achievementsCard.Find("ViewLeaderboard");
        if (existing != null)
        {
            RebindButton(achievementsCard, "ViewLeaderboard", OpenLeaderboard);
            ((RectTransform)existing).anchoredPosition = new Vector2(half, y);
        }
        else MenuButton("ViewLeaderboard", achievementsCard, "★", "XẾP HẠNG", new Vector2(half, y),
            history.sizeDelta, OpenLeaderboard, 18);
    }

    private void OpenLeaderboard()
    {
        RefreshLeaderboard();
        OpenModal(leaderboardModal);
    }

    // Rebuilt on every open so the scores are current and the podium pops in again.
    private void RefreshLeaderboard()
    {
        Transform card = leaderboardModal.transform.Find("EditablePanel");
        Transform old = card.Find(LeaderboardLayoutName);
        if (old != null) Destroy(old.gameObject);
        Transform root = LayoutRoot(card, LeaderboardLayoutName);

        Panel(root, "Stage", new Vector2(0f, -8f), new Vector2(770f, 352f), new Color(.018f, .075f, .12f, .93f));
        Panel(root, "Floor", new Vector2(0f, PodiumBottom - 2f), new Vector2(740f, 4f), DividerColor);

        var board = MathRunnerAchievementStore.Leaderboard();
        // Silver and bronze first, gold last so it pops in as the finale.
        for (int rank = 2; rank >= 0; rank--)
            PodiumColumn(root, rank, rank < board.Count ? board[rank] : null);

        int myRank = board.FindIndex(e => e.IsCurrentPlayer);
        Transform strip = Panel(root, "YourRank", new Vector2(0f, -166f), new Vector2(720f, 42f), new Color(.03f, .10f, .15f, 1f));
        Panel(strip, "Accent", new Vector2(-357f, 0f), new Vector2(6f, 42f), cyan);
        Art(strip, "UI/Star", new Vector2(-326f, 0f), new Vector2(26f, 26f));
        Txt(strip, "Text", YourRankLine(board, myRank), 16, SoftCream, TextAnchor.MiddleLeft,
            new Vector2(18f, 0f), new Vector2(650f, 34f), true);

        Txt(root, "Rule", "Xếp theo TỔNG ĐIỂM các map đã hoàn thành  •  bằng điểm thì so điểm map cao nhất",
            14, gold, TextAnchor.MiddleCenter, new Vector2(0f, -212f), new Vector2(760f, 26f));
    }

    private static string YourRankLine(System.Collections.Generic.List<MathRunnerAchievementStore.LeaderboardEntry> board, int myRank)
    {
        string name = MathRunnerPlayerProfile.CurrentPlayerName;
        if (string.IsNullOrEmpty(name))
            return "Nhập tên ở nút <color=#FFC65A>BẮT ĐẦU</color> để ghi danh lên bảng xếp hạng.";
        if (myRank < 0)
            return "BẠN: <color=#5FE3F0>" + name + "</color>  •  chưa có điểm, hoàn thành một map để lên bảng!";
        var me = board[myRank];
        string line = "BẠN: <color=#5FE3F0>" + name + "</color>  •  hạng <color=#FFC65A>#" + (myRank + 1) + " / " +
            board.Count + "</color>  •  " + me.TotalScore + " điểm";
        if (myRank < 3) return line + "  •  <color=#7DE08A>đang đứng trên bục vinh quang!</color>";
        return line + "  •  cần thêm <color=#FFC65A>" + (board[2].TotalScore - me.TotalScore + 1) + "</color> điểm để vào Top 3";
    }

    private void PodiumColumn(Transform root, int rank, MathRunnerAchievementStore.LeaderboardEntry entry)
    {
        bool empty = entry == null;
        Color medal = MedalColors[rank];
        float height = PodiumHeights[rank];
        float top = PodiumBottom + height;

        GameObject column = new GameObject("Rank" + (rank + 1), typeof(RectTransform));
        column.transform.SetParent(root, false);
        Place(column.GetComponent<RectTransform>(), Anchor.Middle, new Vector2(PodiumX[rank], 0f), new Vector2(230f, 400f));
        Transform c = column.transform;

        // Light behind the portrait: rotating rays for the winner, a medal-coloured glow for all.
        Image rays = null;
        if (rank == 0 && !empty)
        {
            rays = Art(c, "UI/RewardRaysV45", new Vector2(0f, top + 78f), new Vector2(210f, 210f));
            rays.color = new Color(1f, .86f, .45f, .35f);
        }
        Image halo = Art(c, "UI/RewardGlowV45", new Vector2(0f, top + 72f), new Vector2(190f, 190f));
        halo.color = new Color(medal.r, medal.g, medal.b, empty ? .10f : .55f);

        float portrait = rank == 0 ? 96f : 84f;
        Image cat = Art(c, "Menu/PirateCatHero", new Vector2(0f, top + (rank == 0 ? 78f : 70f)), new Vector2(portrait, portrait));
        if (empty) cat.color = new Color(.3f, .36f, .4f, .45f);
        if (rank == 0 && !empty) Art(c, "UI/RewardCrownV45", new Vector2(0f, top + 136f), new Vector2(58f, 42f));

        string label = empty ? "CÒN TRỐNG" : ShortName(entry.Name) + (entry.IsCurrentPlayer ? "  (BẠN)" : "");
        Color labelColor = empty ? new Color(.55f, .6f, .6f, 1f) : entry.IsCurrentPlayer ? cyan : cream;
        Outline(Txt(c, "Name", label, 18, labelColor, TextAnchor.MiddleCenter, new Vector2(0f, top + 15f), new Vector2(220f, 26f)),
            ink, new Vector2(1f, -1f));

        // The podium block: medal trim, rank number, score and a detail line.
        Transform block = Panel(c, "Podium", new Vector2(0f, PodiumBottom + height / 2f), new Vector2(210f, height), PodiumColor);
        Panel(block, "Trim", new Vector2(0f, height / 2f - 3f), new Vector2(210f, 6f), empty ? new Color(.3f, .36f, .4f, 1f) : medal);
        Outline(Txt(block, "Rank", "#" + (rank + 1), 34, empty ? new Color(.4f, .46f, .5f, 1f) : medal, TextAnchor.MiddleCenter,
            new Vector2(0f, height / 2f - 30f), new Vector2(200f, 40f)), ink, new Vector2(1f, -2f));
        Txt(block, "Score", empty ? "—" : entry.TotalScore + " ĐIỂM", 22, cream, TextAnchor.MiddleCenter,
            new Vector2(0f, height / 2f - 63f), new Vector2(200f, 30f));
        Txt(block, "Detail", empty ? "Chờ hải tặc mới" : "Map " + entry.MapsCompleted + "/3  •  Cao nhất " + entry.BestMapScore,
            12, SoftCream, TextAnchor.MiddleCenter, new Vector2(0f, height / 2f - 87f), new Vector2(200f, 18f));

        // Pop in one after another (runs on unscaled time, like the victory screen).
        VictoryRewardFx fx = column.AddComponent<VictoryRewardFx>();
        fx.rays = rays != null ? rays.rectTransform : null;
        fx.glow = halo;
        fx.item = cat.rectTransform;
        fx.delay = (2 - rank) * .15f;
    }

    private static string ShortName(string name) => name.Length <= 14 ? name : name.Substring(0, 13) + "…";

    private void OpenHistory()
    {
        historyFilter = string.IsNullOrEmpty(MathRunnerPlayerProfile.CurrentPlayerName)
            ? null : MathRunnerPlayerProfile.CurrentPlayerName;
        historyPage = 0;
        RefreshHistory();
        OpenModal(historyModal);
    }

    private void ChangeHistoryFilter()
    {
        var names = MathRunnerPlayerProfile.GetPlayerNames();
        if (historyFilter == null) historyFilter = names.Count > 0 ? names[0] : null;
        else
        {
            int index = names.IndexOf(historyFilter);
            historyFilter = index >= 0 && index + 1 < names.Count ? names[index + 1] : null;
        }
        historyPage = 0;
        RefreshHistory();
    }

    private void ChangeHistoryPage(int direction)
    {
        int pageCount = Mathf.Max(1, (MathRunnerPlayerProfile.GetHistoryCount(historyFilter) + 1) / 2);
        historyPage = Mathf.Clamp(historyPage + direction, 0, pageCount - 1);
        RefreshHistory();
    }

    private void RefreshHistory()
    {
        if (historyText == null) return;
        int pages = Mathf.Max(1, (MathRunnerPlayerProfile.GetHistoryCount(historyFilter) + 1) / 2);
        historyPage = Mathf.Clamp(historyPage, 0, pages - 1);
        historyText.text = MathRunnerPlayerProfile.GetHistoryPage(historyPage * 2, 2, historyFilter);
        if (historyPageText != null) historyPageText.text = (historyPage + 1) + " / " + pages;
        if (historyFilterText != null)
        {
            historyFilterText.supportRichText = true;
            historyFilterText.color = SoftCream;
            historyFilterText.text = "ĐANG XEM:  <color=#5FE3F0>" +
                (historyFilter == null ? "TẤT CẢ NGƯỜI CHƠI" : historyFilter) + "</color>   •   " +
                MathRunnerPlayerProfile.GetHistoryCount(historyFilter) + " lượt chơi";
        }
        RefreshHistoryCards(MathRunnerPlayerProfile.GetHistoryRecords(historyPage * 2, 2, historyFilter));
    }

    // ---------------------------------------------------------------------
    // V45: each finished map is shown as its own card (map badge + star
    // rating, header with name/date/score, two rows of picture chips)
    // instead of three dense lines of text.
    // ---------------------------------------------------------------------
    private const string HistoryLayoutName = "HistoryLayoutV45";
    private static readonly Color GoodColor = new Color(.49f, .88f, .54f, 1f);
    private static readonly Color BadColor = new Color(1f, .54f, .48f, 1f);
    private static readonly Color[] MapBadgeColors = {
        new Color(.13f, .38f, .22f, 1f),   // Map 1 – island
        new Color(.30f, .17f, .42f, 1f),   // Map 2 – cave
        new Color(.07f, .30f, .38f, 1f) }; // Map 3 – ghost ship

    private sealed class HistorySlot
    {
        public GameObject root;
        public Image badge;
        public Text mapNumber, name, date, score;
        public GameObject perfect;
        public Image[] stars;
        public Text[] chips;
    }
    private HistorySlot[] historySlots;

    private static readonly float[] HistoryRow1 = { 90f, 172f, 140f, 175f };
    private static readonly float[] HistoryRow2 = { 80f, 80f, 104f, 126f, 188f };

    private void EnsureHistoryLayout()
    {
        if (historySlots != null && historySlots[0].root != null) return;
        Transform card = historyModal.transform.Find("EditablePanel");
        Transform old = card.Find(HistoryLayoutName);
        if (old != null) Destroy(old.gameObject);
        Transform root = LayoutRoot(card, HistoryLayoutName);
        root.SetAsFirstSibling();
        Transform background = card.Find("HistoryReadableBackground");
        if (background != null) background.SetAsFirstSibling();
        historyText.alignment = TextAnchor.MiddleCenter;
        historyText.fontSize = 19;
        historySlots = new HistorySlot[2];
        for (int i = 0; i < historySlots.Length; i++)
            historySlots[i] = BuildHistorySlot(root, i, new Vector2(0f, 24f - i * 136f));
    }

    private HistorySlot BuildHistorySlot(Transform parent, int index, Vector2 at)
    {
        HistorySlot slot = new HistorySlot();
        Transform entry = Panel(parent, "Entry" + index, at, new Vector2(720f, 128f), new Color(.035f, .115f, .17f, 1f));
        slot.root = entry.gameObject;
        Panel(entry, "TopEdge", new Vector2(0f, 63f), new Vector2(720f, 2f), DividerColor);

        // Map badge with a 3-star rating for the math questions.
        slot.badge = Panel(entry, "MapBadge", new Vector2(-306f, 0f), new Vector2(96f, 116f), MapBadgeColors[2]).GetComponent<Image>();
        Txt(slot.badge.transform, "Caption", "MAP", 13, cream, TextAnchor.MiddleCenter, new Vector2(0f, 39f), new Vector2(90f, 18f));
        slot.mapNumber = Txt(slot.badge.transform, "Number", "3", 46, gold, TextAnchor.MiddleCenter, new Vector2(0f, 6f), new Vector2(90f, 54f));
        Outline(slot.mapNumber, ink, new Vector2(1f, -2f));
        slot.stars = new Image[3];
        for (int s = 0; s < 3; s++)
            slot.stars[s] = Art(slot.badge.transform, "UI/Star", new Vector2(-26f + s * 26f, -38f), new Vector2(22f, 22f));

        // Header: player, perfect-run tag, date, score.
        slot.name = Txt(entry, "Player", "", 19, gold, TextAnchor.MiddleLeft, new Vector2(-152f, 40f), new Vector2(184f, 28f));
        slot.name.horizontalOverflow = HorizontalWrapMode.Wrap;
        Transform tag = Panel(entry, "Perfect", new Vector2(-6f, 40f), new Vector2(92f, 22f), new Color(.13f, .40f, .20f, 1f));
        Txt(tag, "Label", "HOÀN HẢO", 12, GoodColor, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(92f, 22f));
        slot.perfect = tag.gameObject;
        slot.date = Txt(entry, "Date", "", 14, SoftCream, TextAnchor.MiddleRight, new Vector2(136f, 40f), new Vector2(172f, 24f));
        Art(entry, "UI/Star", new Vector2(240f, 40f), new Vector2(24f, 24f));
        slot.score = Txt(entry, "Score", "", 23, gold, TextAnchor.MiddleRight, new Vector2(301f, 40f), new Vector2(102f, 30f), true);
        Outline(slot.score, ink, new Vector2(1f, -1f));
        Panel(entry, "Divider", new Vector2(51f, 20f), new Vector2(598f, 2f), DividerColor);

        // Two rows of chips: performance, then mistakes and gold.
        slot.chips = new Text[HistoryRow1.Length + HistoryRow2.Length];
        string[] icons1 = { "UI/Coin", "UI/BossSlash", "UI/Clock", null };
        int[] items1 = { -1, -1, -1, ArtBoots };
        string[] icons2 = { null, "UI/Book", "UI/Clock", "UI/Heart", "Menu/TreasureGold" };
        int[] items2 = { ArtSword, -1, -1, -1, -1 };
        float x = -248f;
        for (int c = 0; c < HistoryRow1.Length; c++)
        {
            slot.chips[c] = HistoryChip(entry, "Chip" + c, x, -6f, HistoryRow1[c], icons1[c], items1[c]);
            x += HistoryRow1[c] + 7f;
        }
        x = -248f;
        for (int c = 0; c < HistoryRow2.Length; c++)
        {
            slot.chips[HistoryRow1.Length + c] = HistoryChip(entry, "Chip" + (HistoryRow1.Length + c), x, -40f, HistoryRow2[c], icons2[c], items2[c]);
            x += HistoryRow2[c] + 5f;
        }
        return slot;
    }

    private Text HistoryChip(Transform parent, string name, float left, float y, float width, string icon, int item)
    {
        Transform chip = Panel(parent, name, new Vector2(left + width / 2f, y), new Vector2(width, 28f), TileColor);
        Vector2 iconAt = new Vector2(-width / 2f + 15f, 0f);
        if (item >= 0) Item(chip, item, iconAt, 24f);
        else if (icon != null) Art(chip, icon, iconAt, new Vector2(22f, 22f));
        return Txt(chip, "Value", "", 13, gold, TextAnchor.MiddleLeft, new Vector2(14f, 0f), new Vector2(width - 34f, 26f), true);
    }

    private static string Chip(string label, object value, Color? valueColor = null) =>
        "<color=#C9D6D2>" + label + "</color> <color=#" + ColorUtility.ToHtmlStringRGB(valueColor ?? new Color(1f, .78f, .29f)) +
        ">" + value + "</color>";

    private static string Mistake(string label, int value) => Chip(label, value, value == 0 ? GoodColor : BadColor);

    private void RefreshHistoryCards(System.Collections.Generic.List<MathRunnerMapRecord> records)
    {
        EnsureHistoryLayout();
        historyText.gameObject.SetActive(records.Count == 0);
        for (int i = 0; i < historySlots.Length; i++)
        {
            HistorySlot slot = historySlots[i];
            bool show = i < records.Count;
            slot.root.SetActive(show);
            if (!show) continue;
            MathRunnerMapRecord e = records[i];
            slot.badge.color = MapBadgeColors[Mathf.Clamp(e.map, 1, MapBadgeColors.Length) - 1];
            slot.mapNumber.text = e.map.ToString();
            for (int s = 0; s < slot.stars.Length; s++)
                slot.stars[s].color = s < e.correctMath ? Color.white : new Color(.05f, .08f, .1f, .55f);
            slot.name.text = MathRunnerPlayerProfile.DisplayName(e).ToUpperInvariant();
            slot.perfect.SetActive(e.wrongAnswers + e.timeouts + e.deaths == 0);
            slot.date.text = e.finishedAt;
            slot.score.text = e.score + "<size=13> điểm</size>";
            string[] values = {
                Chip("Xu", e.coins),
                Chip("Quái", e.enemiesDefeated) + "  <color=#C9D6D2>•</color>  " + Chip("Chém", e.hits),
                Chip("Thời gian", e.seconds + "s"),
                Chip("Chạy", e.speedLevel) + "  <color=#C9D6D2>•</color>  " + Chip("Nhảy", e.jumpLevel),
                Chip("Đánh", e.finalDamage),
                Mistake("Sai", e.wrongAnswers),
                Mistake("Hết giờ", e.timeouts),
                Mistake("Mất mạng", e.deaths),
                Chip("Vàng", "<color=#7DE08A>+" + e.goldEarned + "</color> / <color=#FF8A7A>-" + e.goldSpent + "</color>") };
            for (int c = 0; c < values.Length; c++) slot.chips[c].text = values[c];
        }
    }

    private GameObject BuildExit()
    {
        Transform card;
        GameObject layer = CreateModal("ExitModal", "RỜI HÀNH TRÌNH?", out card);
        Text info = Label("ExitQuestion", card, "Bạn có chắc chắn muốn thoát MathRunner?", 29, cream, TextAnchor.MiddleCenter);
        Place(info.rectTransform, Anchor.Middle, new Vector2(0f, 38f), new Vector2(690f, 82f));
        MenuButton("Cancel", card, "←", "HỦY", new Vector2(-177f, -112f), new Vector2(278f, 76f), CloseModal, 27);
        MenuButton("Quit", card, "×", "THOÁT", new Vector2(177f, -112f), new Vector2(278f, 76f), QuitApplication, 27);
        return layer;
    }

    private void StartJourney()
    {
        AudioManager.Instance?.PlayUI();
        const string scene = "Level01_PirateIsland";
        if (!Application.CanStreamedLevelBeLoaded(scene))
        {
            Debug.LogError("[MathRunner Menu] Missing Map 1 in Build Settings: " + scene);
            return;
        }
        GameManager.ResetJourneyLives();
        SceneLoader.Load(scene);
    }

    private void OpenHelp() { OpenModal(helpModal); }
    private void OpenSettings() { RefreshSettings(); OpenModal(settingsModal); }
    private void OpenAchievements() { RefreshAchievements(); OpenModal(achievementsModal); }
    private void OpenExit() { OpenModal(exitModal); }

    private void OpenModal(GameObject layer)
    {
        if (activeModal != null) activeModal.SetActive(false);
        activeModal = layer;
        activeModal.SetActive(true);
        AudioManager.Instance?.PlayUI();
        Button first = activeModal.GetComponentInChildren<Button>(true);
        SelectAfterFrame(first);
    }
    private void CloseModal()
    {
        if (activeModal != null) activeModal.SetActive(false);
        activeModal = null;
        AudioManager.Instance?.PlayUI();
        SelectAfterFrame(playButton);
    }
    private void QuitApplication()
    {
        AudioManager.Instance?.PlayUI();
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    private void SelectAfterFrame(Button button)
    {
        if (EventSystem.current == null || button == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(button.gameObject);
    }
    private void ToggleMusic()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMusicEnabled(!AudioManager.Instance.MusicEnabled);
        RefreshSettings();
    }
    private void ToggleSfx()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSfxEnabled(!AudioManager.Instance.SfxEnabled);
        RefreshSettings();
    }
    private void RefreshSettings()
    {
        RefreshDemoToggle();
        AudioManager audio = AudioManager.Instance;
        if (audio == null) return;
        if (musicToggle != null)
            musicToggle.transform.Find("Label").GetComponent<Text>().text = "NHẠC NỀN: " + (audio.MusicEnabled ? "BẬT" : "TẮT");
        if (sfxToggle != null)
            sfxToggle.transform.Find("Label").GetComponent<Text>().text = "ÂM THANH HIỆU ỨNG: " + (audio.SfxEnabled ? "BẬT" : "TẮT");
        if (musicSlider != null) musicSlider.SetValueWithoutNotify(audio.MusicVolume);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(audio.SfxVolume);
        UpdateSliderPercent(musicSlider);
        UpdateSliderPercent(sfxSlider);
    }

    // V46: polished volume slider: gold-rimmed rounded track, golden fill,
    // round bevelled knob with a soft glow, and a live percentage.
    private void StyleSlider(Slider slider)
    {
        if (slider == null || slider.transform.Find("SliderV46") != null) return;
        RectTransform root = (RectTransform)slider.transform;
        foreach (Transform child in root) child.gameObject.SetActive(false);
        GameObject skin = new GameObject("SliderV46", typeof(RectTransform));
        skin.transform.SetParent(root, false);
        RectTransform skinRect = skin.GetComponent<RectTransform>();
        Place(skinRect, Anchor.Middle, Vector2.zero, root.rect.size.x > 1f ? root.rect.size : new Vector2(525f, 44f));

        const float trackWidth = 430f, trackX = -38f;
        Image rim = CreateUIImage("TrackRim", skin.transform, null, new Color(.78f, .55f, .2f, 1f));
        Place(rim.rectTransform, Anchor.Middle, new Vector2(trackX, 0f), new Vector2(trackWidth + 6f, 22f));
        RoundedCorners.ApplyPill(rim);
        Image track = CreateUIImage("Track", skin.transform, null, new Color(.03f, .10f, .15f, 1f));
        Place(track.rectTransform, Anchor.Middle, new Vector2(trackX, 0f), new Vector2(trackWidth, 16f));
        RoundedCorners.ApplyPill(track);

        // Fill Area / Handle Slide Area follow Unity's standard slider layout.
        RectTransform fillArea = new GameObject("Fill Area", typeof(RectTransform)).GetComponent<RectTransform>();
        fillArea.SetParent(skin.transform, false);
        Place(fillArea, Anchor.Middle, new Vector2(trackX, 0f), new Vector2(trackWidth - 4f, 12f));
        Image fill = CreateUIImage("Fill", fillArea, null, new Color(1f, .78f, .28f, 1f));
        RectTransform fillRect = fill.rectTransform;
        fillRect.anchorMin = Vector2.zero; fillRect.anchorMax = new Vector2(0f, 1f);
        fillRect.offsetMin = Vector2.zero; fillRect.offsetMax = Vector2.zero;
        fillRect.sizeDelta = new Vector2(0f, 0f);
        RoundedCorners.ApplyPill(fill);

        RectTransform handleArea = new GameObject("Handle Slide Area", typeof(RectTransform)).GetComponent<RectTransform>();
        handleArea.SetParent(skin.transform, false);
        Place(handleArea, Anchor.Middle, new Vector2(trackX, 0f), new Vector2(trackWidth - 20f, 40f));
        Image glow = CreateUIImage("Glow", handleArea, null, new Color(1f, .8f, .35f, .35f));
        glow.sprite = CombatFx.Glow;
        glow.raycastTarget = false;
        Image handle = CreateUIImage("Handle", handleArea, null, new Color(1f, .84f, .38f, 1f));
        RectTransform handleRect = handle.rectTransform;
        handleRect.anchorMin = new Vector2(0f, .5f); handleRect.anchorMax = new Vector2(0f, .5f);
        handleRect.sizeDelta = new Vector2(34f, 34f);
        handleRect.anchoredPosition = Vector2.zero;
        RoundedCorners.ApplyPill(handle);
        Image core = CreateUIImage("Core", handle.transform, null, new Color(1f, .97f, .85f, 1f));
        Place(core.rectTransform, Anchor.Middle, Vector2.zero, new Vector2(14f, 14f));
        RoundedCorners.ApplyPill(core);
        core.raycastTarget = false;
        // The glow follows the knob.
        glow.rectTransform.SetParent(handle.transform, false);
        Place(glow.rectTransform, Anchor.Middle, Vector2.zero, new Vector2(70f, 70f));
        glow.transform.SetAsFirstSibling();

        Text percent = Label("Percent", skin.transform, "", 20, gold, TextAnchor.MiddleRight);
        Place(percent.rectTransform, Anchor.Middle, new Vector2(232f, 0f), new Vector2(70f, 34f));
        Outline(percent, ink, new Vector2(1f, -1f));

        slider.fillRect = fillRect;
        slider.handleRect = handleRect;
        slider.targetGraphic = handle;
        ColorBlock colors = slider.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 1f, .85f, 1f);
        colors.pressedColor = new Color(.85f, .8f, .7f, 1f);
        colors.selectedColor = new Color(1f, 1f, .85f, 1f);
        slider.colors = colors;
        slider.onValueChanged.AddListener(_ => UpdateSliderPercent(slider));
        UpdateSliderPercent(slider);
    }

    private static void UpdateSliderPercent(Slider slider)
    {
        if (slider == null) return;
        Transform percent = slider.transform.Find("SliderV46/Percent");
        if (percent != null) percent.GetComponent<Text>().text = Mathf.RoundToInt(slider.normalizedValue * 100f) + "%";
    }

    private void ToggleDemo()
    {
        DemoMode.Invincible = !DemoMode.Invincible;
        RefreshDemoToggle();
    }

    private void RefreshDemoToggle()
    {
        if (demoToggle == null) return;
        Text label = demoToggle.transform.Find("Label").GetComponent<Text>();
        label.text = "DEMO BẤT TỬ: " + (DemoMode.Invincible ? "BẬT" : "TẮT");
        label.color = DemoMode.Invincible ? new Color(.55f, 1f, .62f, 1f) : cream;
    }
    private void RefreshAchievements()
    {
        if (achievementsModal == null || achievementHighlight == null) return;
        DecorateAchievementCards();
        RefreshAchievementLayout();
        achievementHighlight.text = MathRunnerAchievementStore.HasCompletedMap(3)
            ? "DANH HIỆU: HẢI TẶC HUYỀN THOẠI!"
            : MathRunnerAchievementStore.DistinctMapsCompleted > 0
                ? "Tiếp tục hành trình để chinh phục cả 3 map!"
                : "Chưa có dữ liệu. Hãy hoàn thành một bản đồ!";
    }

    private Slider CreateSlider(string name, Transform parent, Vector2 pos, UnityEngine.Events.UnityAction<float> callback)
    {
        GameObject holder = new GameObject(name, typeof(RectTransform), typeof(Slider));
        holder.transform.SetParent(parent, false);
        RectTransform root = holder.GetComponent<RectTransform>();
        Place(root, Anchor.Middle, pos, new Vector2(525f, 44f));
        Image track = CreateUIImage("Track", root, null, new Color(.05f, .19f, .26f, 1f));
        Place(track.rectTransform, Anchor.Middle, Vector2.zero, new Vector2(520f, 19f));
        Image fill = CreateUIImage("Fill", track.transform, null, new Color(.19f, .79f, .97f, 1f));
        RectTransform fillRect = fill.rectTransform;
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(1f, 1f);
        fillRect.offsetMin = new Vector2(0f, 0f);
        fillRect.offsetMax = Vector2.zero;
        Image handle = CreateUIImage("Handle", root, null, gold);
        Place(handle.rectTransform, Anchor.Middle, Vector2.zero, new Vector2(31f, 42f));
        Slider slider = holder.GetComponent<Slider>();
        slider.direction = Slider.Direction.LeftToRight;
        slider.fillRect = fillRect;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.navigation = new Navigation { mode = Navigation.Mode.Automatic };
        slider.onValueChanged.AddListener(callback);
        return slider;
    }

    private Button MenuButton(string name, Transform parent, string icon, string caption, Vector2 position,
        Vector2 size, System.Action onClick, int fontSize = 29)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button),
            typeof(MainMenuButtonFeedback));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        Place(rect, Anchor.Middle, position, size);
        go.GetComponent<MainMenuButtonFeedback>().focusScale = hoverScale;
        Image art = go.GetComponent<Image>();
        art.sprite = Resources.Load<Sprite>("MathRunnerMenu/WoodButton");
        art.type = Image.Type.Sliced;
        art.color = Color.white;
        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = art;
        btn.transition = Selectable.Transition.ColorTint;
        ColorBlock colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, .94f, .73f, 1f);
        colors.selectedColor = new Color(1f, .94f, .73f, 1f);
        colors.pressedColor = new Color(.72f, .75f, .82f, 1f);
        colors.disabledColor = new Color(.35f, .35f, .35f, .6f);
        colors.fadeDuration = .11f;
        btn.colors = colors;
        btn.navigation = new Navigation { mode = Navigation.Mode.Automatic };
        btn.onClick.AddListener(() => { AudioManager.Instance?.PlayUI(); onClick?.Invoke(); });
        // The five main actions use real editable sprite icons; dialog controls
        // retain lightweight typography/icons as separate UI Text components.
        string iconAsset = name == "Button_1" ? "IconStart" :
            name == "Button_2" ? "IconGuide" :
            name == "Button_3" ? "IconSettings" :
            name == "Button_4" ? "IconAwards" :
            name == "Button_5" ? "IconExit" : null;
        if (iconAsset != null)
        {
            Image iconImage = CreateUIImage("IconSprite", go.transform, iconAsset, Color.white);
            Place(iconImage.rectTransform, Anchor.Middle,
                new Vector2(-size.x * .37f, 0f), new Vector2(54f, 54f));
            iconImage.raycastTarget = false;
            iconImage.preserveAspect = true;
        }
        else
        {
            Text iconText = Label("Icon", go.transform, icon, fontSize + 7, gold, TextAnchor.MiddleCenter);
            Place(iconText.rectTransform, Anchor.Middle,
                new Vector2(-size.x * .38f, 0f), new Vector2(55f, size.y - 10f));
            Outline(iconText, ink, new Vector2(1f, -1f));
        }
        Text label = Label("Label", go.transform, caption, fontSize, cream, TextAnchor.MiddleCenter);
        Place(label.rectTransform, Anchor.Middle, new Vector2(16f, 0f), new Vector2(size.x - 105f, size.y - 6f));
        Outline(label, ink, new Vector2(1f, -1f));
        if (name == "Close") FixCompactCloseButton(btn);
        return btn;
    }

    private Image CreateUIImage(string name, Transform parent, string resource, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image img = go.GetComponent<Image>();
        img.color = color;
        if (!string.IsNullOrEmpty(resource)) img.sprite = Resources.Load<Sprite>("MathRunnerMenu/" + resource);
        return img;
    }

    private Text Label(string name, Transform parent, string content, int size, Color color, TextAnchor alignment)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        Text text = go.GetComponent<Text>();
        text.text = content;
        text.supportRichText = false;
        text.font = font;
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.alignment = alignment;
        text.color = color;
        text.raycastTarget = false;
        text.resizeTextForBestFit = false;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        return text;
    }
    private void Outline(Text target, Color color, Vector2 distance)
    {
        UnityEngine.UI.Outline outline = target.gameObject.AddComponent<UnityEngine.UI.Outline>();
        outline.effectColor = color;
        outline.effectDistance = distance;
    }
    private enum Anchor { Middle }
    private static void Place(RectTransform rect, Anchor anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.pivot = new Vector2(.5f, .5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }
    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
