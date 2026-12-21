using UnityEngine;

// Orthographic 2D camera: snap once on scene start/respawn, then smooth-follow.
// Each map can opt into vertical following without modifying previous maps.
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(2f, 0f, 0f);
    public bool clampX = true;
    public float minX = -4f;
    public float maxX = 67f;
    public bool followY;
    public float minY = -1f;
    public float maxY = 1f;
    public float teleportSnapDistance = 14f;

    private float fixedY;
    private Transform lastTarget;
    private Vector3 velocity;
    private Vector3 appliedShake;   // V46: CombatFx camera kick, removed before following

    private void Awake() { fixedY = transform.position.y; }

    private Vector3 DesiredPosition()
    {
        float x = target.position.x + offset.x;
        if (clampX) x = Mathf.Clamp(x, Mathf.Min(minX, maxX), Mathf.Max(minX, maxX));
        float y = followY ? Mathf.Clamp(target.position.y + offset.y, minY, maxY) : fixedY + offset.y;
        return new Vector3(x, y, transform.position.z);
    }

    public void ConfigureHorizontal(Transform player, float worldY, float lookAhead)
    {
        target = player;
        followY = false;
        fixedY = worldY;
        offset = new Vector3(lookAhead, 0f, 0f);
        velocity = Vector3.zero;
        SnapToTarget();
    }

    public void SnapToTarget()
    {
        if (target == null) return;
        transform.position = DesiredPosition();
        velocity = Vector3.zero;
        lastTarget = target;
    }

    private void LateUpdate()
    {
        transform.position -= appliedShake;
        appliedShake = Vector3.zero;
        if (target == null) { lastTarget = null; return; }
        Vector3 desired = DesiredPosition();
        if (lastTarget != target || Vector2.Distance(transform.position, desired) > teleportSnapDistance)
        {
            SnapToTarget();
            return;
        }
        // SmoothDamp is framerate independent and avoids overshoot/jitter.
        float duration = 1f / Mathf.Max(0.1f, smoothSpeed);
        transform.position = Vector3.SmoothDamp(transform.position, desired,
            ref velocity, duration, Mathf.Infinity, Time.deltaTime);
        appliedShake = CombatFx.ShakeOffset;
        transform.position += appliedShake;
    }
}
