using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class GrantOverridesMultipleCompanies : BaseDiabloTest
    {
        private static readonly string Company2Name = EnvironmentManager.Instance.Company2;
        private static readonly int Company2Id = EnvironmentManager.Instance.Company2Id;

        Lazy<WebApiClient> lazyApiClient2;
        Lazy<TemporaryEntities> lazyTemporaryEntities2;
        WebApiClient ApiClient2 => lazyApiClient2.Value;
        TemporaryEntities FixtureTemporaryEntities2 => lazyTemporaryEntities2.Value;

        Security security1;
        Security security2;
        StockIncentivePlan plan1;
        StockIncentivePlan plan2;
        PerformanceCycleParameter cycle1;
        PerformanceCycleParameter cycle2;
        VestingTemplate vestingTemplate1;
        VestingTemplate vestingTemplate2;
        EquityHolder equityHolder1;
        EquityHolder equityHolder2;

        SecuredPage SecuredPage2;
        GrantDetailsTabBar GrantDetailsTabBar2;
        GrantDetailsActions GrantDetailsActions2;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var user = EnvironmentManager.Instance.MultipleRolesRW;
            var roleId = (int)LoginRole.StockOptionAdmin;
            lazyApiClient2 = new Lazy<WebApiClient>(() => WebApiClient.Login(user.Name, user.Password, roleId, Company2Id));
            lazyTemporaryEntities2 = new Lazy<TemporaryEntities>(() => new TemporaryEntities(ApiClient2));

            security1 = SecurityFactory.CreateSecurity(CompanyId);
            security1.SecurityName = "GOMC_" + StaticRandom.GetString();
            security1.Id = FixtureTemporaryEntities.CreateSecurity(security1);

            security2 = SecurityFactory.CreateSecurity(Company2Id);
            security2.SecurityName = "GOMC_" + StaticRandom.GetString();
            security2.Id = FixtureTemporaryEntities2.CreateSecurity(security2);

            plan1 = PlanFactory.CreateStockIncentivePlan(CompanyId, security1.Id);
            plan1.PlanName = "GOMC_" + StaticRandom.GetString();
            plan1.Id = FixtureTemporaryEntities.CreatePlan(plan1);

            plan2 = PlanFactory.CreateStockIncentivePlan(Company2Id, security2.Id);
            plan2.PlanName = "GOMC_" + StaticRandom.GetString();
            plan2.Id = FixtureTemporaryEntities2.CreatePlan(plan2);

            cycle1 = PerformanceCycleFactory.PerformanceCycle(plan1.Id, plan1.PlanName);
            cycle1.CycleScheduleName = "GOMC_" + StaticRandom.GetString();
            cycle1.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(cycle1);

            cycle2 = PerformanceCycleFactory.PerformanceCycle(plan2.Id, plan2.PlanName);
            cycle2.CycleScheduleName = "GOMC_" + StaticRandom.GetString();
            cycle2.Id = FixtureTemporaryEntities2.CreatePerformanceCycleParameter(cycle2);

            equityHolder1 = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder1.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder1);

            equityHolder2 = EquityHolderFactory.CreateEquityHolder(Company2Id);
            equityHolder2.Id = FixtureTemporaryEntities2.CreateEquityHolder(equityHolder2);

            vestingTemplate1 = ApiClient.GetVestingTemplates().Single(x => x.ScheduleName == TestData.VestingTemplateName.OneMonth);
            vestingTemplate2 = ApiClient2.GetVestingTemplates().Single(x => x.ScheduleName == TestData.VestingTemplateName.OneMonth);

            SecuredPage2 = new SecuredPage(Driver2, user.Name, user.Password, Role, Company2Name);
            GrantDetailsTabBar2 = new GrantDetailsTabBar(Driver2);
            GrantDetailsActions2 = new GrantDetailsActions(Driver2);
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            if (lazyTemporaryEntities2.IsValueCreated)
            {
                lazyTemporaryEntities2.Value.Dispose();
            }
        }

        [Priority(2)]
        [TestCase(26786, AwardType.NQSO)]
        [TestCase(26787, AwardType.CPSUM)]
        [TestCase(26788, AwardType.CRSU)]
        [TestCase(26789, AwardType.CSAR)]
        [TestCase(26790, AwardType.ISO)]
        [TestCase(26791, AwardType.PNQ)]
        [TestCase(26792, AwardType.PSSB)]
        [TestCase(26793, AwardType.PSSM)]
        [TestCase(26794, AwardType.PSUB/*, Category = TestCategory.ActiveBug, Reason = "Bug 32280:UX - Vesting template cannot be removed if it ever had PSUM grants"*/)]
        [TestCase(26795, AwardType.PSUM/*, Category = TestCategory.ActiveBug, Reason = "Bug 32280:UX - Vesting template cannot be removed if it ever had PSUM grants"*/)]
        [TestCase(26796, AwardType.RSA)]
        [TestCase(26797, AwardType.RSP)]
        [TestCase(26798, AwardType.RSU)]
        [TestCase(26799, AwardType.SSAR)]
        public void GrantOverridesAddDeleteInTwoCompanies(int TC, AwardType awardType)
        {
            DateTime grantDate = new DateTime(2016, 1, 1);

            var award1 = AwardFactory.CreateAward(awardType, equityHolder1.Id, plan1.Id, vestingTemplate1.Id, cycle1.Id, grantDate);
            var award2 = AwardFactory.CreateAward(awardType, equityHolder2.Id, plan2.Id, vestingTemplate2.Id, cycle2.Id, grantDate);
            award1.AwardNumber = GetNextName();
            award2.AwardNumber = GetNextName();
            award1 = ApiClient.CreateAndGetAward(award1, true);
            award2 = ApiClient2.CreateAndGetAward(award2, true);
            var grantDetailsProfile1 = new GrantDetailsProfile(Driver, award1.AwardType, award1.Id, SecuredPage);
            var grantDetailsProfile2 = new GrantDetailsProfile(Driver2, award2.AwardType, award2.Id, SecuredPage2);

            // Add three overrides
            grantDetailsProfile1.Load();
            var grantOverridesPage = GrantDetailsTabBar.OpenOverrides();
            grantOverridesPage.AddExpence(grantDate.AddMonths(2), 100, 100, 100);
            grantOverridesPage.AddExpence(grantDate.AddMonths(4), 150, 150, 150);
            grantOverridesPage.AddExpence(grantDate.AddMonths(6), 200, 200, 200);
            GrantDetailsActions.SaveAndExit();

            // Delete two of the three overrides
            grantDetailsProfile1.Load();
            grantOverridesPage = GrantDetailsTabBar.OpenOverrides();
            grantOverridesPage.ExpenseGrid.SelectRow(0);
            grantOverridesPage.ExpenseGrid.SelectRow(2);
            grantOverridesPage.DeleteSelectedExpence();
            GrantDetailsActions.SaveAndExit();

            // Verify only one override remains
            grantDetailsProfile1.Load();
            grantOverridesPage = GrantDetailsTabBar.OpenOverrides();
            Assert.That(grantOverridesPage.ExpenseGrid.Count, Is.EqualTo(1));

            // 2nd company
            // Add three overrides
            grantDetailsProfile2.Load();
            grantOverridesPage = GrantDetailsTabBar2.OpenOverrides();
            grantOverridesPage.AddExpence(grantDate.AddMonths(2), 100, 100, 100);
            grantOverridesPage.AddExpence(grantDate.AddMonths(4), 150, 150, 150);
            grantOverridesPage.AddExpence(grantDate.AddMonths(6), 200, 200, 200);
            GrantDetailsActions2.SaveAndExit();

            // Delete all overrides 
            grantDetailsProfile2.Load();
            grantOverridesPage = GrantDetailsTabBar2.OpenOverrides();
            grantOverridesPage.ExpenseGrid.SelectRow(0);
            grantOverridesPage.ExpenseGrid.SelectRow(1);
            grantOverridesPage.ExpenseGrid.SelectRow(2);
            grantOverridesPage.DeleteSelectedExpence();
            GrantDetailsActions2.SaveAndExit();

            // Verify no overrides remain
            grantDetailsProfile2.Load();
            grantOverridesPage = GrantDetailsTabBar2.OpenOverrides();
            Assert.True(grantOverridesPage.ExpenseGrid.IsEmpty());

            // Delete the grant
            ApiClient2.DeleteAward(award2.AwardType, award2.Id).CheckSuccess();

            // 1st Company.
            // Verify one override still remains
            grantDetailsProfile1.Reload();
            grantOverridesPage = GrantDetailsTabBar.OpenOverrides();
            Assert.That(grantOverridesPage.ExpenseGrid.Count, Is.EqualTo(1));

            // Delete the grant
            ApiClient.DeleteAward(award1.AwardType, award1.Id).CheckSuccess();
        }
    }
}
