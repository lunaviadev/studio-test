using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Prototype.EditorTools
{
    public static class WindowsBuild
    {
        public const string OutputPath = "Builds/Windows/AbilityPrototype.exe";

        [MenuItem("Tools/Prototype/Build Windows 64-bit")]
        public static void Build()
        {
            PlayerSettings.productName = "Ability Prototype";
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;

            var options = new BuildPlayerOptions
            {
                scenes = new[] { PrototypeSceneBuilder.ScenePath },
                locationPathName = OutputPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary s = report.summary;
            if (s.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Windows build failed: {s.result}, {s.totalErrors} error(s).");

            Debug.Log($"[WindowsBuild] Built {OutputPath} ({s.totalSize / (1024 * 1024)} MB) in {s.totalTime.TotalSeconds:F0}s.");
        }
    }
}
