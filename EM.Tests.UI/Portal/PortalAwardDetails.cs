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

            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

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
        }
    }
}
