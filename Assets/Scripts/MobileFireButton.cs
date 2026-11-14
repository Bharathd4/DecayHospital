using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class MobileFireButton : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [Header("Connect your pistol shooting function here")]
    public UnityEvent onFire;
    private bool held;
    private int pointer = int.MinValue;
    public void OnDrag(PointerEventData data) { if (held && data.pointerId == pointer) MobileLookAreaTouch.AddDelta(data.delta); }

    private void Update()
    {
        if (!held) return;
        var loadout = PlayerHealth.FindLocalPlayer()?.GetComponent<PlayerLoadout>();
        if (loadout != null && loadout.SecondarySelected) loadout.FireSecondary();
    }
    private void OnDisable() { held = false; pointer = int.MinValue; }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (held) return;
        pointer = eventData.pointerId;
        held = true;
        PlayerHealth health = PlayerHealth.FindLocalPlayer();
        if (health == null || !health.CanAct) return;
        var loadout = health.GetComponent<PlayerLoadout>();
        if (loadout != null && loadout.SecondarySelected) { loadout.FireSecondary(); return; }
        if (health.IsSpawned)
        {
            if (CoOpPistolRaycast.LocalInstance != null)
                CoOpPistolRaycast.LocalInstance.Fire();
        }
        else
        {
            PistolRaycast pistol = health.GetComponentInChildren<PistolRaycast>(true);
            if (pistol != null) pistol.Fire();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != pointer) return;
        held = false; pointer = int.MinValue;
    }
}
