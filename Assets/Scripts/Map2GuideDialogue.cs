using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public sealed class Map2GuideDialogue : MonoBehaviour
{
    [TextArea(2, 5)] public string message =
        "Hãy thu đủ 20 đồng xu và vượt qua 3 trạm toán trước khi mở rương.";
    public string speaker = "THUYỀN TRƯỞNG RÂU TRẮNG";
    private bool shown;
    private bool open;

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerStay2D(Collider2D other) => OnTriggerEnter2D(other);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying ||
            HUDController.Instance != null && HUDController.Instance.HasModalOpen) return;
        if (GameManager.Instance.IsRetryAfterLifeLoss) shown = true; // intro already read this run
        if (shown || other.GetComponentInParent<PlayerController>() == null ||
            HUDController.Instance == null) return;
        shown = true;
        open = true;
        GameManager.Instance?.SetGameplayPaused(true);
        HUDController.Instance.ShowNpcDialog(speaker, message, CloseDialogue);
    }

    private void CloseDialogue()
    {
        if (!open) return;
        open = false;
        GameManager.Instance?.SetGameplayPaused(false);
    }
}
