using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.GrantsList;
using static EM.Tests.UI.Model.Diablo.SharedPages.UiGrid;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class GrantSuffix : BaseDiabloTest
    {
        StockIncentivePlan plan;
        EquityHolder equityHolder;
        PerformanceCycleParameter performanceCycleParameter;

        PlanDetailsGeneral planDetailsGeneral;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.GrantNamingRules.Add(GetGrantNamingRule(AwardType.NQSO));
            plan.GrantNamingRules.Add(GetGrantNamingRule(AwardType.ISO));
            plan.GrantNamingRules.Add(GetGrantNamingRule(AwardType.CSAR));
            plan.GrantNamingRules.Add(GetGrantNamingRule(AwardType.PNQ));
            plan.GrantNamingRules.Add(GetGrantNamingRule(AwardType.SSAR));
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            performanceCycleParameter = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            performanceCycleParameter.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(performanceCycleParameter);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            planDetailsGeneral = new PlanDetailsGeneral(Driver, plan.Id.ToString(), SecuredPage);

            GrantsList.Load();
            GrantsList.Grid.CustomizeColumns().Reset();

            var modal = GrantsList.Load().Grid.CustomizeColumns();
            // modal.Remove(Column.SharesVested, Column.OptionsExercised, Column.SharesReleased,
            //    Column.OptionsSharesCancelled, Column.UnvestedBalance, Column.Outstanding, Column.ExercisableShares);
            modal.Remove(modal.VisibleSelectedColumns);
            modal.Add(Column.ParticipantId, Column.GrantNumber, Column.SharesGranted, Column.GrantType, Column.Plan, Column.Prefix, Column.Suffix);
            modal.Ok();
        }

        GrantNamingRule GetGrantNamingRule(AwardType awardType)
        {
            return new GrantNamingRule()
            {
                AwardType = awardType,
                Prefix = " ",
                Suffix = " "
            };
        }

        // Bug 27131:UX - IS3992 Plan Grant Number Prefix & Suffix do not show on Grant list page view
        // Bug 31211:Grant prefix for specific grant type doesn't save

        [Priority(1)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.PNQ)] // extra
        [TestCase(AwardType.SSAR)] // extra

        // these are missing on planDetailsGeneral by default
        // [TestCase("RSA")]
        // [TestCase("RSU")]
        // [TestCase("SAR")]
        public void PlanGrantNumberPrefixSuffixShouldShowOnGrantListPage_TC27960(AwardType awardType)
        {
            var prefix = StaticRandom.GetString().Substring(0, 5);
            var suffix = StaticRandom.GetString().Substring(0, 5);

            planDetailsGeneral.Load();
            planDetailsGeneral.GrantNamingRules.Single(r => r.AwardType == awardType).EnterPrefix(prefix).EnterSuffix(suffix);
            PlanDetailsActions.Save();

            var grant = new GrantManager(Driver, SecuredPage)
            {
                Plan = plan.PlanName,
                PerformanceCycle = performanceCycleParameter.CycleScheduleName,
                EquityHolderCode = equityHolder.EquityHolderCode,
            }.Create(awardType);

            var list = grant.FilterGrant();
            Assert.That(list.Grid.Count, Is.EqualTo(1));
            var gridPrefix = list.Grid.GetColumn(Column.Prefix).Single();
            var gridSuffix = list.Grid.GetColumn(Column.Suffix).Single();
            Assert.That(gridPrefix, Is.EqualTo(prefix));
            Assert.That(gridSuffix, Is.EqualTo(suffix));

            var profile = grant.Open();
            Assert.That(profile.Prefix, Is.EqualTo(prefix));
            Assert.That(profile.Suffix, Is.EqualTo(suffix));
        }

        [Priority(1)]
        [TestCase("PREFIX", SortMode.Ascending)]
        [TestCase("PREFIX", SortMode.Descending)]
        [TestCase("SUFFIX", SortMode.Ascending)]
        [TestCase("SUFFIX", SortMode.Descending)]
        public void GrantListSortByPrefixSuffix_TC31170(string column, SortMode mode)
        {
            GrantsList.Load();
            GrantsList.Grid.SortBy(column, mode);
        }
    }
}
