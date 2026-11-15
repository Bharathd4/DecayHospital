using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Settings preparation only. This never starts a build.
[InitializeOnLoad]
public static class WindowsReadiness
{
    const string Request = "Library/PrepareWindows.request";
    static WindowsReadiness() { EditorApplication.delayCall += ApplyPending; }
    static void ApplyPending()
    {
        if (!File.Exists(Request)) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
        { EditorApplication.delayCall += ApplyPending; return; }
        File.Delete(Request);
        Prepare();
    }

    [MenuItem("DECAY/Prepare Windows Build Settings")]
    public static void Prepare()
    {
        try
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneWindows64)
                throw new InvalidOperationException("Switch to Windows x64 before preparing Windows settings.");
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.defaultIsNativeResolution = true;
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.runInBackground = true;
            PlayerSettings.usePlayerLog = true;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D11 });
            EditorUserBuildSettings.standaloneBuildSubtarget = StandaloneBuildSubtarget.Player;
            EditorUserBuildSettings.development = false;
            EditorUserBuildSettings.allowDebugging = false;
            EditorUserBuildSettings.connectProfiler = false;
            var windowsProfile = AssetDatabase.LoadAssetAtPath<UnityEditor.Build.Profile.BuildProfile>("Assets/Settings/Build Profiles/Windows.asset");
            var serializedProfile = new SerializedObject(windowsProfile);
            serializedProfile.FindProperty("m_Subtarget").intValue = (int)StandaloneBuildSubtarget.Player;
            serializedProfile.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(windowsProfile);

            var pc = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
            if (pc == null) throw new InvalidOperationException("PC render pipeline missing.");
            pc.renderScale = 1;
            pc.msaaSampleCount = 2;
            pc.supportsHDR = true;
            pc.shadowDistance = 35;
            pc.shadowCascadeCount = 2;
            pc.mainLightShadowmapResolution = 1024;
            pc.useAdaptivePerformance = false;
            var serializedPC = new SerializedObject(pc);
            serializedPC.FindProperty("m_SoftShadowsSupported").boolValue = true;
            serializedPC.FindProperty("m_AdditionalLightsPerObjectLimit").intValue = 2;
            serializedPC.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(pc);

            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/PC_Renderer.asset");
            foreach (var feature in renderer.rendererFeatures)
            {
                if (feature != null && feature.GetType().Name == "ScreenSpaceAmbientOcclusion")
                { feature.SetActive(true); EditorUtility.SetDirty(feature); }
            }
            renderer.SetDirty();
            EditorUtility.SetDirty(renderer);
            GraphicsSettings.defaultRenderPipeline = pc;
            int quality = Array.IndexOf(QualitySettings.names, "PC");
            if (quality < 0) throw new InvalidOperationException("PC quality level missing.");
            QualitySettings.SetQualityLevel(quality, true);
            QualitySettings.vSyncCount = 1;
            QualitySettings.lodBias = 1;
            QualitySettings.streamingMipmapsMemoryBudget = 512;
            AssetDatabase.SaveAssets();
            string report = "Windows settings prepared; no build started.\n" +
                "Target: " + EditorUserBuildSettings.activeBuildTarget + "\n" +
                "Subtarget: " + EditorUserBuildSettings.standaloneBuildSubtarget + " (" + (int)StandaloneBuildSubtarget.Player + ")\n" +
                "Graphics API: " + string.Join(", ", PlayerSettings.GetGraphicsAPIs(BuildTarget.StandaloneWindows64)) + "\n" +
                "Quality: " + QualitySettings.names[QualitySettings.GetQualityLevel()] + "\n" +
                "Display: " + PlayerSettings.fullScreenMode + "; native=" + PlayerSettings.defaultIsNativeResolution + "\n" +
                "Enabled scenes: " + string.Join(", ", EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path));
            File.WriteAllText("Library/WindowsReadiness.txt", report);
            Debug.Log(report);
        }
        catch (Exception ex)
        { File.WriteAllText("Library/WindowsReadiness.txt", "FAILED: " + ex); Debug.LogException(ex); }
    }
}
