using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class NPCDialogueTrigger : MonoBehaviour
{
    [TextArea(2, 5)] public string message = "Hãy tiến về phía trước và hoàn thành các thử thách!";
    public string speaker = "ÔNG LÃO HẢI TẶC";

    // A short step out of the trigger is NOT a new visit. The Elder may speak
    // again only after the player has reached the far end of Map 1 and returned.
    private bool dialogOpen;
    private bool hasSpoken;
    private bool reachedFarEndSinceLastDialog;
    private PlayerController player;
    private float farEndX = 60f;

    private void Awake()
    {
        Collider2D hitbox = GetComponent<Collider2D>();
        hitbox.isTrigger = true;
    }

    private void Start()
    {
        GameObject actor = GameObject.Find("Player");
        if (actor != null) player = actor.GetComponent<PlayerController>();

        GameObject finalGround = GameObject.Find("Ground_Final");
        Collider2D finalFloor = finalGround != null ? finalGround.GetComponent<Collider2D>() : null;
        if (finalFloor != null)
        {
            // Walking onto the FINAL dock counts as reaching the end, not
            // merely visiting the adjacent first/second math stations.
            farEndX = finalFloor.bounds.min.x + 0.75f;
        }
    }

    private void Update()
    {
        if (hasSpoken && !reachedFarEndSinceLastDialog && !dialogOpen && player != null &&
            player.transform.position.x >= farEndX)
        {
            reachedFarEndSinceLastDialog = true;
        }
    }

    private void OnTriggerStay2D(Collider2D other) => OnTriggerEnter2D(other);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying ||
            HUDController.Instance != null && HUDController.Instance.HasModalOpen) return;
        PlayerController visitor = other.GetComponentInParent<PlayerController>();
        // After losing a life the map reloads; do not replay the Elder's intro.
        if (!hasSpoken && GameManager.Instance.IsRetryAfterLifeLoss) hasSpoken = true;
        if (dialogOpen || visitor == null || HUDController.Instance == null ||
            (hasSpoken && !reachedFarEndSinceLastDialog))
        {
            return;
        }

        // Consume the round-trip permission before opening the dialog, so
        // multiple collider callbacks cannot open it twice on the same visit.
        hasSpoken = true;
        reachedFarEndSinceLastDialog = false;
        dialogOpen = true;
        GameManager.Instance?.SetGameplayPaused(true);
        HUDController.Instance.ShowNpcDialog(speaker, message, CloseDialog);
    }

    private void CloseDialog()
    {
        if (!dialogOpen) return;
        dialogOpen = false;
        GameManager.Instance?.SetGameplayPaused(false);
    }
}
