using UnityEngine;
using UnityEngine.AI;

// Shared entrance approach for Solo and all co-op owners.
public static class PlayerArrival
{
    static Vector3 origin = new Vector3(27.94291f, .18f, -.733f);
    static Quaternion facing = Quaternion.Euler(0f, -90f, 0f);
    public static void Configure(Transform entrance)
    {
        facing = Quaternion.Euler(0f, -90f, 0f);
        Vector3 desired = entrance.position + Vector3.right * 22f;
        origin = NavMesh.SamplePosition(desired, out NavMeshHit hit, 5f, NavMesh.AllAreas)
            ? hit.position + Vector3.up * .1f : desired;
    }
    public static void Place(Transform player, int slot)
    {
        Vector3 desired = origin + facing * new Vector3((slot % 4 - 1.5f) * 1.6f, 0, 0);
        if (slot < 0) desired = origin;
        if (NavMesh.SamplePosition(desired, out NavMeshHit hit, 3f, NavMesh.AllAreas)) desired = hit.position + Vector3.up * .1f;
        var controller = player.GetComponent<CharacterController>();
        bool enabled = controller != null && controller.enabled;
        if (controller != null) controller.enabled = false;
        player.SetPositionAndRotation(desired, facing);
        if (controller != null) controller.enabled = enabled;
    }
}

