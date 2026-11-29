# Development log

## 2026-11-29 · Sprint 05.04 · Closed-testing handoff

Rechecked bundle identity, signature and native packaging, passed 32 targeted tests, and prepared Play setup, website, store and tester materials. Production-ad routing still shares the rewarded unit. Documented a future private profile and kept the existing ads-disabled candidate.

## 2026-11-29 · Sprint 05.02–05.03 · Android-first readiness

Checked the existing ads-disabled candidates against release hashes, inspected APKs derived from the AAB and exercised offline campaign, settings and Daily Puzzle on Android. Prepared the publisher handoff, Android listing, closed-testing program and website deployment inputs. See the QA report and build manifest for device and distribution status.

## 2026-11-29 · Sprint 05.01 · Independent release audit

- Suppressed publisher identifier values in build logs and excluded developer mock ads from Release players.
- Rebuilt the ads-disabled mobile candidates, reviewed the local studio site, and prepared seven publication short-form cuts without the old release-date cards.
- Recorded the verification and publisher actions in `/Volumes/PLOP_DEV/ReleasePackage/FinalSprint05.01/`.

## 2026-11-28 · Pre-launch studio identity

Used **mun&chies studio** for the Settings credit, privacy draft, trailer copy, and local launch infrastructure. See [the pre-launch handoff](Documentation/PRELAUNCH_MASTER_HANDOFF.md).

Previous Unity scaffold, gameplay and visual foundation milestones are recorded
in the [historical development log](Documentation/DEVELOPMENT_LOG.md).

## 2026-11-21 · Phase 3 puzzle intelligence and progression

- Started from the visual foundation at `ee033b2` and tagged that commit
  `checkpoint/pre-puzzle-intelligence`.
- Shipped 10 authored tutorials and 90 seeded puzzles across four difficulty
  bands. Added graph-backed measures of coordination, required detours and
  settlement order, and rejection of one-wall variants.
- Reproduced all 100 boards byte-for-byte with seed `0x504C4F5021`. Strict
  verification passed on every board. See the
  [generation benchmark](Documentation/benchmarks/generation_benchmark_v2.md).
- Expanded Level Lab with filtered inspection, manual pack ordering and edits,
  guarded production saves, and generation of the ordered campaign.
- Added ID-based unlocks, completion and replay, plus an on-demand current-board
  hint and persistent 30/60 FPS selection. Legacy saves preserve access.
- The Android emulator exposed a directional tutorial line that conflicted
  with a verified hint after a detour. Changed that tutorial to explain the
  goal and regenerated the same boards with their original IDs.
- Final .NET and Unity EditMode each passed 92 tests. Unity PlayMode passed
  22, including all 100 boards through the controller. Android ARM64 IL2CPP
  built and the offline emulator verified hints, progression and replay.
- Restored the .NET harness project files to version control so a fresh
  checkout builds the same engine-free code and tests.

See [PROJECT_STATE.md](PROJECT_STATE.md) for verification and remaining device QA.

## 2026-11-21 · Phase 4 playable experience and visual production

- Started from `f5c5cac` and tagged it `checkpoint/pre-visual-production`.
  Confirmed the production scene in Unity and completed Level 1 by touch on
  the Android emulator with the Phase 3 APK.
- Reworked the board and animated jelly characters in the shared SDF atlas,
  added responsive Settings and completion controls, and introduced original
  synthesized effects and music. The core rules, solver and level catalog
  match the Phase 3 checkpoint.
- Fixed a board-sizing regression detected by PlayMode. The first simulator
  preview also exposed clipping in the new level-title font. Increased its
  layout space and added a glyph-generation assertion. Unity EditMode passed
  92/92, PlayMode passed 29/29, and .NET passed 92/92.
- The revised ARM64 iOS Simulator export built under Xcode 26.3. Captured
  Level 29 before and after its nine-move solution on iPhone 15 Pro Max.
  The screenshots show the level heading and the completion action.
- Confirmed the portrait layout at 750 × 1334 on iPhone SE. Android
  testing exposed slider anchors that stretched the thumbs over their
  labels at minimum volume. Fixed the geometry and reran Unity
  PlayMode (29/29).
- Built and verified the 44.6 MB Android development APK. Offline touch
  play, Hint, Undo, completion, Next Level and relaunch passed in the
  emulator. Both audio volumes and the 30 FPS cap persisted.
- Re-exported the final simulator player and built it in Xcode 26.3.
  Captured the finished HUD on iPhone 15 Pro Max and iPhone SE. The
  production scene reopened in Unity Play Mode at the saved Level 2.

## 2026-11-21 · Phase 5 visual overhaul and deadlock recovery

- Preserved Phase 4 at `checkpoint/pre-phase5` and created
  `feature/visual-overhaul-deadlocks`.
- Used the supplied portrait mockup and expression sheet to refit the play
  screen and bake directional depth into the tray, tiles, Pebbles, crescent
  Nests and jelly characters. Collected the comparison in
  [the visual gap analysis](Documentation/VISUAL_GAP_ANALYSIS.md).
- Generated exact deadlock proofs for every level from the same transition
  function that drives gameplay. Added proof-only recovery after settled
  movement and bounded, cancelable search for unknown states.
- Strict verification preserved all 100 production boards. The sidecar
  regenerated byte-for-byte. .NET and Unity EditMode passed 98 tests each,
  and Unity PlayMode passed 40.
- Verified portrait gameplay at 1080×1920, 1170×2532, 1440×3200 and
  720×1280 in the Android emulator. Level 8 reproduced the proof modal,
  and touch input verified its Undo, Restart and dismissal actions.
- Fixed a clipped completion heading found during visual QA. The final
  PlayMode run passed 40/40. The newly signed Android APK showed
  **Sweet Dreams!** and advanced to Level 30 from the completed Level 29.
- Xcode 26.3 built the Phase 5 ARM64 iOS compatibility player and ran the
  deadlock scenario on the iPhone 15 Pro Max simulator. Emulator pacing
  and remaining device checks are recorded in
  [the testing notes](Documentation/TESTING.md).

## 2026-11-22 · Phase 6 themed worlds and visual refinement

- Captured the existing portrait game in Unity and verified Level 8's
  recovery and Undo. Preserved Phase 5 as `checkpoint/pre-phase6`.
- Authored the five portrait environments and their world cards. Added
  data-defined chapter palettes, lighting, ambience and ranges.
- Added a reusable World picker and progress-based reveal, visible
  matching shapes, refined jelly lighting, interruptible Undo and the
  comfort settings. Kept progression keyed to existing level IDs.
- Verified all 100 production levels. .NET and Unity EditMode passed 98
  tests each. Unity PlayMode passed 51, including every chapter boundary.
- Verified the signed ARM64 Android APK, its 16 KB alignment and an
  offline Phase 5 upgrade. The previous campaign IDs survived the
  install. A subsequent cold launch retained the haptics and
  reduced-motion preferences.
- Exported and built the ARM64 simulator app in Xcode 26.3. Captured
  Moonlit Clouds and the proven Level 8 recovery screen on the iPhone
  15 Pro Max simulator. Profile data and device coverage are in the
  [testing notes](Documentation/TESTING.md).
- Verified touch progression from Cozy Nest into Dewdrop Garden.
  Checked locked-card behavior, replay and Resume in the World picker.
  Archived the live Android captures and Level 8 gameplay recording
  with the [Phase 6 previews](Documentation/Previews/Phase6/README.md).

## 2026-11-23/24 · Phase 7 game feel and mobile polish

- Verified the existing APK and all 100 levels before changing the
  game. Tagged `checkpoint/pre-phase7` and branched from `bd57c25`.
- Reproduced two gesture issues on the emulator and corrected the
  threshold and diagonal acceptance. Added one pending direction,
  interruption guards, separate collision reactions and stable
  visual retargeting.
- Added ten original tactile cues, five authored mono ambience loops
  and persistent master mute. The audio pool caps simultaneous one-shots
  at three and pauses when the app loses focus or suspends.
- Added a verified directional hint and recovery deduplication.
  Kept the five chapter ranges, gameplay and level JSON at the checkpoint.
- Strict catalog replay passed. .NET and Unity EditMode passed 98 tests
  each. Unity PlayMode passed 66. Level 100 had 87 board and backdrop
  draw calls in the Editor sample.
- Corrected idle rendering on the master mute tap and blocked input to
  disabled controllers. The full PlayMode suite passed again. Built and
  compacted the signed Android player while verifying every ZIP entry.
- Cold-launched the signed Android upgrade offline with the earned
  Level 3 progress. Repeated the input probes in the mobile player.
  The 48 px horizontal gesture moved once and the near-diagonal
  gesture left the move counter at zero.
- Verified recovery dismissal, both restore actions, compact portrait
  swipes, and campaign replay and Resume in the Android player.
  Level 3 survived backgrounding and screen wake. Master mute and
  unequal gains survived a cold launch.
- Xcode 26.3 built the ARM64 iOS Simulator player with the UIKit
  bridge. Verified four portrait captures on iPhone 15 Pro Max,
  including the large Moonlit Clouds board and the full recovery scrim.
- Archived the Android Level 8 gameplay and Level 20–21 transition
  recordings and the local diagnostics capture with the
  [Phase 7 previews](Documentation/Previews/Phase7/README.md).
- Recorded Android present intervals during and after the iOS build.
  The emulator fell short of sustained 60 FPS. Host conditions,
  distribution and PSS samples are recorded in the testing notes.

## 2026-11-24/25 · Phase 8 gameplay depth, rebalancing and main menu

- Resumed after Codex on `feature/puzzle-depth`. Read the handoff files and kept
  all Phase 7 work. Audited the shipped campaign with two player models:
  - A greedy player solved 72/100 levels.
  - 88 levels had no trap.
  - The rules were capable; the selection was not
    ([audit](Documentation/benchmarks/campaign_audit_phase7.md)).
- Added `PuzzleInsight`, `QualitySearch` and `CampaignPlan`. Rebuilt levels
  11–100 and a 60-puzzle daily pool through a parallel search, with a
  sequential re-check that must be identical.
  - A breather slot must score below the level before it. This fixed one
    inverted wave that the shipped-pack test caught.
  - The deadlock sidecar needed 600k states to cover every new board.
- Added `optimalMoves`, a strict-verifier check, and `PLOP.Meta`:
  - records and Perfect;
  - a Dream Dust wallet with one-time grants;
  - Daily Gift and Daily Schedule;
  - a cosmetics data model.
  - Slot-history migration keeps old saves.
- Added the main menu, the Home button, the compact moves/Perfect HUD, the
  completion result line, Perfect badges in the level list, the date subtitle
  for the Daily Puzzle, and wider small boards.
- PlayMode found that the menu counted as "open" during its fade-out, which
  blocked the first swipes. Fixed it so the menu counts as open only while it
  accepts input. Legacy tests now press PLAY first.
- Level Lab gained the insight panel and the campaign overview (filters,
  comparison, TSV export). Bench gained `--insights`.
- Verified: .NET 121, EditMode 121, PlayMode 74. Built the ARM64 dev APK and
  exercised it on the Android emulator. No phone was connected.
  - The menu, gift, daily puzzle, level list and completion card were captured
    in [Phase 8 previews](Documentation/Previews/Phase8/README.md).
  - Keyboard input that was already present on the emulator completed
    Levels 1–4. That progress was kept.

## 2026-11-25 · Phase 9 character system, cosmetics and Character Studio

- Verified that Phase 8 was complete and pushed. Tagged `checkpoint/pre-phase9`
  and branched `feature/character-studio`.
- Kept the existing SDF atlas and PlopView animation, and parameterized them
  by a cosmetic `CharacterLook`. Gameplay identity stays separate: the
  logical colour picks the body colour and match symbol, and the board
  supplies every position.
- Added the data-driven catalog, the collection, presets and atomic
  purchases in `PLOP.Meta`. Covered failed saves, torn writes and Phase 8
  migration with engine-free tests.
- Built the Character Studio, Studio entry and live mascots on the main
  menu, move effects, and the Editor Animation Lab, validator and capture
  tool.
- The rendered reference sheets showed problems that compiled code hid:
  - faces sorted under bodies in the tool;
  - Worried brows that read angry;
  - a square Star;
  - a thin Ribbon.
- The Android emulator showed more:
  - a Studio grid cut off on 20:9 screens;
  - a bow hidden by the Nest's match symbol when its Plop slept. Side
    accessories now sit on the upper left, and the validator enforces it.
- Unity's test runs restarted adb mid-capture. One stray tap unlocked the
  Dozy face on the emulator's test save, which also confirmed the
  two-tap unlock end to end.
- Verified: .NET 134, EditMode 134, PlayMode 89, validator 0 problems.
  Android ARM64 development APK on the emulator. iOS Simulator build in
  PROJECT_STATE.md.

## 2026-11-25 · Phase 10 puzzle evolution, mechanics, nine Worlds and the Dream Dust economy

- Branched `feature/puzzle-evolution` from the pushed Phase 9 work. Commits: core mechanics
  (`cdbf4c1`), campaign and World content (`0bcb01e`), Unity integration (`7a5a2ca`), Level Lab
  (`187785b`), Board decorations (`6adb871`), then docs and previews.
- Added Frost, Lava, Breeze fans and Loops inside `MoveRules.Apply`: the classic one-cell step, then
  per-Plop forced chains with a fixed precedence and a step budget. Failure is part of `GameState`,
  so Undo and Restart are exact. The solver skips failed states and the analyzer has one fail sink.
- Schema 2 levels carry `tiles` and `moveLimit`; classic levels still write schema 1 and keep their IDs.
- Extended `PuzzleInsight` and `QualitySearch` (v2) with mechanic use, hazard alternatives and
  relevance penalties. `ExpandedCampaign` builds 160 verified levels over nine Worlds in ~90 s:
  authored intros for each mechanic, generated slots, 13 reused Phase 8 puzzles and five Limited
  Moves challenges. Levels 64–160 all defeat the greedy player.
- Issues found while building the campaign: a single-Plop challenge target that could not be met
  (capped), an unreachable breather target (ramp lowered), and `VerifyProductionPack(levels, 160)`
  binding 160 to `maxStates` (now a named argument).
- Four new Worlds (Frosted Pond, Breezy Meadow, Ember Hollow, Prism Observatory) with generated
  backdrops, cards and ambience; the five original World IDs are kept. The first renders were too dark
  (Ember) and too faint (Frosted) for the HUD and were re-rendered.
- Game: mechanic art in the board atlas, queued forced-movement playback, "Oops! Too hot!" and "Out of
  moves!" cards with Undo and Restart, Limited Moves counter, 15-Dust verified hints charged once per
  board state, new reward values, Phase 8 save migration that never invents completions.
- Level Lab: mechanic tools, move limit, mechanic quality search, effect-resolution debugger and a
  forced-chain / loop-risk inspector. Character Studio: a Board tab with six board decorations.
- Eight PlayMode tests still assumed the 100-level campaign and five Worlds; they now read the
  campaign constants. The deadlock tests now find a shipped trap with the solver.
- The emulator caught what tests missed: the first APK showed an empty board because the scene
  still serialized the archived Pack 001 path. Fixed with the scene, a controller fallback and a
  regression test. Screenshots also led to showing the hint charge and fixing Board thumbnails.
- Verified: .NET 179, EditMode 179, PlayMode 100; strict production verification of Pack 002;
  Android ARM64 development APK on the emulator, including the Phase 9 save migration; iOS Simulator
  export built by Xcode 26.3 and run on the iPhone 15 Pro Max simulator.

## 2026-11-26 · Phase 11 gameplay mastery, campaign balancing, economy and QA

- Branched `feature/gameplay-mastery` from Phase 10 (tag `checkpoint/pre-phase11`). First
  checkpoint `297e632`; then the v2 campaign build, Daily pool, docs, builds and previews.
- Audit first: `PuzzleQuality` (decisions, coordination, settlement, mechanic removal test, planning
  depth, misleading choices, route efficiency, diversity) and `SimulatedPlayers` (Random, Greedy,
  Look-ahead 2/3, Limited-information, Optimal). `QualityAudit` writes per-level JSON and markdown for
  a pack. The Phase 10 baseline: mean quality 60.6, 14 levels solved by the greedy player, 27 shallow,
  3 with decorative mechanics, a Daily pool with no mechanics (`Documentation/Phase11/CAMPAIGN_AUDIT.md`).
- `BalancedCampaign` builds `PLOP_Pack_003`: 95 levels kept, 1 improved, 57 replaced, 7 authored
  (L2, L4, L6–L10). A–E learning stages per mechanic with acceptance floors, Frost moved to L6, eight
  Limited Moves challenges with slack +2 → +1 → 0. Mean quality 71.6, greedy solves 8.
- Build v2 judges a kept puzzle by its new slot (old 9 would have sat at 11 with quality 29). A first
  attempt shifted every search seed and made the pack worse; search seeds now carry their own
  `SeedVersion`, and late re-searches use a separate seed range, so only that slot changed.
- Changing a Move limit changes a level id. `PLOP_Pack_002_Order.json` lists `aliases` for boards whose
  rule only got looser; `MigrateFromRebalancedCampaign` carries completions, access and the resume level.
- `PLOP_Daily_002`: 20 classic puzzles kept, 40 new across Frost/Breeze/Lava/Loops tiers, gated by
  `DailySchedule.PickIndex` to mechanics the player has learned; the pick is stored per calendar day.
- Economy: `EconomySimulator` (Casual, Regular, Enthusiast, High-Hint over 200 runs). Casual players
  were refused a hint in 67 % of runs, so `HintPolicy` grants the first hint on a level free after two
  tries when Dust is short. Rewards and prices are unchanged.
- Readability: Loop pairs carry 1–6 pips as well as a tint; fan power pips are larger with a halo.
- Dev-only playtest recorder (`plop.debug.playtest`, CSV in persistent data, compiled out of release),
  `debugprefs.py playtest|pull-playtest`, `--playtest-summary`. Level Lab "Balance & quality" view with
  filters, players, similarity, a before/after pack comparison and export.
- New tests: campaign, economy, stability fuzz (damaged saves, long random sessions), playtest log,
  rebalanced-campaign migration and per-device layout (cells ≥ 44 pt).
- No human playtest and no physical device; see `Documentation/Phase11/KNOWN_ISSUES.md`.
- The emulator player-flow test found that Android's system Back did nothing anywhere. The first fix polled
  `Keyboard.current` and missed the first press after launch; it now runs through SwipeInput's Escape action.
  A stale Gradle `launcher-debug.apk` had been inflating every APK (Phase 10: 64 MB for 46 MB of content).
- Verified: .NET 200, EditMode 200, PlayMode 106; Pack_003 and Daily_002 strictly verified; Android
  ARM64 dev APK (46.5 MB) on the emulator, including the Phase 10 save migration and Level 155 solved by
  swipes; iOS Simulator export built by Xcode 26.3 and run on the iPhone 15 Pro Max simulator.

## 2026-11-26 · Phase 11.5 environmental art, advanced VFX and living Worlds

- Branched `feature/living-worlds` from Phase 11 (`3a92469`, tag `checkpoint/pre-phase11.5`). Presentation only:
  no rule, solver, level, price or UI-layout change; 0 levels modified.
- Audit first: mechanics were flat atlas sprites, Frost cells had per-cell borders, fans were static, portals had
  no transit, every World shared one tray/tile/pebble look and backgrounds were still images. Phase 11 APK
  measured on the emulator as the baseline (same protocol as after).
- Four unlit sprite shaders (Lava, Frost, Wind, Portal) with one shared material each; per-renderer data rides in
  the SpriteRenderer colour (`PlopShaders.Pack` compensates Unity's Linear conversion). `SurfaceConnectivity`
  gives connected Lava pools and border-free Frost areas. Atlas sprites remain the fallback.
- `BoardEnvironment` reacts to the Core trace BoardView already plays: slide trail and frost particles, fan gust
  and stretch, teleport shrink/swirl/reveal (blocked exit wobbles), Lava puff and surprised face before the
  unchanged failure card. `TraceTiming` compresses long chains; `Sync` clears all pending effects. Seven new
  synthesised cues through `PlopAudio`.
- World board materials (`BoardMaterials.json`): tray, tile and pebble painted per World on a worker thread, two
  atlases cached; Nests gained a recessed bed.
- Living Worlds: the first version was one full-screen ambient shader. Under the emulator's software renderer it
  dropped L35 from ~37 to 8.3 FPS, so it was rebuilt as small region quads plus one vertex-animated particle mesh
  (L35 back to ~31–40 FPS). Windmill sails moved from the painted backdrop into the animated region
  (`render_worlds.py` `sails=False` for the meadow).
- Visual Lab boards (dev-only), the editor-only Preview Window and capture tool. Lab 6 first put a Plop on a Loop,
  which the Core rejects (`InvalidLevelException`); redesigned.
- Verified: see PROJECT_STATE.md and Documentation/TESTING.md (Phase 11.5 results). Previews in
  `Documentation/Previews/Phase11_5/`. No physical device and no human playtest.

## 2026-11-26/27 · Phase 12–13, Final Sprint 01 and Final Sprint 02

- **Phase 12/13:**
  - RC1 hardening, plus the branding pack integration: a native splash built from the PNG layers (no video), the menu logo and review switches.
- **Sprint 01:**
  - Audit, content re-verification and the iOS launch colour.
  - Builds in `Builds/FinalSprint/01_ProductCompletion`. I confirmed they're free of Sprint 02 code by inspecting `global-metadata.dat`.
  - Handoff written: partial; the journey was folded into Sprint 02.
- **Sprint 02, audio P0:**
  - The audio code paths were fine, but the content was near-silent. Root cause in FINAL_SPRINT_02_HANDOFF.md.
  - Built `Tools/AudioSynth`, an offline deterministic synth (modal piano, kalimba, marimba, bells, FM celesta, flute, pad, Freeverb). It renders the music, ambience and effects.
  - Bugs found on the way:
    - Music loop seams were up to 25× the median step, because each render pass used a different seed. Fixed with the same seed per event.
    - Several effects sat below the speaker band; re-pitched.
    - Effect tails were truncated; auto fades added.
    - Ambience reverb didn't wrap; added a looped reverb.
- **Sprint 02, runtime:**
  - `PlopAudio` rewritten in place: buses, menu/gameplay context, `PlopLoopPlayer`, six voices, ducking, cancellable scheduled cues.
  - Settings: Effects and Ambience sliders and Restore Defaults; legacy prefs migrated.
- **In-build verification:**
  - The emulator's gRPC `streamAudio` needed the discovery file's `grpc.token`; the console token is rejected.
  - Measured −25.7 dBFS RMS in gameplay; mute is at the noise floor.
- **Localization:**
  - `Loc` with CLDR plurals and live relabelling through `LocalizedText`.
  - `LocalizationTests` caught a bare "Level" placeholder label with no key.
  - On device, Cyrillic renders through the OS fallback.
- **Polish:** menu dawn gradient and dream motes.
- Verified: see Documentation/TESTING.md (Final Sprint 02 results). Nobody has listened to the audio, and no physical device was used.

## 2026-11-27 · Final Sprint 04: AdMob integration, monetization architecture and privacy

- Branch `sprint/04-monetization` from tag `checkpoint/pre-sprint04` (`7a1ad5a`).
- **SDK:** Google Mobile Ads Unity plugin 11.7.0 (OpenUPM) with EDM 2.1.1.
  - Android: play-services-ads 25.5.0, UMP 4.0.0.
  - iOS: GMA 13.13.0 and UMP 3.1.0 as Swift packages.
- **Architecture:**
  - Engine-free rules in `Plop.Meta.Ads` (configuration, frequency policy, reward transactions, Disabled and Mock services).
  - A single SDK adapter assembly, `PLOP.Ads.AdMob`, behind a `PLOP_HAS_GMA` define constraint.
  - `PlopAds` coordinator: audio suspend and restore, mute, watchdog, lifecycle.
  - Glue in partial classes of the controller, HUD and menu.
- **Defaults:** ads are Disabled and Production is locked. Test builds use Google test units only, through the `PLOP_ADS_TEST` per-build define.
- **Bugs found on the emulator:**
  - The offer-card message did not wrap. Fixed.
  - When the SDK reported the interstitial closing before Unity regained focus, `TrySelectLevel` refused while suspended, leaving the player on the victory card. Fixed with a pending advance completed on resume, plus a PlayMode test.
- **iOS:** EDM's built-in CocoaPods auto-install ran unasked during the export and failed harmlessly (system Ruby is read-only). It is now disabled in the EDM settings. The SDKs come in via SPM, so CocoaPods is not needed.
- **Docs:** the App Privacy draft was corrected from the SDKs' own privacy manifests. The earlier hand-written guess had marked location and Device ID as "not linked".
- Verified: see Documentation/TESTING.md (Final Sprint 04 results) and Documentation/FINAL_SPRINT_04_HANDOFF.md. No physical device was used. No account, ID or agreement was created.

