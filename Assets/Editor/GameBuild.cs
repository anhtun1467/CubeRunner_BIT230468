using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class GameBuild
{
    [MenuItem("Cube Runner/Build Windows")]
    public static void Windows() => Build(BuildTarget.StandaloneWindows64, "Build/Windows/CubeRunner.exe");

    [MenuItem("Cube Runner/Build Android APK")]
    public static void Android()
    {
        EditorUserBuildSettings.buildAppBundle = false;
        Build(BuildTarget.Android, "Build/Android/CubeRunner.apk");
    }

    static void Build(BuildTarget target, string output)
    {
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(output));
        var report = BuildPipeline.BuildPlayer(new[] {"Assets/Scenes/Menu.unity", "Assets/Scenes/Level1.unity"}, output, target, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("Build failed: " + report.summary.result);
        Debug.Log("Build completed: " + output);
    }
}
