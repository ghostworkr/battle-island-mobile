using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class AndroidBuild
{
    public static void BuildAndroid()
    {
        const string scenePath = "Assets/Scenes/Main.unity";
        Directory.CreateDirectory("Assets/Scenes");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var camera = Camera.main;
        if (camera != null)
        {
            camera.transform.position = new Vector3(0f, 8f, -12f);
            camera.transform.rotation = Quaternion.Euler(25f, 0f, 0f);
        }

        var light = new GameObject("Directional Light");
        var directional = light.AddComponent<Light>();
        directional.type = LightType.Directional;
        directional.intensity = 1.1f;
        light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };

        PlayerSettings.productName = "Battle Island Mobile";
        PlayerSettings.companyName = "Battle Island";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.battleisland.mobile");
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

        var options = new BuildPlayerOptions
        {
            scenes = new[] { scenePath },
            locationPathName = "Build/BattleIslandMobile.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        Directory.CreateDirectory("Build");
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Android build failed: " + report.summary.result + " - " + report.summary.totalErrors + " errors");
        Debug.Log("APK created: " + options.locationPathName);
    }
}
