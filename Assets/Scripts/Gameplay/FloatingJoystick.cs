using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Each finger stays assigned to its starting control, allowing simultaneous aim/movement.
public sealed class FloatingJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler, IInitializePotentialDragHandler
{
    public RectTransform ring, knob;
    int pointer=int.MinValue;
    Vector2 origin;
    const float Radius=64;
    public void OnInitializePotentialDrag(PointerEventData e){e.useDragThreshold=false;}
    public void OnPointerDown(PointerEventData e)
    {
        if(pointer!=int.MinValue)return;
        pointer=e.pointerId;
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform,e.position,e.pressEventCamera,out origin);
        ring.anchoredPosition=origin;ring.gameObject.SetActive(true);Move(e);
    }
    public void OnDrag(PointerEventData e){if(e.pointerId==pointer)Move(e);}
    void Move(PointerEventData e)
    {
        Vector2 p;RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform,e.position,e.pressEventCamera,out p);
        Vector2 v=Vector2.ClampMagnitude((p-origin)/Radius,1);
        knob.anchoredPosition=v*Radius;
        MobileInput.SetJoystick(v.magnitude<.12f?Vector2.zero:v.normalized*((v.magnitude-.12f)/.88f));
    }
    public void OnPointerUp(PointerEventData e){if(e.pointerId==pointer)Clear();}
    void Clear(){pointer=int.MinValue;MobileInput.SetJoystick(Vector2.zero);if(ring!=null)ring.gameObject.SetActive(false);}
    void OnDisable(){Clear();}
    void OnApplicationFocus(bool focus){if(!focus)Clear();}
}
