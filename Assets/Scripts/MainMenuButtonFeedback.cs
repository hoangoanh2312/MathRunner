using UnityEngine;
using UnityEngine.EventSystems;

// Soft hover/focus and press animation; buttons remain regular editable Unity UI Buttons.
[RequireComponent(typeof(RectTransform))]
public sealed class MainMenuButtonFeedback : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler,
    IPointerUpHandler, ISelectHandler, IDeselectHandler
{
    public float focusScale = 1.055f;
    private bool selected;
    private bool pressed;
    private RectTransform rect;
    private void Awake() { rect = (RectTransform)transform; }
    private void OnEnable() { if (rect == null) rect = (RectTransform)transform; }
    private void Update()
    {
        float target = pressed ? 0.965f : selected ? Mathf.Max(1f, focusScale) : 1f;
        rect.localScale = Vector3.Lerp(rect.localScale, Vector3.one * target, Time.unscaledDeltaTime * 14f);
    }
    public void OnPointerEnter(PointerEventData data) { selected = true; }
    public void OnPointerExit(PointerEventData data) { selected = false; pressed = false; }
    public void OnPointerDown(PointerEventData data) { pressed = true; }
    public void OnPointerUp(PointerEventData data) { pressed = false; }
    public void OnSelect(BaseEventData data) { selected = true; }
    public void OnDeselect(BaseEventData data) { selected = false; pressed = false; }
}
