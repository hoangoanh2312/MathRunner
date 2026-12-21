using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Coin : MonoBehaviour
{
    [SerializeField] private int scoreValue = 10;
    private bool collected;

    private void Awake()
    {
        Collider2D hitbox = GetComponent<Collider2D>();
        hitbox.isTrigger = true;
    }

    private void OnTriggerStay2D(Collider2D other) => OnTriggerEnter2D(other);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || GameManager.Instance == null || !GameManager.Instance.IsPlaying ||
            other.GetComponentInParent<PlayerController>() == null)
        {
            return;
        }

        collected = true;
        AudioManager.Instance?.PlayCoin();
        GameManager.Instance?.AddCoin(scoreValue);
        gameObject.SetActive(false);
    }
}
