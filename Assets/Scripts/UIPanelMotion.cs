using UnityEngine;

// Short unscaled entrance works while gameplay is paused.
public sealed class UIPanelMotion : MonoBehaviour
{
    private float elapsed;
    private CanvasGroup group;
    private void Awake() { group=gameObject.AddComponent<CanvasGroup>(); }
    private void OnEnable() { elapsed=0f; transform.localScale=Vector3.one*.96f; if(group!=null) group.alpha=0f; }
    private void Update()
    {
        elapsed+=Time.unscaledDeltaTime;
        float t=Mathf.Clamp01(elapsed/.18f); float eased=1f-(1f-t)*(1f-t);
        transform.localScale=Vector3.one*Mathf.Lerp(.96f,1f,eased);
        if(group!=null) group.alpha=eased;
    }
}
