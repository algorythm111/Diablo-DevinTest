using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Securities
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class SecurityPrices : BaseDiabloTest
    {
        private SecurityDetailPrices securityDetailsPrices;
        private SecurityDetailBlackoutPeriods securityDetailsBlackoutPeriods;
        private Security security;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId);
            security.MarketPrices = new List<MarketPrice>();
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);
        }

        [SetUp]
        public void SetUp()
        {
            securityDetailsPrices = new SecurityDetailPrices(Driver, security.Id, SecuredPage);
            securityDetailsBlackoutPeriods = new SecurityDetailBlackoutPeriods(Driver, security.Id, SecuredPage);
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void SecurityPriceAddNew_TC18939()
        {
            var date = new DateTime(2016, 6, 1);
            var highPrice = 5.12m;
            var lowPrice = 2.12m;
            var closePrice = 3.12m;
            var specialPrice = 4.12m;

            DashboardPage.Load();
            securityDetailsPrices.Reload();
            securityDetailsPrices.Add(date, highPrice, lowPrice, closePrice, specialPrice);

            securityDetailsPrices.Reload();
            var actual = securityDetailsPrices.Load().GetPrice(date);
            Assert.That(actual, Is.Not.Null);
            Assert.That(actual.PriceDate, Is.EqualTo(date));
            Assert.That(actual.HighPrice, Is.EqualTo(highPrice));
            Assert.That(actual.LowPrice, Is.EqualTo(lowPrice));
            Assert.That(actual.ClosePrice, Is.EqualTo(closePrice));
            Assert.That(actual.SpecialPrice, Is.EqualTo(specialPrice));
        }

        [Test]
        [Priority(2)]
        public void SecurityPriceDelete_TC18941()
        {
            var date = new DateTime(2011, 1, 1);

            securityDetailsPrices.Reload();
            securityDetailsPrices.Add(date, 1, 1, 1, 1);
            Assert.That(securityDetailsPrices.GetPrice(date), Is.Not.Null);
            var alert = securityDetailsPrices.DeletePrice(date);
            Assert.That(alert.MessageText, Is.EqualTo("Deleted selected Market Prices"));

            securityDetailsPrices.Reload();
            Assert.That(securityDetailsPrices.GetPrice(date), Is.Null);
        }

        [Test]
        [Priority(2)]
        // [Category(TestCategory.ActiveBug)]
        public void SecurityPriceGettingErrorAfterCorrection_TC27355()
        {
            var date = new DateTime(2017, 7, 1);
            var priceLowest = 2.05m;
            var priceMiddle = 2.60m;
            var priceHighest = 2.75m;

            securityDetailsPrices.Reload();
            securityDetailsPrices.EnterPriceDate(date);
            securityDetailsPrices.EnterHighPrice(priceLowest);
            securityDetailsPrices.EnterLowPrice(priceHighest);
            securityDetailsPrices.EnterClosePrice(priceMiddle);

            var alert = securityDetailsPrices.AddNewExpectingError();
            Assert.That(alert.MessageText, Does.Contain("'High Price' must be greater than or equal to"));

            // correct price
            securityDetailsPrices.EnterHighPrice(priceHighest);
            securityDetailsPrices.EnterLowPrice(2.25m);
            Assume.That(securityDetailsPrices.AddNew, Throws.Nothing,
                "Bug 27353:UX - Entering a price and getting an error message after correction says missing fields (normal)");
        }

        [Test]
        [Priority(2)]
        // Bug 30994:UX - error saving security after adding a blackout period -- fixed
        public void BlackoutEditScreenShouldClearWhenCancelClicked_TC28355()
        {
            var periodName = GetNextName();
            DateTime beginDate = new DateTime(2001, 1, 1);
            DateTime endDate = new DateTime(2001, 1, 2);

            securityDetailsBlackoutPeriods.Reload();
            var modal = securityDetailsBlackoutPeriods.Actions.AddBlackoutPeriod();
            modal.EnterPeriodName(periodName);
            modal.EnterBeginDate(beginDate);
            modal.EnterEndDate(endDate);
            modal.AllEquityHolders.Select();
            modal.SaveAndClose();
            Assert.That(securityDetailsBlackoutPeriods.Grid.Count, Is.Not.Zero);

            modal = securityDetailsBlackoutPeriods.Open(0);
            modal.AllEquityHolders.Deselect();
            modal.Director.Select();
            modal.Cancel();

            modal = securityDetailsBlackoutPeriods.Open(0);
            Assert.That(modal.AllEquityHolders.Selected);
        }

        [Priority(1)]
        [Test]
        public void BlackoutPeriodAddNew_TC35376()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId, BusinessLogic.Securities.Enums.SecurityType.CommonStock);
            security.AddMarketPrices(DateTime.Today.AddDays(1), 7);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var sharesToExercise = (int)(award.ExercisableShares / 2);

            var securityDetailBlackoutPeriods = new SecurityDetailBlackoutPeriods(Driver, security.Id, SecuredPage);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            securityDetailBlackoutPeriods.Load();
            var modal = securityDetailBlackoutPeriods.Actions.AddBlackoutPeriod();
            modal.EnterPeriodName(GetNextName());
            modal.EnterBeginDate(DateTime.Today.AddDays(-7));
            modal.EnterEndDate(DateTime.Today.AddDays(7));
            modal.SaveAndClose();

            grantDetailsProfile.Load();
            var optionExercise = GrantDetailsActions.NewOptionExercise();
            optionExercise.SaveExercise(DateTime.Today, sharesToExercise, ExerciseStatus.Transacted, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);

            securityDetailBlackoutPeriods.Load();
            modal = securityDetailBlackoutPeriods.Open(0);
            modal.AllEquityHolders.Select();
            modal.TranTypesAll.Select();
            modal.SaveAndClose();

            grantDetailsProfile.Load();
            optionExercise = GrantDetailsActions.NewOptionExercise();
            optionExercise.EnterExerciseDate(DateTime.Today);
            optionExercise.EnterSharesToExercise(sharesToExercise);
            optionExercise.SelectExerciseMode(ExerciseStatus.Transacted);
            optionExercise.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            optionExercise.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            var alert = optionExercise.SaveExerciseExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Currently in Black Out"));

            securityDetailBlackoutPeriods.Load();
            modal = securityDetailBlackoutPeriods.Open(0);
            modal.EnterBeginDate(DateTime.Today);
            modal.EnterEndDate(DateTime.Today);
            modal.SaveAndClose();

            grantDetailsProfile.Load();
            optionExercise = GrantDetailsActions.NewOptionExercise();
            optionExercise.EnterExerciseDate(DateTime.Today);
            optionExercise.EnterSharesToExercise(sharesToExercise);
            optionExercise.SelectExerciseMode(ExerciseStatus.Transacted);
            optionExercise.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            optionExercise.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            alert = optionExercise.SaveExerciseExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Currently in Black Out"));
        }

        [Test]
        public void BlackoutPeriodAddNew_TC35584()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId, BusinessLogic.Securities.Enums.SecurityType.CommonStock);
            security.AddMarketPrices(DateTime.Today.AddDays(1), 7);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var securityDetailBlackoutPeriods = new SecurityDetailBlackoutPeriods(Driver, security.Id, SecuredPage);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            securityDetailBlackoutPeriods.Load();
            var modal = securityDetailBlackoutPeriods.Actions.AddBlackoutPeriod();
            modal.EnterPeriodName(GetNextName());
            modal.EnterBeginDate(DateTime.Today.AddDays(-7));
            modal.EnterEndDate(DateTime.Today.AddDays(7));
            modal.Cash.Select();
            modal.AllEquityHolders.Select();
            modal.SaveAndClose();

            grantDetailsProfile.Load();
            var optionExercise = GrantDetailsActions.NewOptionExercise();
            optionExercise.EnterExerciseDate(DateTime.Today);
            optionExercise.EnterSharesToExercise(award.ExercisableShares);
            optionExercise.SelectExerciseMode(ExerciseStatus.Transacted);
            optionExercise.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            optionExercise.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            var alert = optionExercise.SaveExerciseExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Currently in Black Out"));
        }

        [Test]
        [Priority(1)]
        public void SecurityPricesShouldRespectHighLowCloseInheritance_TC28721()
        {
            securityDetailsPrices.Reload();
            securityDetailsPrices.EnterPriceDate(DiabloHelper.Today());
            securityDetailsPrices.EnterHighPrice("50");
            securityDetailsPrices.EnterLowPrice("45");
            securityDetailsPrices.EnterClosePrice("59");

            Alert alert = null;
            Assume.That(() => alert = securityDetailsPrices.AddNewExpectingError(), Throws.Nothing,
                "Bug 28720:UX - Security Prices Not Respecting High, Low, Close inheritance");
            Assert.That(alert.MessageText, Does.Contain("close can not be greater than the High"));

            securityDetailsPrices.EnterClosePrice("48").AddNew();
        }

        [Test]
        [Priority(4)]
        public void SecurityPricesScrolling_TC22537()
        {
            // 1200 prices should make 3 pages: 500 + 500 + 200
            var security = SecurityFactory.CreateSecurity(CompanyId, BusinessLogic.Securities.Enums.SecurityType.CommonStock);
            security.MarketPrices = SecurityFactory.CreateRandomMarketPrices(DateTime.Today.AddDays(-1200), DateTime.Today);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var pricesPage = new SecurityDetailPrices(Driver, security.Id, SecuredPage).Load();

            // Keep scrolling until we reach the very bottom of the list
            var datesInGrid = new HashSet<DateTime>();
            do
            {
                datesInGrid.UnionWith(pricesPage.Grid.GetColumnOfDates(SecurityDetailPrices.Column.Date).OfType<DateTime>());
            }
            while (pricesPage.Grid.ScrollToBottom());

            Assert.That(datesInGrid, Does.Contain(security.MarketPrices.First().PriceDate));
            Assert.That(datesInGrid, Does.Contain(security.MarketPrices.Last().PriceDate));
            Assert.That(datesInGrid, Is.SubsetOf(security.MarketPrices.Select(p => p.PriceDate)));
        }
    }
}
