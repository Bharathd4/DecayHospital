
using UnityEngine;
using UnityEngine.EventSystems;

public class MobileLookAreaTouch : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler, IInitializePotentialDragHandler
{
    private static Vector2 lookDelta;
    private int activePointerId = int.MinValue;

    public void OnInitializePotentialDrag(PointerEventData eventData) { eventData.useDragThreshold = false; }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (activePointerId != int.MinValue) return;
        activePointerId = eventData.pointerId;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId)
            return;

        AddDelta(eventData.delta);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId == activePointerId)
        {
            activePointerId = int.MinValue;
        }
    }

    public static void AddDelta(Vector2 delta) { lookDelta += delta * (720f / Mathf.Max(1, Screen.height)) * AndroidControls.LookMultiplier; }

    public static Vector2 ConsumeLookDelta()
    {
        Vector2 result = lookDelta;
        lookDelta = Vector2.zero;
        return result;
    }

    private void OnDisable()
    {
        activePointerId = int.MinValue;
        lookDelta = Vector2.zero;
    }
}
