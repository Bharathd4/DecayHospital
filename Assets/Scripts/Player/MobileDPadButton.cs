using UnityEngine;
using UnityEngine.EventSystems;

public class MobileDPadButton : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public MobileDirection direction;
    private int pointer = int.MinValue;
    public void OnPointerExit(PointerEventData eventData) { OnPointerUp(eventData); }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (pointer != int.MinValue) return;
        pointer = eventData.pointerId;
        MobileInput.SetDirection(direction, true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != pointer) return;
        pointer = int.MinValue;
        MobileInput.SetDirection(direction, false);
    }

    private void OnDisable()
    {
        pointer = int.MinValue;
        MobileInput.SetDirection(direction, false);
    }
}