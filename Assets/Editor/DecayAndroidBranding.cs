using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Reapply through Unity's API, including adaptive icons, before Android packaging.
[InitializeOnLoad]
public sealed class DecayAndroidBranding : IPreprocessBuildWithReport
{
    public int callbackOrder => -1000;
    static DecayAndroidBranding(){EditorApplication.delayCall += ApplyWhenReady;}
    static void ApplyWhenReady()
    {
        if(EditorApplication.isCompiling || EditorApplication.isUpdating){EditorApplication.delayCall+=ApplyWhenReady;return;}
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        if(EditorUserBuildSettings.activeBuildTarget==BuildTarget.Android)Apply();
    }
    [MenuItem("DECAY/Apply Android Name and Icon")]
    public static void Apply()
    {
        const string path="Assets/Art/UI/DecayAppIcon.png";
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(icon==null)throw new BuildFailedException("DECAY launcher artwork missing: "+path);
        PlayerSettings.productName="Decay";
        int count=0;
        foreach(var kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android))
        {
            var slots=PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android,kind);
            foreach(var slot in slots)
            {
                for(int layer=0;layer<Math.Max(1,slot.minLayerCount);layer++)slot.SetTexture(icon,layer);
                count++;
            }
            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android,kind,slots);
        }
        if(count==0)throw new BuildFailedException("Android icon slots unavailable; check Android Build Support.");
        AssetDatabase.SaveAssets();
        System.IO.File.WriteAllText("Library/DecayAndroidBranding.txt","Product: "+PlayerSettings.productName+"\nExplicit Android icon slots: "+count+"\nArtwork: "+path+"\n");
        Debug.Log("Decay name and Android icons assigned ("+count+" slots).");
    }
    public void OnPreprocessBuild(BuildReport report){if(report.summary.platform==BuildTarget.Android)Apply();}
}
