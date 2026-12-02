// PLOP! 1.0.1 / 1.0.2 — the first ads-enabled Android builds (2026-12-02, publisher's decision to monetise with AdMob).
//   Unity -batchmode -quit -projectPath <PLOP> -executeMethod Plop.EditorTools.PlopAdsReleaseBuild.BuildAll
// Outputs under /Volumes/PLOP_DEV/Builds/ReleaseCandidate/Ads (never overwritten):
//   1.0.1 (101) closed testing: Google TEST ads only (PLOP_ADS_TEST) — testers never see or click live ads.
//   1.0.2 (102) store release:  the publisher's live AdMob units (PLOP_ADS_PRODUCTION).
// Both use the real AdMob app ID, consent via Google's UMP, and the published privacy link. They are signed with
// Unity's debug key only; the AABs are re-signed with the publisher's upload key outside Unity (jarsigner).

using System;
using System.IO;
using UnityEditor;

namespace Plop.EditorTools
{
    public static class PlopAdsReleaseBuild
    {
        const string Root = "/Volumes/PLOP_DEV/Builds/ReleaseCandidate/Ads";
        const string PrivacyDefine = "PLOP_PUBLISHED_PRIVACY_POLICY";

        static string FreshPath(string fileName)
        {
            Directory.CreateDirectory(Root);
            var path = Path.Combine(Root, fileName);
            if (File.Exists(path)) throw new IOException("Refusing to overwrite an existing build: " + path);
            return path;
        }

        static void BuildAndroid(string versionName, int versionCode, bool bundle, string label, string adsDefine)
        {
            PlopAdsBuild.ConfigureAdMobPublisherSettings();
            bool previous = EditorUserBuildSettings.buildAppBundle;
            PlopBuild.VersionNameOverride = versionName;
            PlopBuild.VersionCodeOverride = versionCode;
            try
            {
                EditorUserBuildSettings.buildAppBundle = bundle;
                var file = "PLOP-" + versionName + "-" + versionCode + "-" + label + "-debugsigned." + (bundle ? "aab" : "apk");
                PlopBuild.Build(BuildTarget.Android, FreshPath(file), BuildOptions.None, new[] { PrivacyDefine, adsDefine });
            }
            finally
            {
                EditorUserBuildSettings.buildAppBundle = previous;
                PlopBuild.VersionNameOverride = null;
                PlopBuild.VersionCodeOverride = null;
            }
        }

        [MenuItem("PLOP/Build/Ads Release/1.0.1 closed testing (test ads) — APK")]
        public static void BuildClosedTestApk() => BuildAndroid("1.0.1", 101, false, "testads", "PLOP_ADS_TEST");

        [MenuItem("PLOP/Build/Ads Release/1.0.1 closed testing (test ads) — AAB")]
        public static void BuildClosedTestBundle() => BuildAndroid("1.0.1", 101, true, "testads", "PLOP_ADS_TEST");

        [MenuItem("PLOP/Build/Ads Release/1.0.2 store release (live ads) — AAB")]
        public static void BuildProductionAdsBundle() => BuildAndroid("1.0.2", 102, true, "liveads", "PLOP_ADS_PRODUCTION");

        public static void BuildAll()
        {
            BuildClosedTestApk();
            BuildClosedTestBundle();
            BuildProductionAdsBundle();
        }
    }
}
