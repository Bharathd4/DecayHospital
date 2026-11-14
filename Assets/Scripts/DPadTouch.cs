
using UnityEngine;
using UnityEngine.EventSystems;

public class DPadTouch : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IDragHandler
{
    private RectTransform rectTransform;
    private int activePointerId = -1;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (activePointerId != -1) return;
        activePointerId = eventData.pointerId;
        UpdateDirection(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId == activePointerId)
            UpdateDirection(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId)
            return;

        ClearDirections();
        activePointerId = -1;
    }

    private void UpdateDirection(PointerEventData eventData)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint))
            return;

        float x = localPoint.x / (rectTransform.rect.width / 2f);
        float y = localPoint.y / (rectTransform.rect.height / 2f);

        ClearDirections();

        MobileInput.SetDirection(MobileDirection.Right, x > .18f);
        MobileInput.SetDirection(MobileDirection.Left, x < -.18f);
        MobileInput.SetDirection(MobileDirection.Up, y > .18f);
        MobileInput.SetDirection(MobileDirection.Down, y < -.18f);
    }

    private void ClearDirections()
    {
        MobileInput.SetDirection(MobileDirection.Up, false);
        MobileInput.SetDirection(MobileDirection.Down, false);
        MobileInput.SetDirection(MobileDirection.Left, false);
        MobileInput.SetDirection(MobileDirection.Right, false);
    }

    private void OnDisable()
    {
        ClearDirections();
        activePointerId = -1;
    }
}
