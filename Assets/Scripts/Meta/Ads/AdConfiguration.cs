using System;

namespace Plop.Meta.Ads
{
    /// <summary>
    /// Every advertising setting in one place (Sprint 04). Values are conservative on purpose: the player experience
    /// comes before showing every eligible ad. Each format can be switched off on its own.
    /// </summary>
    public sealed class AdConfiguration
    {
        /// <summary>
        /// Gate for live advertising. Unlocked on 2026-12-02 by the publisher's decision to monetise PLOP! with AdMob
        /// (audience 13+, AdMob app created by the publisher). A build still runs Production only when it is selected
        /// explicitly (PLOP_ADS_PRODUCTION), the audience is confirmed and this platform's real IDs are present.
        /// </summary>
        public const bool ProductionUnlocked = true;

        public AdMode Mode = AdMode.Disabled;
        /// <summary>The platform the IDs are checked for: iOS when true, Android otherwise. Set by the Unity layer.</summary>
        public bool Ios;

        // ---- formats (independently switchable)
        public bool InterstitialsEnabled = true;
        public bool RewardedDustEnabled = true;
        public bool RewardedHintEnabled = true;
        /// <summary>First-party promotion of the publisher's own games. Off: there is no approved catalog yet.</summary>
        public bool HouseAdsEnabled = false;

        // ---- interstitial frequency policy (all conditions must hold)
        /// <summary>No interstitial after any of the first N campaign levels.</summary>
        public int AdFreeLevels = 10;
        /// <summary>Newly completed campaign levels required since the previous interstitial.</summary>
        public int LevelsBetweenInterstitials = 4;
        /// <summary>Active foreground gameplay seconds required since the previous interstitial.</summary>
        public double MinActiveSecondsBetween = 180;
        /// <summary>At most this many interstitial impressions in any rolling window.</summary>
        public int MaxInterstitialsPerWindow = 4;
        public double WindowMinutes = 30;
        /// <summary>A new player's first N seconds of total active gameplay never see an interstitial.</summary>
        public double NewPlayerProtectionSeconds = 300;
        /// <summary>After a rewarded ad: at least one more newly completed level and this many seconds before an interstitial.</summary>
        public double RewardedCooldownSeconds = 180;

        // ---- rewarded
        /// <summary>Dream Dust per completed bonus ad. Provisional (see Documentation/Sprint04/ECONOMY_REVIEW.md).</summary>
        public int RewardedDustAmount = 15;
        public int RewardedDustDailyCap = 3;

        // ---- loading
        /// <summary>Bounded retry: a failed load waits RetryBaseSeconds × 2^n, at most MaxLoadRetries times per session.</summary>
        public double RetryBaseSeconds = 30;
        public int MaxLoadRetries = 4;

        // ---- audience and content safety
        public AudienceTreatment Audience = AudienceTreatment.Unconfirmed;
        /// <summary>Maximum ad content rating requested from the SDK: "G" (general audiences) by default.</summary>
        public string MaxAdContentRating = "G";

        // ---- production IDs (empty by default; the publisher's real IDs live in AdUnitIds and are applied by the
        // Unity layer only for ads-enabled builds)
        public string ProductionAndroidAppId = "";
        public string ProductionIosAppId = "";
        public string ProductionAndroidInterstitial = "";
        public string ProductionAndroidRewarded = "";
        public string ProductionIosInterstitial = "";
        public string ProductionIosRewarded = "";

        public static AdConfiguration Default => new AdConfiguration();

        /// <summary>
        /// The mode this build may actually run in. Production falls back to Disabled while it is locked, while the
        /// audience is unconfirmed, or while this platform's app or ad unit ID is missing or is a Google test ID.
        /// </summary>
        public AdMode EffectiveMode(out string reason)
        {
            reason = "";
            if (Mode != AdMode.Production) return Mode;
#pragma warning disable CS0162 // ProductionUnlocked is a deliberate compile-time gate
            if (!ProductionUnlocked) { reason = "production advertising is locked"; return AdMode.Disabled; }
#pragma warning restore CS0162
            if (Audience == AudienceTreatment.Unconfirmed) { reason = "audience classification is unconfirmed"; return AdMode.Disabled; }
            var ids = Ios
                ? new[] { ProductionIosAppId, ProductionIosInterstitial, ProductionIosRewarded }
                : new[] { ProductionAndroidAppId, ProductionAndroidInterstitial, ProductionAndroidRewarded };
            foreach (var id in ids)
                if (string.IsNullOrWhiteSpace(id) || AdUnitIds.IsGoogleTestId(id))
                { reason = "production IDs are missing"; return AdMode.Disabled; }
            return AdMode.Production;
        }

        public AdMode EffectiveMode() => EffectiveMode(out _);

        /// <summary>True when the mode can show anything to the player (simulated or SDK ads).</summary>
        public bool ServesAds => EffectiveMode() != AdMode.Disabled;

        /// <summary>Throws for values that would make the policy more aggressive than the Sprint 04 floor.</summary>
        public void Validate()
        {
            if (AdFreeLevels < 10) throw new InvalidOperationException("AdFreeLevels must be at least 10.");
            if (LevelsBetweenInterstitials < 4) throw new InvalidOperationException("LevelsBetweenInterstitials must be at least 4.");
            if (MinActiveSecondsBetween < 180) throw new InvalidOperationException("MinActiveSecondsBetween must be at least 180.");
            if (MaxInterstitialsPerWindow > 4 || MaxInterstitialsPerWindow < 0) throw new InvalidOperationException("MaxInterstitialsPerWindow must be 0–4.");
            if (WindowMinutes < 30) throw new InvalidOperationException("WindowMinutes must be at least 30.");
            if (NewPlayerProtectionSeconds < 300) throw new InvalidOperationException("NewPlayerProtectionSeconds must be at least 300.");
            if (RewardedDustAmount < 0 || RewardedDustAmount > 25) throw new InvalidOperationException("RewardedDustAmount must be 0–25.");
            if (RewardedDustDailyCap < 0 || RewardedDustDailyCap > 3) throw new InvalidOperationException("RewardedDustDailyCap must be 0–3.");
            if (MaxLoadRetries < 0 || RetryBaseSeconds < 10) throw new InvalidOperationException("Load retries must be bounded.");
            if (MaxAdContentRating != "G" && MaxAdContentRating != "PG" && MaxAdContentRating != "T")
                throw new InvalidOperationException("MaxAdContentRating must be G, PG or T.");
        }
    }
}
