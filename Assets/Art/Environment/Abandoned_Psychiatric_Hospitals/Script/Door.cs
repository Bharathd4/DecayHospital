
using UnityEngine;

public class Door : MonoBehaviour
{
    public float smooth = 2f;
    public float DoorOpenAngle = 90f;
    [SerializeField] private bool startsOpen;

    private bool open;
    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool initialized;

    private void Awake() => Initialize();

    private void Initialize()
    {
        if (initialized) return;
        initialized = true;
        closedRotation = transform.localRotation;
        openRotation = startsOpen ? closedRotation : closedRotation *
            Quaternion.Euler(0f, DoorOpenAngle, 0f);
        open = startsOpen;
    }

    private void Update()
    {
        if (!open)
            return;

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            openRotation,
            Time.deltaTime * smooth
        );
    }

    public void OpenAutomatically()
    {
        Initialize();
        open = true;
    }

    public static void OpenAllDoors()
    {
        Door[] doors = FindObjectsByType<Door>();

        foreach (Door door in doors)
        {
            door.OpenAutomatically();
        }

        Debug.Log("All hospital doors opened: " + doors.Length);
    }
}
