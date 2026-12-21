using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    private bool activated;
    private Animator animator;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        animator = GetComponentInChildren<Animator>();
    }

    private void OnTriggerStay2D(Collider2D other) => OnTriggerEnter2D(other);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying ||
            HUDController.Instance != null && HUDController.Instance.HasModalOpen) return;
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (activated || player == null)
        {
            return;
        }

        activated = true;
        Collider2D body = player.GetComponent<Collider2D>();
        Vector2 origin = new Vector2(transform.position.x, transform.position.y + 3f);
        Vector3 respawn = player.transform.position;
        float bestY = float.NegativeInfinity;
        foreach (RaycastHit2D hit in Physics2D.RaycastAll(origin, Vector2.down, 8f))
        {
            if (hit.collider == null || hit.collider.isTrigger || hit.normal.y < .55f ||
                hit.collider.GetComponentInParent<PlayerController>() != null ||
                hit.collider.GetComponentInParent<EnemySlime>() != null) continue;
            if (hit.point.y > bestY)
            {
                bestY = hit.point.y;
                float feetOffset = body != null ? player.transform.position.y - body.bounds.min.y : .65f;
                respawn = new Vector3(transform.position.x, bestY + feetOffset + .08f, player.transform.position.z);
            }
        }
        GameManager.Instance?.SetCheckpoint(respawn);
        AudioManager.Instance?.PlayCheckpoint();

        if (animator != null)
        {
            animator.Play("Checkpoint_Active");
        }
    }
}
