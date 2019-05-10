using EM.BusinessLogic.Plans;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Plans
{
    [Priority(3)]
    public class PlanEdit : BaseDiabloTest
    {
        PlanDetailsGeneral planDetailsGeneral;
        StockIncentivePlan Plan;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var planName = nameof(PlanEdit) + "_" + StaticRandom.GetString();

            Plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            Plan.EffectiveDate = DateTime.Today.AddYears(-2);
            Plan.PlanName = planName;
            Plan.ReserveShares = new List<ReserveShares> {
                    new ReserveShares
                    {
                        Shares = 4000000,
                        AsOfDate = DateTime.Today.AddMonths(-2),
                        Comment = nameof(PlanEdit),
                    }
            };
            Plan.Id = FixtureTemporaryEntities.CreatePlan(Plan);
        }

        [SetUp]
        public void SetUp()
        {
            planDetailsGeneral = new PlanDetailsGeneral(Driver, Plan.Id.ToString(), SecuredPage);
        }

        [Test]
        public void ChangePrefixForPNQ_TC22934()
        {
            string prefix = StaticRandom.GetString().Substring(0, 3);

            planDetailsGeneral.Load().EnterPnqPrefix(prefix).EnterPnqSuffix("");
            var planListPage = PlanDetailsActions.SaveAndExit();
            planListPage.FilterByName(Plan.PlanName);
            Assert.That(planListPage.Grid.Count, Is.EqualTo(1));

            var planDetailsPage = planListPage.OpenPlan(Plan.PlanName);
            Assert.True(planDetailsPage.PNQPrefixEnabled);
            Assume.That(planDetailsPage.PNQPrefixValue, Is.EqualTo(prefix), "Bug 31211:Grant prefix for specific grant type doesn't save");
        }

        [Test]
        public void ChangeSuffixForPNQ_TC22935()
        {
            string suffix = StaticRandom.GetString().Substring(0, 3);

            planDetailsGeneral.Load().EnterPnqSuffix(suffix).EnterPnqPrefix("");
            var planListPage = PlanDetailsActions.SaveAndExit();
            planListPage.FilterByName(Plan.PlanName);
            Assert.That(planListPage.Grid.Count, Is.EqualTo(1));

            var planDetailsPage = planListPage.OpenPlan(Plan.PlanName);
            Assert.True(planDetailsPage.PNQSuffixEnabled);
            Assume.That(planDetailsPage.PNQSuffixValue, Is.EqualTo(suffix), "Related to Bug 31211:Grant prefix for specific grant type doesn't save");
        }

        [Test]
        public void ChangeVolatilityLookbackTerm_TC31104()
        {
            planDetailsGeneral.Load();
            var accountingPage = PlanDetailsTabBar.OpenAccounting();
            accountingPage.CalculateVolatilityDynamically.Select();

            accountingPage.EnterDynamicVolatilityLookbackYears("5.556");
            Assert.True(DiabloHelper.IsInvalid(accountingPage.dynamicVolatilityLookbackYears));
            PlanDetailsActions.SaveExpectingError();

            accountingPage.EnterDynamicVolatilityLookbackYears("5.55");
            new WebDriverWait(Driver, TimeSpan.FromSeconds(5)).Until(d => !DiabloHelper.IsInvalid(accountingPage.dynamicVolatilityLookbackYears));
            Assert.False(DiabloHelper.IsInvalid(accountingPage.dynamicVolatilityLookbackYears));
            PlanDetailsActions.Save();
        }

        [Test]
        [Priority(2)]
        public void ChoicesForShareElection_TC24291()
        {
            var planTransactionsPage = new PlanDetailsTransactions(Driver, Plan.Id, SecuredPage).Load();
            Assert.That(planTransactionsPage.NqsoSellAll.Enabled);
            Assert.That(planTransactionsPage.NqsoSellRemaining.Enabled);
            Assert.That(planTransactionsPage.IsoSellAll.Enabled);
            Assert.That(planTransactionsPage.IsoSellRemaining.Enabled);
            Assert.That(planTransactionsPage.SsarSellAll.Enabled);
            Assert.That(planTransactionsPage.SsarSellRemaining.Enabled);
        }

        [Test]
        [Priority(2)]
        public void PlanFmvSettingsLabels_TC36163()
        {
            planDetailsGeneral.Load();
            var planDetailFmv = PlanDetailsTabBar.OpenFmv();
            Assert.That(planDetailFmv.OptionsSsarHeader1, Is.EqualTo("CALCULATION/PRICE"));
            Assert.That(planDetailFmv.OptionsSsarHeader2, Is.EqualTo("BASIS"));
            Assert.That(planDetailFmv.OptionsSsarHeader3, Is.EqualTo("PRICE DAY"));
            Assert.That(planDetailFmv.OptionsSsarHeader4, Is.EqualTo("EXCHANGE CLOSED RULE"));
            Assert.That(planDetailFmv.RsHeader1, Is.EqualTo("CALCULATION/PRICE"));
            Assert.That(planDetailFmv.RsHeader2, Is.EqualTo("BASIS"));
            Assert.That(planDetailFmv.RsHeader3, Is.EqualTo("PRICE DAY"));
            Assert.That(planDetailFmv.RsHeader4, Is.EqualTo("EXCHANGE CLOSED RULE"));
        }
    }
}