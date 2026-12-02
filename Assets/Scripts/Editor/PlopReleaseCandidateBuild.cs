// PLOP! — final release candidate builds (Claude takeover, 2026-12).
// Both outputs use the shipping configuration: advertising Disabled, release (non-development) player,
// and PLOP_PUBLISHED_PRIVACY_POLICY so Settings links to the live policy page.
// They are signed with Unity's debug key only. The AAB is re-signed with the publisher's upload key
// outside Unity (jarsigner), so no keystore password ever enters the project or the editor.

using System;
using System.IO;
using UnityEditor;

namespace Plop.EditorTools
{
    public static class PlopReleaseCandidateBuild
    {
        const string Root = "/Volumes/PLOP_DEV/Builds/ReleaseCandidate/FinalRelease";
        static readonly string[] Defines = { "PLOP_PUBLISHED_PRIVACY_POLICY" };

        static string FreshPath(string fileName)
        {
            var path = Path.Combine(Root, fileName);
            if (File.Exists(path))
                throw new IOException("Refusing to overwrite an existing build: " + path);
            return path;
        }

        /// Release APK for on-device checks (network observation, privacy link, offline play).
        [MenuItem("PLOP/Build/Final Release/Android APK (debug-signed, published privacy link)")]
        public static void BuildApk()
        {
            PlopAdsBuild.ConfigureAdMobTestSettings();
            bool previous = EditorUserBuildSettings.buildAppBundle;
            try
            {
                EditorUserBuildSettings.buildAppBundle = false;
                PlopBuild.Build(BuildTarget.Android,
                    FreshPath("PLOP-" + PlopBuild.ReleaseVersion + "-rc-debugsigned.apk"), BuildOptions.None, Defines);
            }
            finally { EditorUserBuildSettings.buildAppBundle = previous; }
        }

        /// Release AAB to be re-signed with the upload key for Google Play.
        [MenuItem("PLOP/Build/Final Release/Android App Bundle (debug-signed, published privacy link)")]
        public static void BuildBundle()
        {
            PlopAdsBuild.ConfigureAdMobTestSettings();
            bool previous = EditorUserBuildSettings.buildAppBundle;
            try
            {
                EditorUserBuildSettings.buildAppBundle = true;
                PlopBuild.Build(BuildTarget.Android,
                    FreshPath("PLOP-" + PlopBuild.ReleaseVersion + "-rc-debugsigned.aab"), BuildOptions.None, Defines);
            }
            finally { EditorUserBuildSettings.buildAppBundle = previous; }
        }

        /// Batch entry point: both artifacts from one editor session.
        public static void BuildBoth()
        {
            BuildApk();
            BuildBundle();
        }
    }
}
