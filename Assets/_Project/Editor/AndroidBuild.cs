using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace DuAnMa.Editor
{
    // Build APK thu nghiem bang dong lenh, khong sua ProjectSettings.
    // Unity.exe -batchmode -quit -buildTarget Android -executeMethod DuAnMa.Editor.AndroidBuild.Development -apk <duong dan>
    public static class AndroidBuild
    {
        public static void Development()
        {
            string apk = ReadArgument("-apk");
            string[] scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();
            if (scenes.Length == 0)
            {
                throw new InvalidOperationException("Build Profiles chua bat scene nao.");
            }

            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(apk)));
            EditorUserBuildSettings.buildAppBundle = false;
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = apk,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.Development,
            });

            // Nem loi de Unity tra ma thoat khac 0 trong batchmode.
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Build {report.summary.result}, {report.summary.totalErrors} loi.");
            }

            Debug.Log($"AndroidBuild: {apk}, version code {PlayerSettings.Android.bundleVersionCode}, " +
                      $"scene {string.Join(", ", scenes)}");
        }

        private static string ReadArgument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, name);
            if (index < 0 || index + 1 >= args.Length || args[index + 1].StartsWith("-", StringComparison.Ordinal))
            {
                throw new ArgumentException($"Thieu tham so {name}.");
            }

            return args[index + 1];
        }
    }
}
