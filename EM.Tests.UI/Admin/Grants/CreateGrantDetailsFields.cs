using EM.BusinessLogic.Awards.Enums;
using EM.Tests.Core;
using EM.Tests.UI.Model.Diablo.Administration.Grants.NewGrant;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class CreateGrantDetailsFields : BaseDiabloTest
    {
        private NewGrantBasicInfo grantInfo;

        [SetUp]

        public void SetUp()
        {
            NewGrantParticipant.Load().Grid.SelectRow(0);
            grantInfo = NewGrantParticipant.Next();
        }

        [Test]
        [Priority(3)]
        public void ISOGrantDetailsFieldsTest_TC18544()
        {
            var page = grantInfo.SelectIsoGrantType();

            Assert.True(page.IsSharesGrantedDisplayed);
            Assert.True(page.IsGrantPriceDisplayed);
            Assert.False(page.IsMarketPriceAtAwardDisplayed);
            Assert.True(page.IsLoadMarketPriceDisplayed);
            Assert.True(page.IsAwardLabelsDisplayed);
            Assert.False(page.IsPurchasePriceDisplayed);
            // Assert.False(page.IsDefferCertificateUntilPurchaseDisplayed);
            Assert.False(page.IsReleaseAtTerminationDisplayed);
            Assert.False(page.IsReleaseDateAfterDeferralDisplayed);
            Assert.False(page.IsPerformanceCycleDisplayed);
            Assert.False(page.IsPerformanceAwardTypeDisplayed);
            Assert.False(page.IsPerformanceTreatmentTypeDisplayed);
            Assert.False(page.IsMetricNameDisplayed);
            Assert.False(page.IsMinimumPerfFactorPercentDisplayed);
            Assert.False(page.IsMaximumPerfFactorPercentDisplayed);
            Assert.False(page.IsTargetSharesDisplayed);
        }

        [Test]
        [Priority(3)]
        public void RSAGrantDetailsFieldsTest_TC18545()
        {
            var page = grantInfo.SelectRsaGrantType();

            Assert.True(page.IsSharesGrantedDisplayed);
            Assert.False(page.IsGrantPriceDisplayed);
            Assert.True(page.IsMarketPriceAtAwardDisplayed);
            Assert.True(page.IsLoadMarketPriceDisplayed);
            Assert.True(page.IsAwardLabelsDisplayed);
            Assert.False(page.IsPurchasePriceDisplayed);
            // Assert.False(page.IsDefferCertificateUntilPurchaseDisplayed);
            Assert.False(page.IsReleaseAtTerminationDisplayed);
            Assert.False(page.IsReleaseDateAfterDeferralDisplayed);
            Assert.False(page.IsPerformanceCycleDisplayed);
            Assert.False(page.IsPerformanceAwardTypeDisplayed);
            Assert.False(page.IsPerformanceTreatmentTypeDisplayed);
            Assert.False(page.IsMetricNameDisplayed);
            Assert.False(page.IsMinimumPerfFactorPercentDisplayed);
            Assert.False(page.IsMaximumPerfFactorPercentDisplayed);
            Assert.False(page.IsTargetSharesDisplayed);
        }


        [Test]
        [Priority(3)]
        public void RSPGrantDetailsFieldsTest_TC18546()
        {
            var page = grantInfo.SelectRspGrantType();

            Assert.True(page.IsSharesGrantedDisplayed);
            Assert.False(page.IsGrantPriceDisplayed);
            Assert.True(page.IsMarketPriceAtAwardDisplayed);
            Assert.True(page.IsLoadMarketPriceDisplayed);
            Assert.True(page.IsAwardLabelsDisplayed);
            Assert.True(page.IsPurchasePriceDisplayed);
            // Assert.False(page.IsDefferCertificateUntilPurchaseDisplayed);
            Assert.False(page.IsReleaseAtTerminationDisplayed);
            Assert.False(page.IsReleaseDateAfterDeferralDisplayed);
            Assert.False(page.IsPerformanceCycleDisplayed);
            Assert.False(page.IsPerformanceAwardTypeDisplayed);
            Assert.False(page.IsPerformanceTreatmentTypeDisplayed);
            Assert.False(page.IsMetricNameDisplayed);
            Assert.False(page.IsMinimumPerfFactorPercentDisplayed);
            Assert.False(page.IsMaximumPerfFactorPercentDisplayed);
            Assert.False(page.IsTargetSharesDisplayed);
        }

        [Test]
        [Priority(3)]
        public void RSUGrantDetailsFieldsTest_TC18547()
        {
            var page = grantInfo.SelectRsuGrantType();

            Assert.True(page.IsSharesGrantedDisplayed, "SharesGranted");
            Assert.False(page.IsGrantPriceDisplayed, "GrantPrice");
            Assert.True(page.IsMarketPriceAtAwardDisplayed, "MarketPriceAtAward");
            Assert.True(page.IsLoadMarketPriceDisplayed, "LoadMarketPrice");
            Assert.True(page.IsAwardLabelsDisplayed, "AwardLabels");
            Assert.False(page.IsPurchasePriceDisplayed, "PurchasePrice");
            // Assert.False(page.IsDefferCertificateUntilPurchaseDisplayed);
            Assert.True(page.IsReleaseAtTerminationDisplayed, "ReleaseAtTermination");
            Assert.True(page.IsReleaseDateAfterDeferralDisplayed, "ReleaseDateAfterDeferral");
            Assert.False(page.IsPerformanceCycleDisplayed, "PerformanceCycle");
            Assert.False(page.IsPerformanceAwardTypeDisplayed, "PerformanceAwardType");
            Assert.False(page.IsPerformanceTreatmentTypeDisplayed, "PerformanceTreatmentType");
            Assert.False(page.IsMetricNameDisplayed, "MetricName");
            Assert.False(page.IsMinimumPerfFactorPercentDisplayed, "MinimumPerfFactorPercent");
            Assert.False(page.IsMaximumPerfFactorPercentDisplayed, "MaximumPerfFactorPercent");
            Assert.False(page.IsTargetSharesDisplayed, "TargetShares");
        }

        [Test]
        [Priority(3)]
        public void CRSUGrantDetailsFieldsTest_TC18548()
        {
            var page = grantInfo.SelectCrsuGrantType();

            Assert.True(page.IsSharesGrantedDisplayed);
            Assert.False(page.IsGrantPriceDisplayed);
            Assert.True(page.IsMarketPriceAtAwardDisplayed);
            Assert.True(page.IsLoadMarketPriceDisplayed);
            Assert.True(page.IsAwardLabelsDisplayed);
            Assert.False(page.IsPurchasePriceDisplayed);
            // Assert.False(page.IsDefferCertificateUntilPurchaseDisplayed);
            Assert.False(page.IsReleaseAtTerminationDisplayed);
            Assert.False(page.IsReleaseDateAfterDeferralDisplayed);
            Assert.False(page.IsPerformanceCycleDisplayed);
            Assert.False(page.IsPerformanceAwardTypeDisplayed);
            Assert.False(page.IsPerformanceTreatmentTypeDisplayed);
            Assert.False(page.IsMetricNameDisplayed);
            Assert.False(page.IsMinimumPerfFactorPercentDisplayed);
            Assert.False(page.IsMaximumPerfFactorPercentDisplayed);
            Assert.False(page.IsTargetSharesDisplayed);
        }

        [Test]
        [Priority(3)]
        public void PSSGrantDetailsFieldsTest_TC18549()
        {
            var page = grantInfo.SelectPssGrantType();

            Assert.True(page.IsSharesGrantedDisplayed, "SharesGrante");
            Assert.False(page.IsGrantPriceDisplayed, "GrantPrice");
            Assert.True(page.IsMarketPriceAtAwardDisplayed, "MarketPriceAtAward");
            Assert.True(page.IsLoadMarketPriceDisplayed, "LoadMarketPrice");
            Assert.True(page.IsAwardLabelsDisplayed, "AwardLabels");
            Assert.False(page.IsPurchasePriceDisplayed, "PurchasePrice");
            // Assert.False(page.IsDefferCertificateUntilPurchaseDisplayed);
            Assert.False(page.IsReleaseAtTerminationDisplayed, "ReleaseAtTermination");
            Assert.False(page.IsReleaseDateAfterDeferralDisplayed, "ReleaseDateAfterDeferral");
            Assert.True(page.IsPerformanceCycleDisplayed, "PerformanceCycle");
            Assert.True(page.IsPerformanceAwardTypeDisplayed, "PerformanceAwardType");
            Assert.True(page.IsPerformanceTreatmentTypeDisplayed, "PerformanceTreatmentType");
            Assert.False(page.IsMetricNameDisplayed, "MetricName");
            Assert.False(page.IsMinimumPerfFactorPercentDisplayed, "MinimumPerfFactorPercent");
            Assert.False(page.IsMaximumPerfFactorPercentDisplayed, "MaximumPerfFactorPercen");
            Assert.False(page.IsTargetSharesDisplayed, "TargetShares");

            page.SelectPerformanceAwardType(PerformanceAwardType.Multiplier);
            // select
            Assert.True(page.IsMetricNameDisplayed, "MetricName");
            Assert.True(page.IsMinimumPerfFactorPercentDisplayed, "MinimumPerfFactorPercent");
            Assert.True(page.IsMaximumPerfFactorPercentDisplayed, "MaximumPerfFactorPercen");
        }

        [Test]
        [Priority(3)]
        public void PSUGrantDetailsFieldsTest_TC18550()
        {
            var page = grantInfo.SelectPsuGrantType();

            Assert.True(page.IsSharesGrantedDisplayed);
            Assert.False(page.IsGrantPriceDisplayed);
            Assert.True(page.IsMarketPriceAtAwardDisplayed);
            Assert.True(page.IsLoadMarketPriceDisplayed);
            Assert.True(page.IsAwardLabelsDisplayed);
            Assert.False(page.IsPurchasePriceDisplayed);
            // Assert.False(page.IsDefferCertificateUntilPurchaseDisplayed);
            Assert.True(page.IsReleaseAtTerminationDisplayed);
            Assert.True(page.IsReleaseDateAfterDeferralDisplayed);
            Assert.True(page.IsPerformanceCycleDisplayed);
            Assert.True(page.IsPerformanceAwardTypeDisplayed);
            Assert.True(page.IsPerformanceTreatmentTypeDisplayed);
            Assert.False(page.IsMetricNameDisplayed);
            Assert.False(page.IsMinimumPerfFactorPercentDisplayed);
            Assert.False(page.IsMaximumPerfFactorPercentDisplayed);
            Assert.False(page.IsTargetSharesDisplayed);

            page.SelectPerformanceAwardType(PerformanceAwardType.Multiplier);
            Assert.True(page.IsMetricNameDisplayed, "MetricName");
            Assert.True(page.IsMinimumPerfFactorPercentDisplayed, "MinimumPerfFactorPercent");
            Assert.True(page.IsMaximumPerfFactorPercentDisplayed, "MaximumPerfFactorPercen");
        }

        [Test]
        [Priority(3)]
        public void CPSUGrantDetailsFieldsTest_TC18551()
        {
            var page = grantInfo.SelectCpsuGrantType();

            Assert.True(page.IsSharesGrantedDisplayed);
            Assert.False(page.IsGrantPriceDisplayed);
            Assert.True(page.IsMarketPriceAtAwardDisplayed);
            Assert.True(page.IsLoadMarketPriceDisplayed);
            Assert.True(page.IsAwardLabelsDisplayed);
            Assert.False(page.IsPurchasePriceDisplayed);
            // Assert.False(page.IsDefferCertificateUntilPurchaseDisplayed);
            Assert.False(page.IsReleaseAtTerminationDisplayed);
            Assert.False(page.IsReleaseDateAfterDeferralDisplayed);
            Assert.True(page.IsPerformanceCycleDisplayed);
            Assert.True(page.IsPerformanceAwardTypeDisplayed);
            Assert.True(page.IsPerformanceTreatmentTypeDisplayed);
            Assert.False(page.IsMetricNameDisplayed);
            Assert.False(page.IsMinimumPerfFactorPercentDisplayed);
            Assert.False(page.IsMaximumPerfFactorPercentDisplayed);
            Assert.False(page.IsTargetSharesDisplayed);

            page.SelectPerformanceAwardType(PerformanceAwardType.Multiplier);
            Assert.True(page.IsMetricNameDisplayed, "MetricName");
            Assert.True(page.IsMinimumPerfFactorPercentDisplayed, "MinimumPerfFactorPercent");
            Assert.True(page.IsMaximumPerfFactorPercentDisplayed, "MaximumPerfFactorPercen");
        }

        [Test]
        [Priority(3)]
        public void PNQGrantDetailsFieldsTest_TC18552()
        {
            var page = grantInfo.SelectPnqGrantType();

            Assert.True(page.IsSharesGrantedDisplayed);
            Assert.True(page.IsGrantPriceDisplayed);
            Assert.False(page.IsMarketPriceAtAwardDisplayed);
            Assert.True(page.IsLoadMarketPriceDisplayed);
            Assert.True(page.IsAwardLabelsDisplayed);
            Assert.False(page.IsPurchasePriceDisplayed);
            // Assert.False(page.IsDefferCertificateUntilPurchaseDisplayed);
            Assert.False(page.IsReleaseAtTerminationDisplayed);
            Assert.False(page.IsReleaseDateAfterDeferralDisplayed);
            Assert.True(page.IsPerformanceCycleDisplayed);
            Assert.False(page.IsPerformanceAwardTypeDisplayed);
            Assert.True(page.IsPerformanceTreatmentTypeDisplayed);
            Assert.False(page.IsMetricNameDisplayed);
            Assert.False(page.IsMinimumPerfFactorPercentDisplayed);
            Assert.False(page.IsMaximumPerfFactorPercentDisplayed);
            Assert.False(page.IsTargetSharesDisplayed);
        }
    }
}
