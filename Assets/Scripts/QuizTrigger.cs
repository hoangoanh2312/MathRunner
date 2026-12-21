using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// A clearly marked, SAFE math station. Uses both physics callbacks and a
// world-space proximity check: relying on OnTriggerStay + IsGrounded alone
// previously caused ALL three quizzes to be skipped in the live game.
[RequireComponent(typeof(BoxCollider2D))]
public class QuizTrigger : MonoBehaviour
{
    public int difficulty = 1;
    private bool completed;
    // Stations always open with E/F. This flag only changes the hint text to "thử lại".
    private bool hasOpenedOnce;
    private PlayerController player;
    private Rigidbody2D body;
    private Collider2D playerCollider;
    private bool hintShowing;

    private void Awake()
    {
        BoxCollider2D zone = GetComponent<BoxCollider2D>();
        zone.isTrigger = true;
    }

    private void Start()
    {
        GameObject actor = GameObject.Find("Player");
        if (actor == null) return;
        player = actor.GetComponent<PlayerController>();
        body = actor.GetComponent<Rigidbody2D>();
        playerCollider = actor.GetComponent<Collider2D>();
    }

    private void Update()
    {
        if (completed || player == null || playerCollider == null ||
            QuizManager.Instance == null || QuizManager.Instance.IsQuizOpen ||
            Time.timeScale <= 0f)
        {
            ClearHint();
            return;
        }

        float feetY = playerCollider.bounds.min.y;
        float platformY = transform.position.y - 1.05f;
        bool inRange = Mathf.Abs(player.transform.position.x - transform.position.x) <= 1.65f &&
                       Mathf.Abs(feetY - platformY) <= 0.55f &&
                       (body == null || body.linearVelocity.y < 0.55f);
        if (!inRange || !HasSolidGround())
        {
            ClearHint();
            return;
        }

        if (!hintShowing)
        {
            HUDController.Instance?.SetStationHint(difficulty, hasOpenedOnce);
            hintShowing = true;
        }

        Keyboard keyboard = Keyboard.current;
        bool interactionKey = keyboard != null && !HUDController.InteractionKeyConsumedThisFrame &&
            (keyboard.eKey.wasPressedThisFrame || keyboard.fKey.wasPressedThisFrame);
        // Math stations only open when the player explicitly presses E/F.
        if (interactionKey)
        {
            BeginQuiz();
        }
    }

    private bool HasSolidGround()
    {
        if (player.IsGrounded) return true;
        // Reliable fallback for older scene colliders and FixedUpdate ordering.
        Vector2 origin = new Vector2(playerCollider.bounds.center.x,
                                     playerCollider.bounds.min.y + 0.18f);
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, Vector2.down, 0.4f);
        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null || hit.collider.isTrigger || hit.collider == playerCollider)
                continue;
            if (hit.collider.GetComponentInParent<PlayerController>() == null)
                return true;
        }
        return false;
    }

    private void BeginQuiz()
    {
        if (completed || QuizManager.Instance == null || QuizManager.Instance.IsQuizOpen)
            return;
        ClearHint();
        hasOpenedOnce = true;
        QuizManager.Instance.ShowQuiz(difficulty, () =>
        {
            completed = true;
            if (GameManager.Instance != null &&
                GameManager.Instance.RegisterSolvedMathChallenge(difficulty))
            {
                GameManager.Instance.AddScore(100);
                MathRunnerPlayerProfile.AwardMathMobility();
            }
        });
    }

    private void ClearHint()
    {
        if (!hintShowing) return;
        HUDController.Instance?.ClearStationHint();
        hintShowing = false;
    }

    private void OnDisable() => ClearHint();
}
