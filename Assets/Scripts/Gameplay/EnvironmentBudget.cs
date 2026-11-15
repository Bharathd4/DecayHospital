using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

// Visual-only distance budget. Collision and navigation remain active.
public sealed class EnvironmentBudget : MonoBehaviour
{
    readonly List<Renderer> vegetation=new List<Renderer>();
    readonly List<Vector3> positions=new List<Vector3>();
    readonly List<float> distances=new List<float>();
    float nextCheck;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot(){var go=new GameObject("Environment Visual Budget");DontDestroyOnLoad(go);go.AddComponent<EnvironmentBudget>();}
    void Awake(){SceneManager.sceneLoaded+=Loaded;}
    void OnDestroy(){SceneManager.sceneLoaded-=Loaded;}
    void Loaded(Scene scene,LoadSceneMode mode)
    {
        vegetation.Clear();positions.Clear();distances.Clear();
        bool mobile=Application.isMobilePlatform;
        foreach(var root in scene.GetRootGameObjects())
        {
            if(root.name!="Vegetation")continue;
            foreach(var renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                string name=renderer.name.ToLowerInvariant();
                bool groundCover=name.Contains("grass")||name.Contains("weed")||name.Contains("fern");
                float range=groundCover?(mobile?22:35):(mobile?60:120);
                vegetation.Add(renderer);positions.Add(renderer.bounds.center);distances.Add(range*range);
            }
        }
        foreach(var terrain in Terrain.activeTerrains)
        {
            if(!mobile){terrain.treeDistance=120;terrain.treeBillboardDistance=40;terrain.treeMaximumFullLODCount=20;terrain.detailObjectDistance=35;terrain.detailObjectDensity=.35f;terrain.heightmapPixelError=8;}
        }
        nextCheck=0;
    }
    void Update()
    {
        if(Time.unscaledTime<nextCheck)return;nextCheck=Time.unscaledTime+.5f;
        var player=PlayerHealth.FindLocalPlayer();if(player==null)return;
        Vector3 point=player.transform.position;
        for(int i=0;i<vegetation.Count;i++)if(vegetation[i]!=null)
            vegetation[i].forceRenderingOff=(positions[i]-point).sqrMagnitude>distances[i];
    }
}
