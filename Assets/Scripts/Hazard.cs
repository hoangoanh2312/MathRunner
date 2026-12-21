using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Hazard : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerStay2D(Collider2D other) => ApplyDamage(other);

    private void OnTriggerEnter2D(Collider2D other) => ApplyDamage(other);

    private void ApplyDamage(Collider2D other)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health != null)
        {
            health.TakeDamage(damage, transform.position);
        }
    }
}
