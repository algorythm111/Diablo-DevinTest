using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Portal
{
    [Category(TestCategory.NonTdaPortal)]
    public class PortalAwardDetails : BaseDiabloTest
    {
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
            ApiClient.UpdateCompany(company).CheckSuccess();
        }

        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.PNQ)]
        public void AwardShouldAppearInPortfolio(AwardType awardType)
        {
            var portalPassword = "Password11";
            DateTime awardDate = DateTime.Today.AddMonths(-2);

            var lookup = LookupFactory.CreateLookup((int)LookupCategory.GrantPackageCode, GetNextName(), GetNextName());
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder, portalPassword);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, TestData.PerformanceCycleId.OneYearCycle, awardDate);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = lookup.Value;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            OnlineGrantCommunications.Reload().ReleaseGrantsInPackageForViewing(award.GrantPackageCode, award.AwardNumber);

            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();

            var grantRecord = portal.Portfolio.Load().GetGrant(award.AwardNumber);
            Assert.That(grantRecord.GrantNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(grantRecord.SharesAwarded, Is.EqualTo(award.GetSharesGranted()));
        }

        [TestCase(AwardType.PSUB, 75)]
        [TestCase(AwardType.PSUB, 125)]
        [TestCase(AwardType.PSSB, 75)]
        [TestCase(AwardType.PSSB, 125)]
        public void EarnableSharesInPortfolio_TC39570(AwardType awardType, decimal performanceFactor)
        {
            var portalPassword = "Password11";
            DateTime awardDate = DateTime.Today.AddMonths(-6);
            var sharesGranted = 500;

            var lookup = LookupFactory.CreateLookup((int)LookupCategory.GrantPackageCode, GetNextName(), GetNextName());
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder, portalPassword);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(sharesGranted);
            award.GrantPackageCode = lookup.Value;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            OnlineGrantCommunications.Reload().ReleaseGrantsInPackageForViewing(award.GrantPackageCode, award.AwardNumber);

            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();

            var portfolio = portal.Portfolio.Load();
            var grantRecord = portfolio.GetGrant(award.AwardNumber);
            Assert.That(grantRecord.GrantNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(grantRecord.SharesAwarded, Is.EqualTo(sharesGranted));
            Assert.That(grantRecord.SharesEarned, Is.EqualTo(0));
            Assert.That(grantRecord.EarnableShares, Is.EqualTo(sharesGranted));
            Assert.That(grantRecord.SharesCancelled, Is.EqualTo(0));

            var awardDetailsPage = grantRecord.OpenDetails();
            Assert.That(awardDetailsPage.SharesEarned, Is.EqualTo(0));
            Assert.That(awardDetailsPage.EarnableShares, Is.EqualTo(sharesGranted));

            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, performanceFactor);

            portfolio.Reload();
            grantRecord = portfolio.GetGrant(award.AwardNumber);
            Assert.That(grantRecord.GrantNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(grantRecord.SharesAwarded, Is.EqualTo(sharesGranted));
            Assert.That(grantRecord.SharesEarned, Is.EqualTo(sharesGranted * performanceFactor / 100m));
            Assert.That(grantRecord.EarnableShares, Is.EqualTo(0));
            Assert.That(grantRecord.SharesCancelled, Is.EqualTo(Math.Max(0, sharesGranted * (100 - performanceFactor) / 100m)));

            awardDetailsPage = grantRecord.OpenDetails();
            Assert.That(awardDetailsPage.SharesEarned, Is.EqualTo(sharesGranted * performanceFactor / 100m));
            Assert.That(awardDetailsPage.EarnableShares, Is.EqualTo(0));
        }
    }
}
