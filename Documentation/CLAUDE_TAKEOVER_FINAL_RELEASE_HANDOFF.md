# PLOP! — Claude Code takeover · final release handoff

**mun&chies studio · PLOP! — Sleepy Puzzle · Android first · 2026-12-02**

Private evidence package: `/Volumes/PLOP_DEV/ReleasePackage/ClaudeTakeover/` (open `Launch_Readiness.html`).

## Summary

The Android upload bundle is built and signed by the publisher with the upload key. It is also verified. The developer website and the approved PLOP! privacy policy are live.

Nothing has been uploaded to Google Play. No declaration has been submitted and no money has been spent. Commercial advertising stays off.

## Website

| Item | Status |
|---|---|
| Host | Firebase Hosting, project `munchies-studio` (number 342119799857), Spark plan, no billing |
| Home | https://munchies-studio.web.app/ |
| PLOP! page | https://munchies-studio.web.app/games/plop/ (trailer at `/media/trailer.mp4`) |
| Support | https://munchies-studio.web.app/support/ · munchies01support@gmail.com (approved by the owner) |
| Privacy policy | https://munchies-studio.web.app/privacy/plop/ (owner-approved on 2026-12-02, effective 2 December 2026) |
| Indexing | Allowed. `robots.txt` has Allow and a sitemap, and no page has `noindex`. |
| app-ads.txt | 404 by design: no genuine AdMob seller record exists yet |
| Source | `/Volumes/PLOP_DEV/munchies-studio/website` (`build.py`, not a Git repo). The policy source is `ClaudeTakeover/PRIVACY_POLICY_PLOP_APPROVED.txt` (sha256 `6c15bf57…aebfd`). |

The 404 that the site returned before was Firebase's default "Site Not Found" page: nothing had ever been deployed.

The personal `.ch` domain and its DNS were not touched.

## Upload bundle

| Item | Value |
|---|---|
| File | `/Volumes/PLOP_DEV/Builds/ReleaseCandidate/FinalRelease/PLOP-1.0.0-upload-signed.aab` |
| Size / SHA-256 | 53,210,190 bytes · `826a56d138d837e1ac9270001ebe5bb8cfd12f842290326e501dd29d922d349b` |
| Signing | Upload key `/Volumes/PLOP_DEV/Signing/plop-upload.jks` (alias `plop-upload`, RSA 4096, CN=Ihor Borysenko, O=munchies studio, C=UA). Cert SHA-256 `D4:84:EE:7F:91:26:65:9A:AE:E6:D4:03:45:82:7B:39:50:81:E8:11:4B:7C:F3:8E:A7:68:C5:6A:36:73:B3:FF`. Backup on the SanDisk at `BACKUP (DO NOT DELETE)/PLOP signing key/`. The password was typed by the owner at jarsigner's prompt and was never stored. |
| Package / versions | `com.plop.sleepypuzzle` · 1.0.0 (100) · compile 36 · target 36 · min 26 |
| ABI / 16 KB | arm64-v8a only. All 7 native libraries have 16,384-byte LOAD alignment and are congruent. |
| Release checks | Not debuggable. `wait-for-native-debugger=0`. No dev-only types (PlopDiagnostics, BrandingReview, VisualLab, MockAdService, PLOP_ADS_TEST). No credential-like files. Settings privacy URL compiled in. |
| Validation | `jarsigner -verify` passed; `bundletool validate` passed (1.17.2) |
| Source | Build entry point `Plop.EditorTools.PlopReleaseCandidateBuild.BuildBoth`, built 2026-12-02 00:30–00:45 from HEAD `8fa3cf6` plus the uncommitted Sprint 05.04.3 changes. Those changes are committed together with this handoff. |
| Unsigned twin | `PLOP-1.0.0-rc-debugsigned.aab` and `.apk` (Unity debug key; the APK was used for the device tests) |

Full report: `ClaudeTakeover/AAB_VERIFICATION.json` and `ClaudeTakeover/VERIFIED_BUILD_MANIFEST.json`.

## Tests

Targeted regression, 2026-12-02, run against the committed source:

| Suite | Result |
|---|---|
| .NET engine-free suite (`DotNet/Plop.Tests`) | **225 / 225 passed** |
| Unity PlayMode `Sprint04AdsTests` (ads modes, reward one-time keys, privacy choices, Settings "Privacy policy" button) | **20 / 20 passed** |

The results are in `ClaudeTakeover/Tests/`. The prior full regression (EditMode 225 and PlayMode 182) is from Sprint 05.01 and was not re-run.

### Network test

Run on the release APK on an API 37 arm64 emulator. Details: `ClaudeTakeover/NetworkTest/NETWORK_TEST_REPORT.md`.

- The game's UID 10232 sent and received **0 bytes** during start-up, gameplay and Settings.
- The Google Mobile Ads SDK and UMP never initialised.
- The whole-emulator DNS capture shows only Android system hosts.
- The privacy button sends a VIEW intent to Chrome for the live policy URL.
- Airplane-mode cold start and play work.
- Existing progress (107 stars, Level 19) survived the upgrade.

## Play Console readiness

Drafted in `ClaudeTakeover/PLAY_CONSOLE_FIELDS_DRAFT.md` from existing assets and evidence. Nothing has been entered.

| Field | Prepared answer |
|---|---|
| Website / Privacy / Email | see Website above |
| Listing | `FinalSprint05_04/FINAL_STORE_METADATA.md`, with graphics in `FinalSprint05_04/Google_Play/Graphics/` |
| Ads | "No ads" |
| App access | "All functionality available" |
| Data safety | "No data collected or shared" |
| Content rating | Questionnaire guidance included |
| Target audience | **Publisher decision.** Choosing under-13 triggers the Families policy. |
| Advertising ID | **Publisher decision.** The manifest has AD_ID from the bundled SDK. Either declare it, or remove the permission and rebuild. |
| Trader status | **Publisher's own legal declaration** |

## Closed testing

Not started. The publisher creates the closed track, uploads the AAB, accepts Play App Signing and invites real testers. Use the existing tester documents in `FinalSprint05_04/` (`TESTER_INVITATIONS.md`, `TESTER_FEEDBACK_FORM.md`, `TESTING_PROGRESS_TRACKER.csv`).

No testers or opt-ins exist. None were invented.

## Remaining dependencies (publisher)

1. Confirm versionCode 100 is unused in Play Console.
2. Choose the AD_ID declaration and the target audience.
3. Complete the Trader status, Data safety, content rating and App content forms.
4. Upload the AAB to a closed track and accept Play App Signing.
5. Recruit 15–20 real testers for the required participation period, then apply for production access.
6. Run physical-device QA on at least one real Android phone.
7. Later: the AdMob app record and `app-ads.txt`, then a separate ads-enabled update with a new policy version.
8. iOS needs a Mac with Xcode and the Apple Developer Program, which has not been purchased.

## Machine notes

- Codex's work folders under `~/Documents/Codex` are being moved into PLOP_DEV under `MovedFromMac/`, with symlinks left at the old paths. The move log is `MovedFromMac/MOVE_LOG.txt`.
- The PLOP_DEV image lives on the SanDisk, which runs at USB 2.0 speed. It is an APFS image that Windows cannot read.
- To continue development on Windows, install Unity 6000.3.29f1 with Android Build Support. Then clone this repository and copy the upload keystore from the SanDisk backup folder.
