using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Built from the baked walkable map once per run; only the host chooses spawns.
public sealed class ZombieSpawnSampler
{
    readonly List<Vector3> inside = new List<Vector3>();
    readonly List<Vector3> outside = new List<Vector3>();
    readonly NavMeshPath path = new NavMeshPath();

    public ZombieSpawnSampler(Transform[] outdoorSeeds, Transform[] indoorSeeds)
    {
        AddSeeds(outdoorSeeds, outside);
        AddSeeds(indoorSeeds, inside);
        var mesh = NavMesh.CalculateTriangulation();
        int count = mesh.indices.Length / 3;
        if (count == 0) return;
        var areas = new float[count]; float total = 0;
        for (int i = 0; i < count; i++) {
            Vector3 a=mesh.vertices[mesh.indices[i*3]], b=mesh.vertices[mesh.indices[i*3+1]], c=mesh.vertices[mesh.indices[i*3+2]];
            total += Vector3.Cross(b-a,c-a).magnitude * .5f; areas[i]=total;
        }
        for (int attempt=0; attempt<1600 && inside.Count+outside.Count<240; attempt++) {
            int i=System.Array.BinarySearch(areas,Random.value*total); if(i<0)i=~i; i=Mathf.Min(i,count-1);
            Vector3 a=mesh.vertices[mesh.indices[i*3]], b=mesh.vertices[mesh.indices[i*3+1]], c=mesh.vertices[mesh.indices[i*3+2]];
            float u=Mathf.Sqrt(Random.value), v=Random.value;
            Vector3 p=(1-u)*a+u*(1-v)*b+u*v*c;
            if (!NavMesh.SamplePosition(p,out var hit,.3f,NavMesh.AllAreas)) continue;
            p=hit.position;
            if (!Clear(p,1.9f,.34f)) continue;
            bool roof=Physics.Raycast(p+Vector3.up*1.7f,Vector3.up,30f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            var pool=roof?inside:outside;
            if (pool.Count >= (roof?100:140) || pool.Exists(q=>(p-q).sqrMagnitude<9f)) continue;
            pool.Add(p);
        }
    }

    static void AddSeeds(Transform[] seeds,List<Vector3> pool)
    {
        if(seeds==null)return;
        foreach(var seed in seeds) if(seed!=null && NavMesh.SamplePosition(seed.position,out var hit,2f,NavMesh.AllAreas)) pool.Add(hit.position);
    }
    static bool Clear(Vector3 p,float height,float radius) => !Physics.CheckCapsule(p+Vector3.up*(radius+.08f),p+Vector3.up*(height-radius),radius,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);

    public bool TryChoose(bool boss,PlayerHealth[] players,bool networked,out Vector3 position)
    {
        // Alternate the preferred region randomly; fall back if that region has no safe point.
        bool indoorFirst=!boss && Random.value<.5f;
        Vector3 fallback=default; bool haveFallback=false;
        foreach(var pool in indoorFirst?new[]{inside,outside}:boss?new[]{outside}:new[]{outside,inside}) {
            if(pool.Count==0)continue;
            int start=Random.Range(0,pool.Count);
            for(int n=0;n<pool.Count;n++) {
                Vector3 p=pool[(start+n)%pool.Count];
                if(boss && Physics.Raycast(p+Vector3.up*1.7f,Vector3.up,30f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
                if(!Clear(p,boss?2.8f:1.9f,boss?.55f:.34f))continue;
                bool reachable=false, close=false, visible=false, nearby=false;
                foreach(var player in players) {
                    if(player==null || player.IsDead || !player.gameObject.activeInHierarchy || (networked && !player.IsSpawned))continue;
                    if((player.transform.position-p).sqrMagnitude<100f){close=true;break;}
                    if((player.transform.position-p).sqrMagnitude<=2025f)nearby=true;
                    if(!reachable && NavMesh.SamplePosition(player.transform.position,out var target,3f,NavMesh.AllAreas) && NavMesh.CalculatePath(p,target.position,NavMesh.AllAreas,path) && path.status==NavMeshPathStatus.PathComplete)reachable=true;
                    var camera=player.GetComponentInChildren<Camera>(true);
                    if(camera==null)continue;
                    var screen=camera.WorldToViewportPoint(p+Vector3.up);
                    if(screen.z>0 && screen.x>0 && screen.x<1 && screen.y>0 && screen.y<1 && !Physics.Linecast(camera.transform.position,p+Vector3.up,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))visible=true;
                }
                if(close || !nearby || !reachable)continue;
                if(!visible){position=p;return true;}
                if(!haveFallback){fallback=p;haveFallback=true;}
            }
        }
        position=fallback; return haveFallback;
    }
}
