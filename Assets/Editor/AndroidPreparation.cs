using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

public static class AndroidPreparation
{
    const string Report = "AndroidPreparation.txt";
    [MenuItem("DECAY/Prepare Android graphics")]
    public static void Prepare()
    {
        var paths = new HashSet<string>(AssetDatabase.GetDependencies("Assets/Hopital_main_map.unity", true));
        foreach(var guid in AssetDatabase.FindAssets("t:Texture2D", new[]{"Assets/Art/Weapons/Fennec","Assets/Resources"})) paths.Add(AssetDatabase.GUIDToAssetPath(guid));
        int count=0;
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach(var path in paths)
            {
                if(!path.StartsWith("Assets/"))continue;
                var importer=AssetImporter.GetAtPath(path) as TextureImporter;
                if(importer==null)continue;
                bool important=path.Contains("/UI/") || path.Contains("/Weapons/") || importer.textureType==TextureImporterType.Sprite || path.Contains("TextMesh");
                int cap=important?1024:512;
                importer.maxTextureSize=Mathf.Min(importer.maxTextureSize,cap);
                importer.textureCompression=TextureImporterCompression.Compressed;
                importer.compressionQuality=50;
                importer.isReadable=false;
                if(importer.mipmapEnabled) importer.streamingMipmaps=true;
                var android=importer.GetPlatformTextureSettings("Android");
                android.name="Android";android.overridden=true;android.maxTextureSize=cap;
                android.format=importer.DoesSourceTextureHaveAlpha()?TextureImporterFormat.ETC2_RGBA8:TextureImporterFormat.ETC2_RGB4;
                android.compressionQuality=50;android.crunchedCompression=false;
                importer.SetPlatformTextureSettings(android);
                AssetDatabase.WriteImportSettingsIfDirty(path);AssetDatabase.ImportAsset(path);count++;
            }
        }
        finally{AssetDatabase.StopAssetEditing();}
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToPortrait=false;PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
        PlayerSettings.Android.optimizedFramePacing=true;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{GraphicsDeviceType.OpenGLES3});
        EditorUserBuildSettings.buildAppBundle=false;
        AssetDatabase.SaveAssets();
        File.WriteAllText(Report,$"Prepared {count} textures. Environment cap 512; weapon/UI cap 1024; Android ETC2. ARM64 IL2CPP, landscape, GLES3.\n");
        Debug.Log("DECAY Android graphics preparation complete: "+count+" textures.");
    }
    [MenuItem("DECAY/Configure Android input")]
    public static void ConfigureInput()
    {
        var settings = new SerializedObject(Resources.FindObjectsOfTypeAll<PlayerSettings>()[0]);
        var input = settings.FindProperty("activeInputHandler");
        if(input == null) throw new Exception("Could not find active input backend setting.");
        input.intValue = 0; // The gameplay uses UnityEngine.Input and touch pointer handlers.
        settings.ApplyModifiedPropertiesWithoutUndo();
        foreach(var events in UnityEngine.Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsInactive.Include))
        {
            foreach(var module in events.GetComponents<UnityEngine.EventSystems.BaseInputModule>())
                if(!(module is UnityEngine.EventSystems.StandaloneInputModule)) UnityEngine.Object.DestroyImmediate(module);
            if(events.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>() == null) events.gameObject.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(events.gameObject.scene);
        }
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
        File.AppendAllText(Report,"Input: single legacy backend and matching touch/menu event module.\n");
    }
    [MenuItem("DECAY/Build Android test APK")]
    public static void Build()
    {
        Directory.CreateDirectory("Builds/Android");
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes=new[]{"Assets/Hopital_main_map.unity"}, locationPathName="Builds/Android/DECAY.apk",target=BuildTarget.Android,options=BuildOptions.CompressWithLz4HC });
        File.AppendAllText(Report,$"Build: {report.summary.result}; errors: {report.summary.totalErrors}; bytes: {report.summary.totalSize}\n");
        foreach(var step in report.steps) foreach(var message in step.messages) if(message.type==LogType.Error || message.type==LogType.Exception) File.AppendAllText(Report,message.content+"\n");
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Android APK build failed; see Unity Console.");
    }
}

