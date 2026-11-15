using UnityEngine;
using System.Collections.Generic;

// Ground only the cosmetic model; navigation and network transforms remain authoritative.
public sealed class ZombieGrounding : MonoBehaviour
{
    readonly RaycastHit[] hits = new RaycastHit[24];
    Transform owner;
    float soleOffset;
    bool calibrated;
    Transform leftFoot, rightFoot;
    float soleThickness;
    public void Configure(Transform root) { owner = root; calibrated = false; }
    void LateUpdate()
    {
        if (!calibrated)
        {
            float bottom = MeshBottom(transform);
            if (float.IsInfinity(bottom)) return;
            soleOffset = bottom - transform.position.y;
            var animator = GetComponentInChildren<Animator>();
            if (animator != null && animator.isHuman)
            {
                leftFoot = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
                rightFoot = animator.GetBoneTransform(HumanBodyBones.RightFoot);
                if (leftFoot != null && rightFoot != null)
                    soleThickness = Mathf.Min(leftFoot.position.y, rightFoot.position.y) - bottom;
            }
            calibrated = true;
        }
        if (TryGround(transform.position, owner, hits, out var ground))
        {
            var p = transform.position;
            float currentSole = leftFoot != null && rightFoot != null
                ? Mathf.Min(leftFoot.position.y, rightFoot.position.y) - soleThickness - transform.position.y
                : soleOffset;
            p.y = ground.point.y - currentSole + .005f;
            transform.position = p;
        }
    }
    public static bool TryGround(Vector3 position, Transform owner, RaycastHit[] buffer, out RaycastHit ground)
    {
        int count = Physics.RaycastNonAlloc(position + Vector3.up * 1.5f, Vector3.down, buffer, 5f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        ground = default; float distance = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            var h = buffer[i];
            if (owner != null && h.transform.IsChildOf(owner)) continue;
            if (h.collider.GetComponentInParent<ZombieAI>() != null || h.collider.GetComponentInParent<PlayerHealth>() != null) continue;
            if (h.normal.y < .45f || h.distance >= distance) continue;
            ground = h; distance = h.distance;
        }
        return distance < float.MaxValue;
    }
    public static float MeshBottom(Transform root)
    {
        float bottom = float.PositiveInfinity;
        var mesh = new Mesh(); var vertices = new List<Vector3>();
        foreach (var renderer in root.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            if (!renderer.enabled || renderer.sharedMesh == null) continue;
            renderer.BakeMesh(mesh, true); mesh.GetVertices(vertices);
            foreach (var v in vertices) bottom = Mathf.Min(bottom, renderer.transform.TransformPoint(v).y);
        }
        foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>())
            if (renderer.enabled) bottom = Mathf.Min(bottom, renderer.bounds.min.y);
        Destroy(mesh);
        return bottom;
    }
}
