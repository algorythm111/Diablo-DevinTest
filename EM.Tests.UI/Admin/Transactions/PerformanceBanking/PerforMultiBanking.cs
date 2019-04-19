using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;

namespace EM.Tests.UI.Admin.Transactions
{
    /// <summary>
    /// Cover TestCases 16321 - 16324
    /// </summary>
    public class PerforMultiBanking : BaseDiabloTest
    {
        PSSM pssm;
        int PssmId;
        PSUM psum;
        int PsumId;

        [SetUp]
        public void SetUp()
        {
            var holder = ApiClient.GetEquityHolder(TestData.EquityHolderId.Bmann);
            var plan = TestData.PlanId.OptionPlan;
            var vestingTemlate = TestData.VestingTemplateId.Cliff;
            var date = DateTime.Now.AddMonths(-3);

            // Create PSSM 
            pssm = new PSSM
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = holder,
                PlanId = plan,
                VestingTemplateId = vestingTemlate,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceAwardType = PerformanceAwardType.Multiplier,
                MetricName = "Metric",
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 200,
                SharesGranted = 100,
                MarketPriceAtAward = 100
            };

            pssm = TestTemporaryEntities.CreateAndGetAward(pssm, true);
            PssmId = pssm.Id;

            // Create PSUM 
            psum = new PSUM
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = holder,
                PlanId = plan,
                VestingTemplateId = vestingTemlate,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceAwardType = PerformanceAwardType.Multiplier,
                MetricName = "Metric",
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 200,
                SharesGranted = 100,
                MarketPriceAtAward = 100
            };

            psum = TestTemporaryEntities.CreateAndGetAward(psum, true);
            PsumId = psum.Id;

            ApiClient.CreateMarketPrices(TestData.SecurityId.OptionShares, date.AddDays(4));
        }

        [Priority(2)]
        [TestCase(16321, 100)]
        [TestCase(16322, 80)]
        [TestCase(16323, 145)]
        [TestCase(16324, 0)]
        public void MultiVestWithRelease(int TC, int vesting)
        {
            // Prepare grants: update GrantNumber
            var type1 = "PSUM";
            var type2 = "PSSM";
            var uniqueNamePart = StaticRandom.GetString();
            ReturnAward(type1).AwardNumber = $"{TC}{type1}_{uniqueNamePart}";
            ApiClient.UpdateAward((IRestrictedAward)ReturnAward(type1));
            ReturnAward(type2).AwardNumber = $"{TC}{type2}_{uniqueNamePart}";
            ApiClient.UpdateAward((IRestrictedAward)ReturnAward(type2));
            // Nothing created at PSUM grant - type1
            var detailsT1 = new GrantDetailsTransactions(Driver, type1, ReturnAward(type1).Id.ToString(), SecuredPage).Load();
            var numberOfSecurityCertificates1 = detailsT1.SecurityTransactionsGrid.Count;
            var numberOfTransactions1 = detailsT1.TaxableEventsGrid.Count;
            Assert.That(numberOfSecurityCertificates1, Is.EqualTo(0));
            Assert.That(numberOfTransactions1, Is.EqualTo(0));
            // Security transaction certificate created at PSSM grant - type2
            var detailsT2 = new GrantDetailsTransactions(Driver, type2, ReturnAward(type2).Id.ToString(), SecuredPage).Load();
            var numberOfSecurityCertificates2 = detailsT2.SecurityTransactionsGrid.Count;
            var numberOfTransactions2 = detailsT2.TaxableEventsGrid.Count;
            Assert.That(numberOfSecurityCertificates2, Is.EqualTo(1));
            Assert.That(numberOfTransactions2, Is.EqualTo(0));
            // Process vest with Release
            ProcessPerformanceEvents.CompleteCycle(PerformanceEventType.VestWithRelease, ReturnAward(type1).AwardNumber, vesting, true);
            ProcessPerformanceEvents.CompleteCycle(PerformanceEventType.VestWithRelease, ReturnAward(type2).AwardNumber, vesting, true);
            // PSUM veriication after processing
            var details1 = new GrantDetailsProfile(Driver, type1, ReturnAward(type1).Id.ToString(), SecuredPage).Load();
            //Assert.AreEqual(100, details1.OutstandingSharesAsDecimal); //TODO expected value?
            Assert.That(details1.VestedDeferredAsDecimal, Is.EqualTo(0));
            Assert.That(details1.VestedReleasedAsDecimal, Is.EqualTo(vesting));
            Assert.That(details1.CancelledSharesAsDecimal, Is.EqualTo(Cancelled(vesting)));
            detailsT1 = new GrantDetailsTransactions(Driver, type1, ReturnAward(type1).Id.ToString(), SecuredPage).Load();
            numberOfSecurityCertificates1 = detailsT1.SecurityTransactionsGrid.Count;
            numberOfTransactions1 = detailsT1.TaxableEventsGrid.Count;
            // In case of 0 we have no vested shares -> no securities
            var securities = vesting > 0 ? 1 : 0;
            Assert.That(numberOfSecurityCertificates1, Is.EqualTo(securities));
            Assert.That(numberOfTransactions1, Is.EqualTo(1));
            // PSSM veriication after processing
            var details2 = new GrantDetailsProfile(Driver, type2, ReturnAward(type2).Id.ToString(), SecuredPage).Load();
            // Assert.AreEqual(100, details2.OutstandingSharesAsDecimal); //TODO expected value?
            Assert.That(details2.VestedDeferredAsDecimal, Is.EqualTo(0));
            Assert.That(details2.VestedReleasedAsDecimal, Is.EqualTo(vesting));
            Assert.That(details2.CancelledSharesAsDecimal, Is.EqualTo(Cancelled(vesting)));
            detailsT2 = new GrantDetailsTransactions(Driver, type2, ReturnAward(type2).Id.ToString(), SecuredPage).Load();
            numberOfSecurityCertificates2 = detailsT2.SecurityTransactionsGrid.Count;
            numberOfTransactions2 = detailsT2.TaxableEventsGrid.Count;
            /* In case 0 - we have repurchased original certificate and vested new for 0 shares
             * In case 100 - we have original certificate purchased
             * In case 0 < x < 100 we have repurchased original, purchased for canceled and restricted stock certificate for vested
             * In case x > 100 we have original and additionaly vested certificates
             */
            securities = vesting == 100 ? 1 : ((vesting < 100) && (0 < vesting) ? 3 : 2);
            Assert.That(numberOfSecurityCertificates2, Is.EqualTo(securities));
            Assert.That(numberOfTransactions2, Is.EqualTo(1));
        }

        int Cancelled(int vested)
        {
            return (vested < 100) ? 100 - vested : 0;
        }

        BaseAward ReturnAward(string TestCase)
        {
            switch (TestCase)
            {
                case "PSSM": return pssm;
                case "PSUM": return psum;
                default: throw new NotSupportedException();
            }
        }
    }
}
