using System;

namespace EM.Tests.UI.TestBase
{
    public static class TestCategory
    {
        [Obsolete]
        public const string ActiveBug = "ActiveBug";

        public const string Smoke = "Smoke";
        public const string Bvt = "BVT";
        public const string SelfTest = "SelfTest";
        public const string Unstable = "Unstable";
        public const string IE = "IE";
        public const string BamlAndNonBaml = "BamlAndNonBaml";
        public const string BamlOnly = "BamlOnly";
        public const string TakesLongTime = "TakesLongTime";
        public const string NonTdaPortal = "NonTdaPortal";
        public const string NonTda = "NonTda";
        public const string TdaOnly = "TdaOnly";
        public const string Portal2 = "Portal2";
    }
}
