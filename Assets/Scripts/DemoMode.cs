using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// V46: "demo / test" invincibility for presentations. While on, the player
// ignores every source of damage: enemies, the captain (sword and waves),
// traps, falling off the map (respawn without losing a heart) and wrong or
// timed-out quiz answers. Quizzes show the correct answer in green, never
// time out, and F10 answers them instantly. Toggle with F9 anywhere, or in Settings on the menu.
// The choice is remembered on this device; a badge shows while it is active.
public static class DemoMode
{
    private const string Key = "MathRunner.DemoInvincible.V46";
    public static event Action<bool> Changed;

    public static bool Invincible
    {
        get => PlayerPrefs.GetInt(Key, 0) == 1;
        set
        {
            if (value == Invincible) return;
            PlayerPrefs.SetInt(Key, value ? 1 : 0);
            PlayerPrefs.Save();
            Changed?.Invoke(value);
        }
    }

    public static void Toggle()
    {
        Invincible = !Invincible;
        HUDController.Instance?.ShowToast(Invincible
            ? "CHẾ ĐỘ DEMO ĐÃ BẬT: bất tử, toán hiện sẵn đáp án (F10 giải nhanh)"
            : "CHẾ ĐỘ DEMO ĐÃ TẮT: chơi bình thường", 2f);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        GameObject go = new GameObject("DemoMode_V46");
        UnityEngine.Object.DontDestroyOnLoad(go);
        go.AddComponent<DemoModeHost>();
    }

    private sealed class DemoModeHost : MonoBehaviour
    {
        private GameObject badge;
        private Image badgeImage;

        private void Start()
        {
            BuildBadge();
            Changed += OnChanged;
            OnChanged(Invincible);
        }

        private void OnDestroy() => Changed -= OnChanged;

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f9Key.wasPressedThisFrame) Toggle();
            if (badge != null && badge.activeSelf && badgeImage != null)
            {
                float pulse = .5f + .5f * Mathf.Sin(Time.unscaledTime * 3f);
                badgeImage.color = new Color(.10f + .05f * pulse, .42f + .08f * pulse, .24f, .92f);
            }
        }

        private void OnChanged(bool on)
        {
            if (badge != null) badge.SetActive(on);
        }

        private void BuildBadge()
        {
            GameObject canvasGo = new GameObject("DemoBadgeCanvas", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5000;   // above HUD and menus
            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = .5f;

            badge = new GameObject("DemoBadge", typeof(RectTransform), typeof(Image));
            badge.transform.SetParent(canvasGo.transform, false);
            RectTransform rect = badge.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 0f);
            rect.anchoredPosition = new Vector2(14f, 14f);
            rect.sizeDelta = new Vector2(250f, 38f);
            badgeImage = badge.GetComponent<Image>();
            badgeImage.raycastTarget = false;
            RoundedCorners.Apply(badgeImage, 16f);

            GameObject textGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(badge.transform, false);
            RectTransform textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = textRect.offsetMax = Vector2.zero;
            Text text = textGo.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = "DEMO: BẤT TỬ  •  F9 tắt";
            text.fontSize = 17;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(.85f, 1f, .88f, 1f);
            text.raycastTarget = false;
            Outline outline = textGo.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, .8f);
            badge.SetActive(false);
        }
    }
}
