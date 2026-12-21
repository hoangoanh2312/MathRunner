using UnityEngine;
using UnityEngine.InputSystem;

// Same first-visit auto guidance as earlier maps; E can reopen after it has been read.
public sealed class Map3GuideDialogue : MonoBehaviour
{
    public string message;
    public string speaker;
    private PlayerController player;
    private bool open;
    private bool shown;
    private float nextHint;

    private void Update()
    {
        if (open || Time.timeScale <= 0f || GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
        if (player == null) player = FindAnyObjectByType<PlayerController>();
        if (player == null) return;
        Vector2 delta = player.transform.position - transform.position;
        if (Mathf.Abs(delta.x) > 1.6f || Mathf.Abs(delta.y) > 2.2f) return;
        // E that just closed this dialog (same frame) must not reopen it.
        bool pressedE = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame &&
            !HUDController.InteractionKeyConsumedThisFrame;
        if (!shown && GameManager.Instance.IsRetryAfterLifeLoss) shown = true; // no auto intro after a lost life
        if (HUDController.Instance != null && (!shown || pressedE))
        {
            open = true;
            shown = true;
            GameManager.Instance?.SetGameplayPaused(true);
            HUDController.Instance.ShowNpcDialog(speaker, message, Close);
        }
        else if (Time.unscaledTime >= nextHint)
        {
            HUDController.Instance?.ShowToast("Nhấn E để nói chuyện với người dẫn đường.", 1.5f);
            nextHint = Time.unscaledTime + 4f;
        }
    }

    private void Close()
    {
        if (!open) return;
        open = false;
        nextHint = Time.unscaledTime + 4f;
        GameManager.Instance?.SetGameplayPaused(false);
    }
}
