using UnityEngine;

// Map 2 keeps a safe fixed ground-level respawn, not the player jump height.
[RequireComponent(typeof(BoxCollider2D))]
public sealed class Map2CheckpointTrigger : MonoBehaviour
{
    private Vector3 respawnPosition;
    private bool activated;
    public void SetRespawnPosition(Vector3 position) => respawnPosition = position;

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }
    private void OnTriggerStay2D(Collider2D other) => OnTriggerEnter2D(other);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying ||
            HUDController.Instance != null && HUDController.Instance.HasModalOpen) return;
        if (activated || other.GetComponentInParent<PlayerController>() == null) return;
        activated = true;
        GameManager.Instance?.SetCheckpoint(respawnPosition);
        AudioManager.Instance?.PlayCheckpoint();
    }
}
