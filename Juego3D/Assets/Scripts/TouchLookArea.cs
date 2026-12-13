using UnityEngine;
using UnityEngine.EventSystems;

public class TouchLookArea : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    int activePointer = int.MinValue;
    Vector2 previousPosition;

    public void OnPointerDown(PointerEventData eventData)
    {
        activePointer = eventData.pointerId;
        previousPosition = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (activePointer != eventData.pointerId) return;
        Vector2 current = eventData.position;
        TouchInputState.LookDelta += current - previousPosition;
        previousPosition = current;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (activePointer == eventData.pointerId) activePointer = int.MinValue;
    }
}
