using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform knob;
    RectTransform area;
    int activePointer = int.MinValue;

    void Awake() { area = transform as RectTransform; }

    public void OnPointerDown(PointerEventData eventData)
    {
        activePointer = eventData.pointerId;
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (activePointer != eventData.pointerId || area == null || knob == null) return;
        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(area, eventData.position, eventData.pressEventCamera, out local)) return;
        Vector2 half = area.rect.size * 0.5f;
        Vector2 value = new Vector2(local.x / Mathf.Max(half.x, 1f), local.y / Mathf.Max(half.y, 1f));
        TouchInputState.Move = Vector2.ClampMagnitude(value, 1f);
        knob.anchoredPosition = TouchInputState.Move * Mathf.Min(half.x, half.y) * 0.58f;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (activePointer != eventData.pointerId) return;
        activePointer = int.MinValue;
        TouchInputState.Move = Vector2.zero;
        if (knob) knob.anchoredPosition = Vector2.zero;
    }

    void OnDisable()
    {
        TouchInputState.Move = Vector2.zero;
        activePointer = int.MinValue;
    }
}
