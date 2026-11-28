# PLOP! pre-launch handoff · mun&chies studio

Baseline: `83fb125` on `sprint/04-monetization`, initially clean. Continued on `release/prelaunch-master-production` using Unity 6000.3.29f1. Product version 1.0.0, build 100. The startup scene is verified against the build pipeline. The studio credit appears in Settings independent of Privacy Choices. The literal brand uses lowercase and an ampersand. Use `munchies-studio` for new paths and slugs with restricted characters. Preserve the existing YouTube channel name.

App identifier `com.plop.sleepypuzzle`, product name, save keys and storage settings are retained. Unity's internal company setting is retained to preserve compatibility with platform save paths. The credit uses the proper name verbatim in every locale.

- Private production package: `/Volumes/PLOP_DEV/ReleasePackage/PreLaunch/`
- Build logs and artifacts: `/Volumes/PLOP_DEV/Builds/FinalSprint/PreLaunch/`
- Site source and local output: `/Volumes/PLOP_DEV/munchies-studio/website/`. Run `python3 build.py` followed by `python3 -m http.server 8765 --bind 127.0.0.1 --directory dist` from the site directory.
- Marketing masters: `/Volumes/PLOP_DEV/Marketing/FinalSprint03/` and `/Volumes/PLOP_DEV/Marketing/FinalSprint03_1/`.
- Ads configuration, runtime behavior, consent and build entries: [AD_CONFIGURATION.md](Monetization/AD_CONFIGURATION.md). Mobile Ads Unity 11.7.0, Disabled by default, production compile gate false.
- Tests: `dotnet test DotNet/Plop.Tests/Plop.Tests.csproj` from the project root. Unity settings and QA entry points are in [TESTING.md](TESTING.md).
- The package contains store metadata, historical ad QA, open items, and publisher dependencies. Store, platform, media and privacy approvals are recorded there.
