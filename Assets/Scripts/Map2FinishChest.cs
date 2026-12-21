using System.Collections;
using UnityEngine;

// Map 2 validates coins and stations, then opens the transition to Map 3.
[RequireComponent(typeof(BoxCollider2D))]
public sealed class Map2FinishChest : MonoBehaviour
{
    private bool opening;
    private float nextHint;
    private Animator animator;

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
        animator = GetComponentInChildren<Animator>();
    }
    private void OnTriggerEnter2D(Collider2D other) { TryOpen(other); }
    private void OnTriggerStay2D(Collider2D other) { TryOpen(other); }
    private void TryOpen(Collider2D other)
    {
        if (opening || other.GetComponentInParent<PlayerController>() == null) return;
        GameManager manager = GameManager.Instance;
        if (manager == null || !manager.IsPlaying || HUDController.Instance != null && HUDController.Instance.HasModalOpen) return;
        if (manager == null || !manager.CanOpenMap2Treasure)
        {
            if (Time.unscaledTime >= nextHint)
            {
                HUDController.Instance?.ShowToast(
                    manager != null ? manager.GetMap2TreasureLockMessage() : "Chưa khởi tạo nhiệm vụ Map 2.", 2f);
                nextHint = Time.unscaledTime + 2.8f;
            }
            return;
        }
        opening = true;
        manager.BeginChestOpening();
        AudioManager.Instance?.PlayChest();
        if (animator != null)
        {
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            animator.Play("Chest_Open");
        }
        StartCoroutine(UnlockEnd());
    }
    private IEnumerator UnlockEnd()
    {
        yield return new WaitForSecondsRealtime(.65f);
        GameManager.Instance?.CompleteMap2();
    }
}
