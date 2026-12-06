#if UNITY_ANDROID
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Android;
using UnityEngine;

namespace Mwm.Purchases.Bazaar
{
    internal sealed class BazaarBillingGradle : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 110;

        private static void AddGoogleMirror(string settingsPath)
        {
            const string mirror = "https://maven.aliyun.com/repository/google";
            string settings = File.ReadAllText(settingsPath);
            if (settings.Contains(mirror))
                return;

            string repository = $"maven {{ url '{mirror}' }}";
            string updated = System.Text.RegularExpressions.Regex.Replace(settings, @"(?m)^([ \t]*)google\(\)[ \t]*\r?$",
                match => match.Groups[1].Value + repository + "\n" + match.Value);
            if (updated == settings)
                updated += "\ndependencyResolutionManagement { repositories { " + repository + " } }\n";
            File.WriteAllText(settingsPath, updated);
        }

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string store = Environment.GetEnvironmentVariable("MWM_ANDROID_STORE");
            var defines = PlayerSettings.GetScriptingDefineSymbols(UnityEditor.Build.NamedBuildTarget.Android);
            var storefrontDefines = defines.Split(';').Select(define => define.Trim())
                .Where(define => define.StartsWith("STORE_", StringComparison.Ordinal)).ToArray();
            bool bazaar = store == null ? storefrontDefines.Length == 0 || storefrontDefines.Contains("STORE_BAZAAR")
                : store == "bazaar";
            if (!bazaar)
                return;
            AddGoogleMirror(Path.Combine(path, "..", "settings.gradle"));

            var sdk = UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages()
                .FirstOrDefault(package => package.name == "com.mwm.poolakey.unity");
            string bridgePath = sdk == null ? null : Path.Combine(sdk.resolvedPath, "Native~", "poolakey-release.aar");
            if (!File.Exists(bridgePath))
                throw new UnityEditor.Build.BuildFailedException("Install the MWM Poolakey Unity Bridge Git package before building.");
            string libs = Path.Combine(path, "libs");
            Directory.CreateDirectory(libs);
            File.Copy(bridgePath, Path.Combine(libs, "mwm-poolakey.aar"), overwrite: true);
            AppendOnce(Path.Combine(path, "build.gradle"),
                "dependencies { implementation(name: 'mwm-poolakey', ext: 'aar'); implementation 'com.github.cafebazaar.Poolakey:poolakey:2.0.0'; implementation platform('org.jetbrains.kotlin:kotlin-bom:1.9.10'); implementation 'org.jetbrains.kotlin:kotlin-stdlib-jdk7' }");
            AppendOnce(Path.Combine(path, "..", "settings.gradle"),
                "dependencyResolutionManagement { repositories { maven { url 'https://jitpack.io' } } }");
            AppendOnce(Path.Combine(path, "proguard-unity.txt"),
                "-keep class com.farsitel.bazaar.PoolakeyBridge** { *; }");
            AppendOnce(Path.Combine(path, "proguard-unity.txt"),
                "-keep class ir.cafebazaar.poolakey.entity.** { *; }");
        }

        private static void AppendOnce(string path, string text)
        {
            if (!File.Exists(path) || !File.ReadAllText(path).Contains(text))
                File.AppendAllText(path, "\n" + text + "\n");
        }
    }
}
#endif
