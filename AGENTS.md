# PLOP! development

Use **mun&chies studio** verbatim in visible branding. Use `munchies-studio` for new technical paths and slugs requiring ASCII-safe punctuation. Preserve the existing YouTube channel name.

Read [PROJECT_STATE.md](PROJECT_STATE.md) before changing the project. Use
[CLAUDE.md](CLAUDE.md) for the shared engineering conventions, exact Unity version,
mounted volume paths, and build commands. [ARCHITECTURE.md](ARCHITECTURE.md)
describes the system boundaries and [DEVELOPMENT_LOG.md](DEVELOPMENT_LOG.md) records milestones.

- Work in the existing checkout at `/Volumes/PLOP_DEV/Unity/Projects/PLOP`.
  Inspect the Git branch and working tree before editing. Preserve unrelated edits.
  Have one coding agent modify the working tree at a time.
- Keep Core, Solver and Generation free of UnityEngine. Engine, solver and tools
  use `MoveRules.Apply`. Generate and verify content offline. Regenerate the
  deadlock sidecar when rules, state encoding or campaign geometry change.
  Show recovery only for an exact offline proof or a completed solver search.
- Preserve rounded Soft Toy Minimalism and use the existing palette, SDF shapes,
  and event-driven views for new interface elements. Put cosmetic chapter
  mapping in `Resources/Worlds` and derive unlocks from saved level IDs.
  Keep non-color matching cues readable and honor reduced motion.
  Use PLOP → Play Game to preview the production gameplay scene in the Editor.
- Keep puzzle quality measurable: new or rebuilt levels must pass `PuzzleInsight`
  and `PuzzleQuality` floors (see `CampaignQualityTests`, `Phase11CampaignTests`), store a verified
  `optimalMoves`, and keep IDs of unchanged puzzles. The shipped campaign is `PLOP_Pack_003` (160 levels,
  built deterministically by `Bench --balanced`); Packs 001/002 are archived and only read for save
  migration and comparison. A Move-limit change is a new id; add an alias only when the rule got looser.
  Never reset saves silently, and never mark a changed puzzle complete. Audit with
  `Bench --quality-audit` or Level Lab → Balance & quality before and after content changes.
- Mechanics (Frost, Lava, Breeze, Loops) live only in `MoveRules.Apply` with the documented precedence
  (GAME_RULES.md). Forced movement must stay bounded: run Level Lab → Inspect chains or
  `ForcedChainInspector` on new content. Lava failure and Limited Moves end the attempt without penalty;
  Undo and Restart always recover.
- Dream Dust grants and hint spends are one-time keys written atomically. A hint is charged only after a
  verified route for the unchanged board (`HintPolicy`: after two tries the first hint on a level is free
  once when Dust is short). Keep rewards small and cosmetic: no real-money purchases. Rerun
  `Bench --economy` after changing rewards or prices.
- Advertising (Sprint 04, see Documentation/Monetization/AD_CONFIGURATION.md):
  - Only `PLOP.Ads.AdMob` may reference `GoogleMobileAds.*` (enforced by `Sprint04AdsTests`). Rules live
    engine-free in `Plop.Meta.Ads`; the game talks to `PlopAds` only.
  - Default mode is Disabled. Test mode uses Google's official test unit IDs only. Never commit a real
    AdMob app or unit ID, never flip `AdConfiguration.ProductionUnlocked`, never set an audience, create ad
    accounts or accept ad terms: those are publisher decisions.
  - Never loosen the interstitial floors (`AdConfiguration.Validate`), never show an ad during a level, in
    the first 10 levels, on resume or without the player pressing Next. Rewarded ads stay voluntary, with an
    equal "No, thanks", and pay only on the SDK reward event through `RewardTransactionService` (one-time
    wallet keys). Banners, app-open, rewarded-interstitial and native ads are out of scope.
  - Do not re-enable EDM's CocoaPods auto-install; iOS SDKs come in via Swift Package Manager.
  - No analytics, attribution or mediation SDKs. Consent (UMP) runs before any ad request.
- Playtest metrics stay local and dev-only (`[Conditional("DEVELOPMENT_BUILD")]`): no analytics SDKs.
  Never present simulated-player numbers as human playtest results.
- Keep Meta (records, wallet, daily rules) engine-free behind `IKeyValueStore`/`IClock`.
  The game opens on `MainMenu`; PlayMode tests that load the shipped pack press PLAY first.
- Keep cosmetics visual-only: a `CharacterLook` may change sprites, faces, accessories, Nest art and effects,
  never board positions, rules, solver input or progress. Keep the colour-independent match mark on every
  body and Nest. New cosmetics are a `CharacterArt` recipe plus a catalog entry (IDs are save keys; never
  rename or reuse one); run PLOP → Characters → Validate Cosmetics. Unlocks go through
  `CosmeticCollection` (one wallet write); never add a second currency, wallet or save manager.
  See [Documentation/CHARACTERS.md](Documentation/CHARACTERS.md).
- Environment visuals (Phase 11.5) are presentation only: they read the Core trace and never change positions,
  rules, solver input, levels or prices. Mechanic looks live in `Resources/Shaders` (one shared material per
  shader, per-renderer data packed with `PlopShaders.Pack`); World materials and living backgrounds are data in
  `Resources/Worlds/BoardMaterials.json` and `Ambient.json` (their colours are the documented exception to
  "PlopPalette only"). No per-object `Update`: one ambient clock, event-driven effects from the pooled
  `BoardFx`, and every pending effect cleared by `BoardEnvironment.Sync`. Keep only the current World's
  ambient alive, nothing full-screen, Reduced Motion frozen (fan direction and Loop pair pips still visible)
  and Battery Saver thinned. Preview with PLOP → Visual Lab → Preview Window; run `Phase11_5EnvironmentTests`.
- Keep the one-command gesture buffer in presentation. Clear it on recovery,
  modal entry, navigation and suspension. Honor reduced motion when dispatching
  queued input. Keep the optional profiler readout in development builds.
- Validate changed content with the .NET suite and Unity. Keep generated project
  settings, caches, and builds out of commits, and commit the Unity asset metadata.
- Update `PROJECT_STATE.md` and the development log after meaningful milestones
  so either agent can resume from the repository and executed verification.
- Audio (Sprint 02):
  - `PlopAudio` is the only audio manager; never add a second one or play an `AudioSource` directly.
  - Regenerate sounds with `Tools/AudioSynth`, keep the filenames and `.meta` GUIDs, and update the manifest.
  - Never describe audio as "listened to" unless a person actually listened. Measurements are measurements.
- Localization: every player-facing string goes through `Loc` (`Loc.Set` for labels) and gets a row in
  `Tools/Localization/build_tables.py`. Translations stay marked unverified until a native speaker reviews them.

- Release (Google Play, 2026-12-02):
  - Ship builds come from `Plop.EditorTools.PlopReleaseCandidateBuild` (ads Disabled, release player,
    `PLOP_PUBLISHED_PRIVACY_POLICY`). It signs with Unity's debug key only and refuses to overwrite an
    existing artifact. The publisher re-signs the AAB outside Unity with
    `ReleasePackage/ClaudeTakeover/sign_upload_aab.sh`, typing the password at the prompt.
  - Never put a keystore, its password or `key.properties` in the project, Player Settings, logs or chat.
    The upload keystore lives in `/Volumes/PLOP_DEV/Signing/` with a backup on the SanDisk; never overwrite it.
  - Verify every candidate with `ReleasePackage/ClaudeTakeover/verify_aab.py` before handing it over.
  - The website is a separate folder (`/Volumes/PLOP_DEV/munchies-studio/website`, Firebase Hosting site
    `munchies-studio`, Spark plan). Change the policy text only with the publisher's approval and a new
    effective date.
  - Uploads, submissions, legal declarations, Blaze/billing and ad activation are the publisher's decisions.
