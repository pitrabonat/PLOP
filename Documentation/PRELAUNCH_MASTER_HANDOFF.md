# PLOP! pre-launch handoff · mun&chies studio

**Current Android closed-testing handoff (Sprint 05.04).** Start with `/Volumes/PLOP_DEV/ReleasePackage/FinalSprint05_04/GOOGLE_PLAY_SETUP_GUIDE.md` and the manifest in the same folder. The local AAB is debug signed. Track start and production access depend on eligible publisher verification. AdMob remains disabled and independent of the closed test.

Baseline: `83fb125` on `sprint/04-monetization`, initially clean. Continued on `release/prelaunch-master-production` using Unity 6000.3.29f1. Product version 1.0.0, build 100. The startup scene is verified against the build pipeline. The studio credit appears in Settings independent of Privacy Choices. The literal brand uses lowercase and an ampersand. Use `munchies-studio` for new paths and slugs with restricted characters. Preserve the existing YouTube channel name.

App identifier `com.plop.sleepypuzzle`, product name, save keys and storage settings are retained. Unity's internal company setting is retained to preserve compatibility with platform save paths. The credit uses the proper name verbatim in every locale.

- Private production package: `/Volumes/PLOP_DEV/ReleasePackage/PreLaunch/`
- Build logs and artifacts: `/Volumes/PLOP_DEV/Builds/FinalSprint/PreLaunch/`
- Site source and local output: `/Volumes/PLOP_DEV/munchies-studio/website/`. Run `python3 build.py` followed by `python3 -m http.server 8765 --bind 127.0.0.1 --directory dist` from the site directory.
- Marketing masters: `/Volumes/PLOP_DEV/Marketing/FinalSprint03/` and `/Volumes/PLOP_DEV/Marketing/FinalSprint03_1/`.
- Ads configuration, runtime behavior, consent and build entries: [AD_CONFIGURATION.md](Monetization/AD_CONFIGURATION.md). Mobile Ads Unity 11.7.0, Disabled by default, production compile gate false.
- Tests: `dotnet test DotNet/Plop.Tests/Plop.Tests.csproj` from the project root. Unity settings and QA entry points are in [TESTING.md](TESTING.md).
- The 2026-11-29 baseline passed 225 EditMode and 181 PlayMode tests. The focused ad suite passed 20 tests after the Android rewarded timeout change, and the engine-free suite passed 225 tests. The initial official demo ad displayed its reward screen but sent Unity a timeout and the wallet did not change. The current adapter preserves the real earned callback through this specific Android timeout and releases the presentation via the bounded watchdog. The patched Android emulator run paid exactly once (107 to 122) and retained 122 after relaunch. It did not reproduce the native timeout. The earlier Sprint 04 iOS test build displayed the consent form and paid 0 to 15 after one official demo ad on an iPhone 17 simulator. The clean iOS Xcode export of the branded baseline compiled unsigned with Xcode 26.3. See the package QA evidence for exact paths and build revisions.

- The iOS resolver uses the project’s Swift Package Manager settings in `ProjectSettings/ExternalDependencyManagerResolverSettings.asset` and `ProjectSettings/GvhProjectSettings.xml`. The first export attempted CocoaPods setup as a resolver side effect. The install process was stopped and the resolver was set to Swift Package Manager only.
- The package contains store metadata, historical ad QA, open items, and publisher dependencies. Store, platform, media and privacy approvals are recorded there.
