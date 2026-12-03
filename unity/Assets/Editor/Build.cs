using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NoName.EditorTools
{
    /// Baut das Spiel für den Browser. Aufruf aus der Kommandozeile:
    /// Unity -batchmode -quit -projectPath unity -executeMethod NoName.EditorTools.Build.WebGL -out ../build/unity-web -buildVersion abc123
    public static class Build
    {
        const string ScenePath = "Assets/Scenes/Main.unity";

        [MenuItem("No Name/Build WebGL")]
        public static void WebGL()
        {
            var outDir = Arg("-out") ?? "../build/unity-web";
            var version = Arg("-buildVersion") ?? DateTime.UtcNow.ToString("yyyyMMddHHmm");
            Configure(version);
            EnsureScene();
            var opts = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = outDir,
                target = BuildTarget.WebGL,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log("BUILD RESULT: " + report.summary.result + " size=" + report.summary.totalSize);
            if (Application.isBatchMode) EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }

        static void Configure(string version)
        {
            PlayerSettings.companyName = "Denis";
            PlayerSettings.productName = "No Name";
            PlayerSettings.bundleVersion = version;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.WebGL.template = "PROJECT:NoName";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true; // GitHub Pages schickt keine Gzip-Kopfzeilen
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
            PlayerSettings.WebGL.dataCaching = false; // eigene Versionierung über ?v=
            PlayerSettings.WebGL.initialMemorySize = 64;
            PlayerSettings.WebGL.showDiagnostics = false;
            PlayerSettings.runInBackground = false;
            PlayerSettings.SetManagedStrippingLevel(UnityEditor.Build.NamedBuildTarget.WebGL, ManagedStrippingLevel.Medium);
            PlayerSettings.SplashScreen.show = false;
        }

        static void EnsureScene()
        {
            if (File.Exists(ScenePath)) return;
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        static string Arg(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (var i = 0; i + 1 < args.Length; i++)
                if (args[i] == name) return args[i + 1];
            return null;
        }
    }
}
