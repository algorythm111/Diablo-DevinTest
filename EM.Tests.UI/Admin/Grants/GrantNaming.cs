using System;
using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class GrantNaming : BaseDiabloTest
    {
        StockIncentivePlan plan;
        PerformanceCycleParameter performanceCycleParameter;
        EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            const int securityId = TestData.SecurityId.OptionShares;
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, securityId);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            performanceCycleParameter = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            performanceCycleParameter.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(performanceCycleParameter);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Priority(2)]
        [TestCase(19673, AwardType.NQSO, "2001", "ABC", "-XYZ1")]
        [TestCase(19674, AwardType.NQSO, "2001", "ABC", "-NQSO")]
        [TestCase(19675, AwardType.ISO, "2001", "ABC", "-ISO1")]
        [TestCase(19676, AwardType.PNQ, "2001", "ABC", "-PNQ1")]
        [TestCase(19677, AwardType.SSAR, "2001", "ABC", "-SSAR")]
        [TestCase(19678, AwardType.CSAR, "2001", "ABC", "-CSAR")]
        public void GrantNamingAtPlanLevel(int TC, AwardType awardType, string number, string prefix, string suffix)
        {
            // Edit plan
            var plan = new PlanDetailsGeneral(Driver, this.plan.Id.ToString(), SecuredPage).Load();
            plan.ClearGrantNamingBox();
            plan.EnterPlanPrefix(prefix);
            plan.EnterPlanNumber(number);
            plan.EnterPlanSuffix(suffix);
            PlanDetailsActions.Save();

            // Create grant
            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                Plan = this.plan.PlanName,
                EquityHolderCode = equityHolder.EquityHolderCode,
                PerformanceCycle = performanceCycleParameter.CycleScheduleName,
            };
            grantManager.Create(awardType);

            // Open grant and assert
            var page = grantManager.Open();
            Assert.That(page.Prefix, Is.EqualTo(prefix));
            Assert.That(page.Suffix, Is.EqualTo(suffix));
            Assert.That(page.GrantNumber, Is.EqualTo(number),
                "Bug 31206:UX - Grant Number from plan level is being ignored; " +
                "Bug 26732:UX - ISO grant number does not match plan's Grant Naming settings");
        }

        [Priority(1)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.CSAR)]
        public void ChangingGrantPrefixAndSuffix_TC33389(AwardType awardType)
        {
            var planGrantNumber = StaticRandom.GetInt(10000, 100000);
            var planGrantPrefix = StaticRandom.GetUppercaseLatinLetters(4);
            var planGrantSuffix = StaticRandom.GetUppercaseLatinLetters(4);
            var expectedGrantNumber1 = planGrantNumber.ToString();
            var expectedGrantNumber2 = (planGrantNumber + 1).ToString();

            var planDetails = new PlanDetailsGeneral(Driver, plan.Id, SecuredPage).Load();
            planDetails.ClearGrantNamingBox();
            planDetails.EnterPlanNumber(planGrantNumber.ToString());
            PlanDetailsActions.Save();

            new GrantManager(Driver, SecuredPage)
            {
                Plan = plan.PlanName,
                EquityHolderCode = equityHolder.EquityHolderCode,
                PerformanceCycle = performanceCycleParameter.CycleScheduleName,
            }.Create(awardType);

            planDetails.Reload();
            planDetails.EnterPlanPrefix(planGrantPrefix);
            planDetails.EnterPlanSuffix(planGrantSuffix);
            PlanDetailsActions.Save();

            new GrantManager(Driver, SecuredPage)
            {
                Plan = plan.PlanName,
                EquityHolderCode = equityHolder.EquityHolderCode,
                PerformanceCycle = performanceCycleParameter.CycleScheduleName,
            }.Create(awardType);

            GrantsList.Load().FilterByPlan(plan.PlanName);
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantNumber), Does.Contain(expectedGrantNumber1));
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantNumber), Does.Contain(expectedGrantNumber2));

            var grantProfile = GrantsList.OpenFirst(GrantsList.Column.GrantNumber, expectedGrantNumber1);
            Assert.That(grantProfile.Prefix, Is.EqualTo(planGrantPrefix));
            Assert.That(grantProfile.Suffix, Is.EqualTo(planGrantSuffix));
            Assert.That(grantProfile.GrantNumber, Is.EqualTo(expectedGrantNumber1));
            Assert.That(grantProfile.GrantNumberInTitle, Is.EqualTo($"{planGrantPrefix}{expectedGrantNumber1}{planGrantSuffix}"));

            GrantsList.Load().FilterByPlan(plan.PlanName);
            grantProfile = GrantsList.OpenFirst(GrantsList.Column.GrantNumber, expectedGrantNumber2);
            Assert.That(grantProfile.Prefix, Is.EqualTo(planGrantPrefix));
            Assert.That(grantProfile.Suffix, Is.EqualTo(planGrantSuffix));
            Assert.That(grantProfile.GrantNumber, Is.EqualTo(expectedGrantNumber2));
            Assert.That(grantProfile.GrantNumberInTitle, Is.EqualTo($"{planGrantPrefix}{expectedGrantNumber2}{planGrantSuffix}"));
        }

        [Priority(2)]
        [Test]
        public void PlanGrantNumberWithMultipleGrants_TC42663()
        {
            var planGrantNumber = StaticRandom.GetInt(10000, 100000);
            var expectedGrantNumber1 = planGrantNumber.ToString();
            var expectedGrantNumber2 = (planGrantNumber + 1).ToString();
            var expectedGrantNumber3 = (planGrantNumber + 2).ToString();
            var lastNamePrefix = GetNextName();

            var planDetails = new PlanDetailsGeneral(Driver, plan.Id, SecuredPage).Load();
            planDetails.ClearGrantNamingBox();
            planDetails.EnterPlanNumber(planGrantNumber.ToString());
            PlanDetailsActions.Save();

            var equityHolders = new EquityHolder[3];
            for (int i = 0; i < 3; i++)
            {
                equityHolders[i] = EquityHolderFactory.CreateEquityHolder(CompanyId, lastNamePrefix + i);
                equityHolders[i].Id = TestTemporaryEntities.CreateEquityHolder(equityHolders[i]);
            }

            var newGrantDetailsPage = NewGrantParticipant.Load()
                .SelectMultipleBySubstring(lastNamePrefix)
                .Next()
                .EnterGrantDate(DateTime.Today)
                .SelectPlan(plan.PlanName);
            newGrantDetailsPage.SelectNqsoGrantType().ClickLoadMarketPrice();
            newGrantDetailsPage.EnterSharesGranted(75);
            newGrantDetailsPage.SelectVestingTemplate(TestData.VestingTemplateName.OneMonth);
            newGrantDetailsPage.Next().Create();

            GrantsList.Load().FilterByPlan(plan.PlanName);
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantNumber), Does.Contain(expectedGrantNumber1));
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantNumber), Does.Contain(expectedGrantNumber2));
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantNumber), Does.Contain(expectedGrantNumber3));
        }
    }
}
