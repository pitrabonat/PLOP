using Plop.Meta;
using Plop.Meta.Ads;
using UnityEngine;

namespace Plop.Presentation
{
    /// <summary>
    /// Chooses the advertising mode of this build. Default: Disabled.
    /// <c>PLOP_ADS_PRODUCTION</c> (the store release build) selects the publisher's live AdMob units.
    /// <c>PLOP_ADS_TEST</c> (closed-testing and QA builds) selects Google's official test ads only, so testers never
    /// see or click live ads. <c>PLOP_ADS_MOCK</c> selects simulated ads in development players only.
    /// Development builds can override with the string preference <c>plop.debug.ads</c> (off | mock | test).
    /// </summary>
    public static class PlopAdsSetup
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public const string DebugPreference = "plop.debug.ads";
#endif

        public static AdConfiguration BuildConfiguration()
        {
            var config = AdConfiguration.Default;
            config.Ios = Application.platform == RuntimePlatform.IPhonePlayer;
#if PLOP_ADS_PRODUCTION
            config.Mode = AdMode.Production;
#elif PLOP_ADS_TEST
            config.Mode = AdMode.Test;
#elif (UNITY_EDITOR || DEVELOPMENT_BUILD) && PLOP_ADS_MOCK
            config.Mode = AdMode.Mock;
#endif
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            switch (PlayerPrefs.GetString(DebugPreference, ""))
            {
                case "off": config.Mode = AdMode.Disabled; break;
                case "mock": config.Mode = AdMode.Mock; break;
                case "test": config.Mode = AdMode.Test; break;
            }
#endif
            if (config.Mode != AdMode.Disabled) ApplyPublisherSettings(config);
            return config;
        }

        /// <summary>
        /// The publisher's decisions of 2026-12-02: audience 13+ (no children, so no child-directed treatment) and the
        /// AdMob IDs of the Android app. iOS has no AdMob app yet, so Production stays Disabled on iOS.
        /// </summary>
        public static void ApplyPublisherSettings(AdConfiguration config)
        {
            config.Audience = AudienceTreatment.GeneralAudience;
            config.ProductionAndroidAppId = AdUnitIds.PlopAndroidAppId;
            config.ProductionAndroidInterstitial = AdUnitIds.PlopAndroidInterstitial;
            config.ProductionAndroidRewarded = AdUnitIds.PlopAndroidRewarded;
        }

        public static PlopAds Create(IKeyValueStore store, DreamDustWallet wallet, PlopAudio audio, AdConfiguration config = null)
        {
            config = config ?? BuildConfiguration();
            var service = AdServiceRegistry.Create(config, out string note);
            if (config.Mode != AdMode.Disabled || !string.IsNullOrEmpty(note))
                Debug.Log("[PLOP][Ads] requested " + config.Mode + ", running " + service.Mode + (note.Length > 0 ? " (" + note + ")" : ""));
            return new PlopAds(config, service, store, wallet, audio, note);
        }
    }
}
