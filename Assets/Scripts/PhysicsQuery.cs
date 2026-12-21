using UnityEngine;

// Shared settings for allocation-free 2D overlap queries.
public static class PhysicsQuery
{
    // Same filter the legacy Physics2D.OverlapBoxAll / OverlapBoxNonAlloc used:
    // default raycast layers, triggers as set in the Physics2D settings, any depth.
    public static ContactFilter2D DefaultFilter()
    {
        ContactFilter2D filter = new ContactFilter2D { useTriggers = Physics2D.queriesHitTriggers };
        filter.SetLayerMask(Physics2D.DefaultRaycastLayers);
        return filter;
    }
}
