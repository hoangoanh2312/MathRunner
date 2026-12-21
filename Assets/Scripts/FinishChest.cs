using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class FinishChest : MonoBehaviour
{
    private bool opened;
    private Animator animator;
    private float nextLockedHintTime;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        animator = GetComponentInChildren<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other) => TryOpen(other);

    private void OnTriggerStay2D(Collider2D other) => TryOpen(other);

    private void TryOpen(Collider2D other)
    {
        if (opened || other.GetComponentInParent<PlayerController>() == null)
        {
            return;
        }

        GameManager manager = GameManager.Instance;
        if (manager == null || !manager.IsPlaying || HUDController.Instance != null && HUDController.Instance.HasModalOpen) return;
        if (manager == null || !manager.CanOpenTreasure)
        {
            if (Time.unscaledTime >= nextLockedHintTime)
            {
                HUDController.Instance?.ShowToast(manager != null ? manager.GetTreasureLockMessage() :
                    "Kho báu đang khóa!", 2.5f);
                nextLockedHintTime = Time.unscaledTime + 3f;
            }
            return;
        }

        opened = true;
        manager.BeginChestOpening();
        AudioManager.Instance?.PlayChest();
        StartCoroutine(OpenAndFinish());
    }

    private IEnumerator OpenAndFinish()
    {
        if (animator != null)
        {
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            animator.Play("Chest_Open");
        }

        yield return new WaitForSecondsRealtime(0.65f);
        GameManager.Instance?.CompleteLevel();
    }
}
