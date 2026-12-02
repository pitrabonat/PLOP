namespace Plop.Meta.Ads
{
    /// <summary>
    /// Google's official sample AdMob IDs (developers.google.com/admob/unity/test-ads, read 2026-11-27), which always
    /// serve labelled test ads, and the publisher's own Android IDs, created in the publisher's AdMob account on
    /// 2026-12-02. There is no iOS AdMob app yet, so no iOS production ID exists.
    /// </summary>
    public static class AdUnitIds
    {
        /// <summary>The publisher prefix shared by every official Google test ID.</summary>
        public const string GoogleTestPublisher = "ca-app-pub-3940256099942544";

        public const string TestAndroidAppId = GoogleTestPublisher + "~3347511713";
        public const string TestIosAppId = GoogleTestPublisher + "~1458002511";

        public const string TestAndroidInterstitial = GoogleTestPublisher + "/1033173712";
        public const string TestAndroidRewarded = GoogleTestPublisher + "/5224354917";
        public const string TestIosInterstitial = GoogleTestPublisher + "/4411468910";
        public const string TestIosRewarded = GoogleTestPublisher + "/1712485313";

        // ---- the publisher's AdMob account (mun&chies studio), app "PLOP" (Android)
        public const string PlopPublisher = "ca-app-pub-8129368760728930";
        public const string PlopAndroidAppId = PlopPublisher + "~8969312348";
        public const string PlopAndroidInterstitial = PlopPublisher + "/3216125502";
        public const string PlopAndroidRewarded = PlopPublisher + "/7425551991";

        public static bool IsGoogleTestId(string id) =>
            !string.IsNullOrEmpty(id) && id.StartsWith(GoogleTestPublisher, System.StringComparison.Ordinal);

        /// <summary>Official test unit for a format on Android (<paramref name="ios"/> false) or iOS.</summary>
        public static string TestUnit(AdFormat format, bool ios) => format == AdFormat.Interstitial
            ? (ios ? TestIosInterstitial : TestAndroidInterstitial)
            : (ios ? TestIosRewarded : TestAndroidRewarded);
    }
}
