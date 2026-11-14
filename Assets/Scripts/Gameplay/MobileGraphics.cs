using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Platform-specific graphics budgets; gameplay rules remain shared.
public sealed class MobileGraphics : MonoBehaviour
{
    static bool MobilePreset
    {
        get
        {
#if UNITY_ANDROID || UNITY_IOS
            return true;
#else
            return Application.isMobilePlatform;
#endif
        }
    }
    readonly List<Light> lights = new List<Light>();
    float nextUpdate;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot()
    {
        if (!MobilePreset) return;
        var obj = new GameObject("Low Graphics Budget");
        DontDestroyOnLoad(obj);
        obj.AddComponent<MobileGraphics>();
    }
    void Awake()
    {
        if (!MobilePreset) { enabled = false; return; }
        int quality = System.Array.IndexOf(QualitySettings.names, MobilePreset ? "Mobile" : "PC");
        QualitySettings.SetQualityLevel(Mathf.Max(0, quality), true);
        Application.targetFrameRate = MobilePreset ? 30 : 60;
        QualitySettings.vSyncCount = 0;
        if (Application.platform == RuntimePlatform.Android && Screen.height > 540)
            Screen.SetResolution(Mathf.RoundToInt(Screen.width * (540f / Screen.height)), 540, true);
        if (MobilePreset) QualitySettings.lodBias = .45f;
        SceneManager.sceneLoaded += Loaded;
    }
    void OnDestroy() { SceneManager.sceneLoaded -= Loaded; }
    void Loaded(Scene scene, LoadSceneMode mode)
    {
        lights.Clear();
        foreach (var light in FindObjectsByType<Light>())
            if (light.enabled && light.type != LightType.Directional && light.bakingOutput.lightmapBakeType != LightmapBakeType.Baked)
            { light.shadows = LightShadows.None; lights.Add(light); }
        foreach (var terrain in Terrain.activeTerrains)
        {
            terrain.heightmapPixelError = 12;
            terrain.detailObjectDistance = MobilePreset ? 0 : 45;
            terrain.detailObjectDensity = MobilePreset ? 0f : .4f;
            terrain.treeDistance = MobilePreset ? 50 : 100;
            terrain.treeBillboardDistance = 35;
            terrain.treeMaximumFullLODCount = 12;
            terrain.basemapDistance = 60;
        }
        foreach (var particles in FindObjectsByType<ParticleSystem>())
        {
            var main = particles.main;
            if (MobilePreset && main.loop) { particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); continue; }
            if (!main.loop) continue; // Preserve weapon feedback and impact bursts.
            main.maxParticles = Mathf.Min(main.maxParticles, MobilePreset ? 24 : 64);
            var emission = particles.emission;
            emission.rateOverTimeMultiplier *= .5f;
        }
        if (MobilePreset) foreach (var decal in FindObjectsByType<DecalProjector>()) decal.enabled = false;
        foreach (var camera in FindObjectsByType<Camera>()) ConfigureCamera(camera);
        nextUpdate = 0;
    }
    public static void ConfigureCamera(Camera camera)
    {
        if (camera == null || !MobilePreset) return;
        camera.allowHDR = false;
        camera.farClipPlane = Mathf.Min(camera.farClipPlane, MobilePreset ? 85f : 160f);
        var data = camera.GetComponent<UniversalAdditionalCameraData>();
        if (data != null) { data.renderPostProcessing = false; data.requiresColorTexture = false; data.requiresDepthTexture = false; }
    }
    void Update()
    {
        if (Time.unscaledTime < nextUpdate) return;
        nextUpdate = Time.unscaledTime + .5f;
        var player = PlayerHealth.FindLocalPlayer();
        if (player == null) return;
        var camera = player.GetComponentInChildren<Camera>();
        ConfigureCamera(camera);
        Vector3 position = player.transform.position;
        lights.RemoveAll(light => light == null);
        lights.Sort((a,b) => (a.transform.position-position).sqrMagnitude.CompareTo((b.transform.position-position).sqrMagnitude));
        for (int i=0; i<lights.Count; i++)
            lights[i].enabled = i < (MobilePreset ? 2 : 12) && (lights[i].transform.position-position).sqrMagnitude < Mathf.Pow(lights[i].range + 8f, 2f);
    }
}

