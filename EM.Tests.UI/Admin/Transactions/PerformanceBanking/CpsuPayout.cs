using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class PerformanceCpsuPayout : BaseDiabloTest
    {
        // Bug 26552:UX - CPSUB grant details page doesn't opens after 'CPSU Payout with release' completed (normal) -- fixed?

        [TestCase(16335, 100, TestData.VestingTemplateName.Cliff)]
        [TestCase(16336, 80, TestData.VestingTemplateName.Cliff)]
        [TestCase(16337, 145, TestData.VestingTemplateName.Cliff)]
        [TestCase(16338, 0, TestData.VestingTemplateName.Cliff)]
        [TestCase(16339, 100, TestData.VestingTemplateName.And50)]
        [TestCase(16340, 80, TestData.VestingTemplateName.And50)]
        [TestCase(16341, 160, TestData.VestingTemplateName.And50)]
        [TestCase(16342, 0, TestData.VestingTemplateName.And50)]
        [Priority(2)]
        public void CpsuPayoutWithRelease(int TC, int performanceFactor, string vestingTemplateName)
        {
            var planId = TestData.PlanId.OptionPlan;
            var vestingTemplate = ApiClient.GetVestingTemplates().Single(x => x.ScheduleName == vestingTemplateName);
            var awardDate = DateTime.Now.AddMonths(-3);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateCPSUM(equityHolder.Id, planId, vestingTemplate.Id, awardDate);
            award.MinimumPerformanceFactor = 0;
            award.MaximumPerformanceFactor = 200;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetailsTransactions = new GrantDetailsTransactions(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            grantDetailsTransactions.Load();
            Assert.That(grantDetailsTransactions.SecurityTransactionsGrid, Has.Count.Zero);
            Assert.That(grantDetailsTransactions.TaxableEventsGrid, Has.Count.Zero);

            ProcessPerformanceEvents.Load().CpsuPayoutWithReleaseMultiplier(award.AwardNumber, performanceFactor);

            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.VestedReleasedAsDecimal, Is.Zero, "VestedReleased");
            var expectedCanceledShares = performanceFactor < 100 ? award.SharesGranted - 0.01m * performanceFactor * award.SharesGranted : 0;
            Assert.That(grantDetailsProfile.CancelledSharesAsDecimal, Is.EqualTo(expectedCanceledShares), "CancelledShares");
            //Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted - expectedCanceledShares), "VestedBalance");
            //Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted), "VestedBalance");
            Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted * performanceFactor / 100m), "VestedBalance");

            grantDetailsTransactions.Load();
            var expectedTaxableEvents = vestingTemplateName == TestData.VestingTemplateName.Cliff ? 1 : 2;
            Assert.That(grantDetailsTransactions.TaxableEventsGrid, Has.Count.EqualTo(expectedTaxableEvents));
        }
    }
}
