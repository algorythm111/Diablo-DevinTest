using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    [Category(TestCategory.TakesLongTime)]
    public class GrantOverrides : BaseDiabloTest
    {
        private GrantDetailsOverrides overridesPage;
        private EquityHolder equityHolder;
        private StockIncentivePlan plan;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);
        }

        [Priority(1)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.RSP)]
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.CPSUB)]
        public void GrantLevelOverride_TC29111(AwardType type)
        {
            int awardId = CreateAward(type);

            bool isOption = type == AwardType.ISO || type == AwardType.NQSO || type == AwardType.CSAR || type == AwardType.SSAR || type == AwardType.PNQ;

            // Grants -> Step into grant 
            if (awardId != 0)
                overridesPage = new GrantDetailsOverrides(Driver, type.GetDescription(), awardId.ToString(), SecuredPage).Load();

            // Add 3 records per Override type
            List<int> list = new List<int> { 1, 2, 3 };
            foreach (var item in list)
            {
                DateTime date = DateTime.Now.AddDays(item * (-1));
                overridesPage.AddExpence(date, item * 100);
                if (isOption)
                    overridesPage.AddOptionFairValue(date, date, item * 5);
                else
                    overridesPage.AddAwardFairValue(date, date, item * 5);
                overridesPage.AddForfeitureRate(date, item * 5);
                overridesPage.AddServicePeriodOverride(date, null, DateTime.Now.AddMonths(item * (-1)), true);
            }
            GrantDetailsActions.Save();
            Driver.Navigate().Refresh();
            overridesPage.Load();
            Assert.That(overridesPage.ExpenseGrid.Count, Is.EqualTo(3));
            if (isOption)
                Assert.That(overridesPage.FairValuesGrid.Count, Is.EqualTo(3));
            else
                Assert.That(overridesPage.FairAwardValuesGrid.Count, Is.EqualTo(3));
            Assert.That(overridesPage.ForfeitureRateGrid.Count, Is.EqualTo(3));
            Assert.That(overridesPage.ServicePeriodGrid.Count, Is.EqualTo(3));

            // Delete 1 record from each Override type
            overridesPage.ExpenseGrid.SelectRow(0);
            overridesPage.DeleteSelectedExpence();
            if (isOption)
            {
                overridesPage.FairValuesGrid.SelectRow(0);
                overridesPage.DeleteSelectedFairValue();
            }
            else
            {
                overridesPage.FairAwardValuesGrid.SelectRow(0);
                overridesPage.DeleteSelectedAwardFairValue();
            }
            overridesPage.ForfeitureRateGrid.SelectRow(0);
            overridesPage.DeleteSelectedForfeitureRates();
            overridesPage.ServicePeriodGrid.SelectRow(0);
            overridesPage.DeleteServicePeriods();
            GrantDetailsActions.Save();
            Driver.Navigate().Refresh();
            overridesPage.Load();
            Assert.That(overridesPage.ExpenseGrid.Count, Is.EqualTo(2));
            if (isOption)
                Assert.That(overridesPage.FairValuesGrid.Count, Is.EqualTo(2));
            else
                Assert.That(overridesPage.FairAwardValuesGrid.Count, Is.EqualTo(2));
            Assert.That(overridesPage.ForfeitureRateGrid.Count, Is.EqualTo(2));
            Assert.That(overridesPage.ServicePeriodGrid.Count, Is.EqualTo(2));
        }

        [Priority(1)]
        [TestCase(16774, AwardType.ISO, ExpenseOverrideFieldToChange.ExpenseToDate)]
        [TestCase(16783, AwardType.NQSO, ExpenseOverrideFieldToChange.ExpenseToDate)]
        [TestCase(16801, AwardType.SSAR, ExpenseOverrideFieldToChange.ExpenseToDate)]
        [TestCase(16792, AwardType.CSAR, ExpenseOverrideFieldToChange.ExpenseToDate)]
        [TestCase(16873, AwardType.PNQ, ExpenseOverrideFieldToChange.ExpenseToDate)]
        [TestCase(16828, AwardType.RSU, ExpenseOverrideFieldToChange.ExpenseToDate)]
        [TestCase(16819, AwardType.RSP, ExpenseOverrideFieldToChange.ExpenseToDate)]
        [TestCase(16810, AwardType.RSA, ExpenseOverrideFieldToChange.ExpenseToDate)]
        [TestCase(16837, AwardType.CRSU, ExpenseOverrideFieldToChange.ExpenseToDate)]
        [TestCase(16864, AwardType.CPSUB, ExpenseOverrideFieldToChange.ExpenseToDate)]
        [TestCase(16864, AwardType.CPSUM, ExpenseOverrideFieldToChange.ExpenseToDate)]
        [TestCase(16846, AwardType.PSSB, ExpenseOverrideFieldToChange.ExpenseToDate)]
        [TestCase(16846, AwardType.PSSM, ExpenseOverrideFieldToChange.ExpenseToDate)]
        [TestCase(16855, AwardType.PSUB, ExpenseOverrideFieldToChange.ExpenseToDate)]
        [TestCase(16855, AwardType.PSUM, ExpenseOverrideFieldToChange.ExpenseToDate)]
        [TestCase(16773, AwardType.ISO, ExpenseOverrideFieldToChange.CEExpenseToDate)]
        [TestCase(16782, AwardType.NQSO, ExpenseOverrideFieldToChange.CEExpenseToDate)]
        [TestCase(16800, AwardType.SSAR, ExpenseOverrideFieldToChange.CEExpenseToDate)]
        [TestCase(16791, AwardType.CSAR, ExpenseOverrideFieldToChange.CEExpenseToDate)]
        [TestCase(16872, AwardType.PNQ, ExpenseOverrideFieldToChange.CEExpenseToDate)]
        [TestCase(16827, AwardType.RSU, ExpenseOverrideFieldToChange.CEExpenseToDate)]
        [TestCase(16818, AwardType.RSP, ExpenseOverrideFieldToChange.CEExpenseToDate)]
        [TestCase(16809, AwardType.RSA, ExpenseOverrideFieldToChange.CEExpenseToDate)]
        [TestCase(16836, AwardType.CRSU, ExpenseOverrideFieldToChange.CEExpenseToDate)]
        [TestCase(16863, AwardType.CPSUB, ExpenseOverrideFieldToChange.CEExpenseToDate)]
        [TestCase(16863, AwardType.CPSUM, ExpenseOverrideFieldToChange.CEExpenseToDate)]
        [TestCase(16845, AwardType.PSSB, ExpenseOverrideFieldToChange.CEExpenseToDate)]
        [TestCase(16845, AwardType.PSSM, ExpenseOverrideFieldToChange.CEExpenseToDate)]
        [TestCase(16854, AwardType.PSUB, ExpenseOverrideFieldToChange.CEExpenseToDate)]
        [TestCase(16854, AwardType.PSUM, ExpenseOverrideFieldToChange.CEExpenseToDate)]
        [TestCase(16775, AwardType.ISO, ExpenseOverrideFieldToChange.VestedExpense)]
        [TestCase(16784, AwardType.NQSO, ExpenseOverrideFieldToChange.VestedExpense)]
        [TestCase(16802, AwardType.SSAR, ExpenseOverrideFieldToChange.VestedExpense)]
        [TestCase(16793, AwardType.CSAR, ExpenseOverrideFieldToChange.VestedExpense)]
        [TestCase(16874, AwardType.PNQ, ExpenseOverrideFieldToChange.VestedExpense)]
        [TestCase(16829, AwardType.RSU, ExpenseOverrideFieldToChange.VestedExpense)]
        [TestCase(16820, AwardType.RSP, ExpenseOverrideFieldToChange.VestedExpense)]
        [TestCase(16811, AwardType.RSA, ExpenseOverrideFieldToChange.VestedExpense)]
        [TestCase(16838, AwardType.CRSU, ExpenseOverrideFieldToChange.VestedExpense)]
        [TestCase(16865, AwardType.CPSUB, ExpenseOverrideFieldToChange.VestedExpense)]
        [TestCase(16865, AwardType.CPSUM, ExpenseOverrideFieldToChange.VestedExpense)]
        [TestCase(16847, AwardType.PSSB, ExpenseOverrideFieldToChange.VestedExpense)]
        [TestCase(16847, AwardType.PSSM, ExpenseOverrideFieldToChange.VestedExpense)]
        [TestCase(16856, AwardType.PSUB, ExpenseOverrideFieldToChange.VestedExpense)]
        [TestCase(16856, AwardType.PSUM, ExpenseOverrideFieldToChange.VestedExpense)]
        public void ChangeExpenseOverride(int tc, AwardType awardType, ExpenseOverrideFieldToChange fieldToChange)
        {
            DateTime today = DateTime.Today;
            var oldExpenseToDate = 100;
            var oldCEExpenseToDate = 200;
            var oldVestedExpense = 300;
            var newExpenseToDate = fieldToChange == ExpenseOverrideFieldToChange.ExpenseToDate ? 500 : oldExpenseToDate;
            var newCEExpenseToDate = fieldToChange == ExpenseOverrideFieldToChange.CEExpenseToDate ? 500 : oldCEExpenseToDate;
            var newVestedExpense = fieldToChange == ExpenseOverrideFieldToChange.VestedExpense ? 500 : oldVestedExpense;

            int awardId = CreateAward(awardType);
            overridesPage = new GrantDetailsOverrides(Driver, awardType.GetDescription(), awardId.ToString(), SecuredPage).Load();
            overridesPage.AddExpence(today, oldCEExpenseToDate, oldExpenseToDate, oldVestedExpense);
            GrantDetailsActions.Save();
            overridesPage.Reload();
            Assert.That(overridesPage.ExpenseGrid.Count, Is.EqualTo(1));

            overridesPage.AddExpence(today, newCEExpenseToDate, newExpenseToDate, newVestedExpense);
            new Alert(Driver).ExpectingWarning().Load().Close();
            Assert.That(overridesPage.ExpenseGrid.Count, Is.EqualTo(1));

            overridesPage.ExpenseGrid.SelectRow(0);
            overridesPage.DeleteSelectedExpence();
            Assert.That(overridesPage.ExpenseGrid.Count, Is.EqualTo(0));

            overridesPage.AddExpence(today, newCEExpenseToDate, newExpenseToDate, newVestedExpense);
            GrantDetailsActions.Save();
            overridesPage.Reload();
            Assert.That(overridesPage.ExpenseGrid.Count, Is.EqualTo(1));

            var data = overridesPage.ExpenseGrid.GetData();
            Assert.That(data.Rows.Count, Is.EqualTo(1));
            Assert.That(DiabloHelper.ParseDate(data.Rows[0].Field<string>("As Of Date")), Is.EqualTo(today));
            Assert.That(decimal.Parse(data.Rows[0].Field<string>("Expense To Date")), Is.EqualTo(newExpenseToDate));
            Assert.That(decimal.Parse(data.Rows[0].Field<string>("CE Expense To Date")), Is.EqualTo(newCEExpenseToDate));
            Assert.That(decimal.Parse(data.Rows[0].Field<string>("Vested Expense")), Is.EqualTo(newVestedExpense));
        }

        [Priority(1)]
        [TestCase(16779, AwardType.ISO)]
        [TestCase(16788, AwardType.NQSO)]
        [TestCase(16806, AwardType.SSAR)]
        [TestCase(16797, AwardType.CSAR)]
        [TestCase(16878, AwardType.PNQ)]
        [TestCase(16833, AwardType.RSU)]
        [TestCase(16824, AwardType.RSP)]
        [TestCase(16815, AwardType.RSA)]
        [TestCase(16842, AwardType.CRSU)]
        [TestCase(16869, AwardType.CPSUB)]
        [TestCase(16869, AwardType.CPSUM)]
        [TestCase(16851, AwardType.PSSB)]
        [TestCase(16851, AwardType.PSSM)]
        [TestCase(16860, AwardType.PSUB)]
        [TestCase(16860, AwardType.PSUM)]
        public void ChangeForfeitureRateOverride(int tc, AwardType awardType)
        {
            DateTime today = DateTime.Today;
            var oldForfeitureRate = 10;
            var newForfeitureRate = 15;

            int awardId = CreateAward(awardType);
            overridesPage = new GrantDetailsOverrides(Driver, awardType.GetDescription(), awardId.ToString(), SecuredPage).Load();
            overridesPage.AddForfeitureRate(today, oldForfeitureRate);
            GrantDetailsActions.Save();
            overridesPage.Reload();
            Assert.That(overridesPage.ForfeitureRateGrid.Count, Is.EqualTo(1));

            overridesPage.AddForfeitureRate(today, newForfeitureRate);
            new Alert(Driver).ExpectingWarning().Load().Close();
            Assert.That(overridesPage.ForfeitureRateGrid.Count, Is.EqualTo(1));

            overridesPage.ForfeitureRateGrid.SelectRow(0);
            overridesPage.DeleteSelectedForfeitureRates();
            Assert.That(overridesPage.ForfeitureRateGrid.Count, Is.EqualTo(0));

            overridesPage.AddForfeitureRate(today, newForfeitureRate);
            GrantDetailsActions.Save();
            overridesPage.Reload();
            Assert.That(overridesPage.ForfeitureRateGrid.Count, Is.EqualTo(1));

            var data = overridesPage.ForfeitureRateGrid.GetData();
            Assert.That(data.Rows.Count, Is.EqualTo(1));
            Assert.That(DiabloHelper.ParseDate(data.Rows[0].Field<string>("As Of Date")), Is.EqualTo(today));
            Assert.That(decimal.Parse(data.Rows[0].Field<string>("Forfeiture %")), Is.EqualTo(newForfeitureRate));
        }

        [Priority(1)]
        [TestCase(16776, AwardType.ISO, ServicePeriodOverrideFieldToChange.Dates)]
        [TestCase(16785, AwardType.NQSO, ServicePeriodOverrideFieldToChange.Dates)]
        [TestCase(16803, AwardType.SSAR, ServicePeriodOverrideFieldToChange.Dates)]
        [TestCase(16794, AwardType.CSAR, ServicePeriodOverrideFieldToChange.Dates)]
        [TestCase(16875, AwardType.PNQ, ServicePeriodOverrideFieldToChange.Dates)]
        [TestCase(16830, AwardType.RSU, ServicePeriodOverrideFieldToChange.Dates)]
        [TestCase(16821, AwardType.RSP, ServicePeriodOverrideFieldToChange.Dates)]
        [TestCase(16812, AwardType.RSA, ServicePeriodOverrideFieldToChange.Dates)]
        [TestCase(16839, AwardType.CRSU, ServicePeriodOverrideFieldToChange.Dates)]
        [TestCase(16866, AwardType.CPSUB, ServicePeriodOverrideFieldToChange.Dates)]
        [TestCase(16866, AwardType.CPSUM, ServicePeriodOverrideFieldToChange.Dates)]
        [TestCase(16848, AwardType.PSSB, ServicePeriodOverrideFieldToChange.Dates)]
        [TestCase(16848, AwardType.PSSM, ServicePeriodOverrideFieldToChange.Dates)]
        [TestCase(16857, AwardType.PSUB, ServicePeriodOverrideFieldToChange.Dates)]
        [TestCase(16857, AwardType.PSUM, ServicePeriodOverrideFieldToChange.Dates)]
        [TestCase(16777, AwardType.ISO, ServicePeriodOverrideFieldToChange.RecognizeStraightline)]
        [TestCase(16786, AwardType.NQSO, ServicePeriodOverrideFieldToChange.RecognizeStraightline)]
        [TestCase(16804, AwardType.SSAR, ServicePeriodOverrideFieldToChange.RecognizeStraightline)]
        [TestCase(16795, AwardType.CSAR, ServicePeriodOverrideFieldToChange.RecognizeStraightline)]
        [TestCase(16876, AwardType.PNQ, ServicePeriodOverrideFieldToChange.RecognizeStraightline)]
        [TestCase(16831, AwardType.RSU, ServicePeriodOverrideFieldToChange.RecognizeStraightline)]
        [TestCase(16822, AwardType.RSP, ServicePeriodOverrideFieldToChange.RecognizeStraightline)]
        [TestCase(16813, AwardType.RSA, ServicePeriodOverrideFieldToChange.RecognizeStraightline)]
        [TestCase(16840, AwardType.CRSU, ServicePeriodOverrideFieldToChange.RecognizeStraightline)]
        [TestCase(16867, AwardType.CPSUB, ServicePeriodOverrideFieldToChange.RecognizeStraightline)]
        [TestCase(16867, AwardType.CPSUM, ServicePeriodOverrideFieldToChange.RecognizeStraightline)]
        [TestCase(16849, AwardType.PSSB, ServicePeriodOverrideFieldToChange.RecognizeStraightline)]
        [TestCase(16849, AwardType.PSSM, ServicePeriodOverrideFieldToChange.RecognizeStraightline)]
        [TestCase(16858, AwardType.PSUB, ServicePeriodOverrideFieldToChange.RecognizeStraightline)]
        [TestCase(16858, AwardType.PSUM, ServicePeriodOverrideFieldToChange.RecognizeStraightline)]
        public void ChangeServicePeriodOverride(int tc, AwardType awardType, ServicePeriodOverrideFieldToChange fieldToChange)
        {
            DateTime today = DateTime.Today;
            DateTime oldBeginDate = DateTime.Today.AddMonths(1);
            DateTime oldEndDate = DateTime.Today.AddMonths(2);
            bool oldRecognizeStraightline = false;
            DateTime? newBeginDate = fieldToChange == ServicePeriodOverrideFieldToChange.Dates ? oldBeginDate.AddMonths(3) : (DateTime?)null;
            DateTime newEndDate = fieldToChange == ServicePeriodOverrideFieldToChange.Dates ? oldEndDate.AddMonths(3) : oldEndDate;
            bool newRecognizeStraightline = fieldToChange == ServicePeriodOverrideFieldToChange.RecognizeStraightline;

            int awardId = CreateAward(awardType);
            overridesPage = new GrantDetailsOverrides(Driver, awardType.GetDescription(), awardId.ToString(), SecuredPage).Load();
            overridesPage.AddServicePeriodOverride(today, oldBeginDate, oldEndDate, oldRecognizeStraightline);
            GrantDetailsActions.Save();
            overridesPage.Reload();
            Assert.That(overridesPage.ServicePeriodGrid.Count, Is.EqualTo(1));

            overridesPage.AddServicePeriodOverride(today, newBeginDate, newEndDate, newRecognizeStraightline);
            new Alert(Driver).ExpectingWarning().Load().Close();
            Assert.That(overridesPage.ServicePeriodGrid.Count, Is.EqualTo(1));

            overridesPage.ServicePeriodGrid.SelectRow(0);
            overridesPage.DeleteServicePeriods();
            Assert.That(overridesPage.ServicePeriodGrid.Count, Is.Zero);

            overridesPage.AddServicePeriodOverride(today, newBeginDate, newEndDate, newRecognizeStraightline);
            GrantDetailsActions.Save();
            overridesPage.Reload();
            Assert.That(overridesPage.ServicePeriodGrid.Count, Is.EqualTo(1));

            var data = overridesPage.ServicePeriodGrid.GetData();
            Assert.That(data.Rows.Count, Is.EqualTo(1));
            Assert.That(data.Rows[0].DateField("As Of Date"), Is.EqualTo(today));
            if (newBeginDate == null)
                Assert.That(data.Rows[0].StringField("Service Period Begin Date"), Is.Not.Empty);
            else
                Assert.That(data.Rows[0].DateField("Service Period Begin Date"), Is.EqualTo(newBeginDate));
            Assert.That(data.Rows[0].DateField("Service Period End Date"), Is.EqualTo(newEndDate));
            Assert.That(data.Rows[0].BooleanField("Recognize Unamortized Expense Straightline from the As of Date"), Is.EqualTo(newRecognizeStraightline));
        }

        [Priority(1)]
        [TestCase(16781, AwardType.ISO, FairValueOverrideFieldToChange.FairValue)]
        [TestCase(16790, AwardType.NQSO, FairValueOverrideFieldToChange.FairValue)]
        [TestCase(16808, AwardType.SSAR, FairValueOverrideFieldToChange.FairValue)]
        [TestCase(16799, AwardType.CSAR, FairValueOverrideFieldToChange.FairValue)]
        [TestCase(16880, AwardType.PNQ, FairValueOverrideFieldToChange.FairValue)]
        [TestCase(16780, AwardType.ISO, FairValueOverrideFieldToChange.Price)]
        [TestCase(16789, AwardType.NQSO, FairValueOverrideFieldToChange.Price)]
        [TestCase(16807, AwardType.SSAR, FairValueOverrideFieldToChange.Price)]
        [TestCase(16798, AwardType.CSAR, FairValueOverrideFieldToChange.Price)]
        [TestCase(16879, AwardType.PNQ, FairValueOverrideFieldToChange.Price)]
        public void ChangeOptionFairValueOverride(int tc, AwardType awardType, FairValueOverrideFieldToChange fieldToChange)
        {
            DateTime today = DateTime.Today;
            var trancheDate = today.AddDays(-5);
            var oldFairValue = 100;
            var oldVolatilityRate = 10;
            var oldExpectedTerm = 150;
            var oldMarketPriceAtGrant = 120;
            var oldRiskFreeInterestRate = 15;
            var oldDividentRate = 5;

            var newFairValue = oldFairValue + (fieldToChange == FairValueOverrideFieldToChange.FairValue ? 1 : 0);
            var newVolatilityRate = oldVolatilityRate + (fieldToChange == FairValueOverrideFieldToChange.Price ? 1 : 0);
            var newExpectedTerm = oldExpectedTerm + (fieldToChange == FairValueOverrideFieldToChange.FairValue ? 1 : 0);
            var newMarketPriceAtGrant = oldMarketPriceAtGrant + (fieldToChange == FairValueOverrideFieldToChange.Price ? 1 : 0);
            var newRiskFreeInterestRate = oldRiskFreeInterestRate + (fieldToChange == FairValueOverrideFieldToChange.FairValue ? 1 : 0);
            var newDividentRate = oldDividentRate + (fieldToChange == FairValueOverrideFieldToChange.Price ? 1 : 0);

            int awardId = CreateAward(awardType);
            overridesPage = new GrantDetailsOverrides(Driver, awardType.GetDescription(), awardId.ToString(), SecuredPage).Load();
            overridesPage.AddOptionFairValue(today, trancheDate, oldDividentRate, oldFairValue, oldVolatilityRate, oldExpectedTerm, oldMarketPriceAtGrant, oldRiskFreeInterestRate);
            GrantDetailsActions.Save();
            overridesPage.Reload();
            Assert.That(overridesPage.FairValuesGrid.Count, Is.EqualTo(1));

            overridesPage.AddOptionFairValue(today, trancheDate, newDividentRate, newFairValue, newVolatilityRate, newExpectedTerm, newMarketPriceAtGrant, newRiskFreeInterestRate);
            new Alert(Driver).ExpectingWarning().Load().Close();
            Assert.That(overridesPage.FairValuesGrid.Count, Is.EqualTo(1));

            overridesPage.FairValuesGrid.SelectRow(0);
            overridesPage.DeleteSelectedFairValue();
            Assert.That(overridesPage.FairValuesGrid.Count, Is.EqualTo(0));

            overridesPage.AddOptionFairValue(today, trancheDate, newDividentRate, newFairValue, newVolatilityRate, newExpectedTerm, newMarketPriceAtGrant, newRiskFreeInterestRate);
            GrantDetailsActions.Save();
            overridesPage.Reload();
            Assert.That(overridesPage.FairValuesGrid.Count, Is.EqualTo(1));

            var data = overridesPage.FairValuesGrid.GetData();
            Assert.That(data.Rows.Count, Is.EqualTo(1));
            Assert.That(DiabloHelper.ParseDate(data.Rows[0].Field<string>("As Of Date")), Is.EqualTo(today));
            Assert.That(decimal.Parse(data.Rows[0].Field<string>("Fair Value")), Is.EqualTo(newFairValue));
            Assert.That(decimal.Parse(data.Rows[0].Field<string>("Volatility Rate")), Is.EqualTo(newVolatilityRate));
            Assert.That(decimal.Parse(data.Rows[0].Field<string>("Expected Term")), Is.EqualTo(newExpectedTerm));
            Assert.That(decimal.Parse(data.Rows[0].Field<string>("Market Price")), Is.EqualTo(newMarketPriceAtGrant));
            Assert.That(decimal.Parse(data.Rows[0].Field<string>("Risk Free Rate")), Is.EqualTo(newRiskFreeInterestRate));
            Assert.That(decimal.Parse(data.Rows[0].Field<string>("Dividend Rate")), Is.EqualTo(newDividentRate));
            Assert.That(DiabloHelper.ParseDate(data.Rows[0].Field<string>("Tranche Date")), Is.EqualTo(trancheDate));
        }

        [Priority(1)]
        [TestCase(16835, AwardType.RSU, FairValueOverrideFieldToChange.FairValue)]
        [TestCase(16826, AwardType.RSP, FairValueOverrideFieldToChange.FairValue)]
        [TestCase(16817, AwardType.RSA, FairValueOverrideFieldToChange.FairValue)]
        [TestCase(16844, AwardType.CRSU, FairValueOverrideFieldToChange.FairValue)]
        [TestCase(16871, AwardType.CPSUB, FairValueOverrideFieldToChange.FairValue)]
        [TestCase(16871, AwardType.CPSUM, FairValueOverrideFieldToChange.FairValue)]
        [TestCase(16853, AwardType.PSSB, FairValueOverrideFieldToChange.FairValue)]
        [TestCase(16853, AwardType.PSSM, FairValueOverrideFieldToChange.FairValue)]
        [TestCase(16862, AwardType.PSUB, FairValueOverrideFieldToChange.FairValue)]
        [TestCase(16862, AwardType.PSUM, FairValueOverrideFieldToChange.FairValue)]
        [TestCase(16834, AwardType.RSU, FairValueOverrideFieldToChange.Price)]
        [TestCase(16825, AwardType.RSP, FairValueOverrideFieldToChange.Price)]
        [TestCase(16816, AwardType.RSA, FairValueOverrideFieldToChange.Price)]
        [TestCase(16843, AwardType.CRSU, FairValueOverrideFieldToChange.Price)]
        [TestCase(16870, AwardType.CPSUB, FairValueOverrideFieldToChange.Price)]
        [TestCase(16870, AwardType.CPSUM, FairValueOverrideFieldToChange.Price)]
        [TestCase(16852, AwardType.PSSB, FairValueOverrideFieldToChange.Price)]
        [TestCase(16852, AwardType.PSSM, FairValueOverrideFieldToChange.Price)]
        [TestCase(16861, AwardType.PSUB, FairValueOverrideFieldToChange.Price)]
        [TestCase(16861, AwardType.PSUM, FairValueOverrideFieldToChange.Price)]
        public void ChangeNonOptionFairValueOverride(int tc, AwardType awardType, FairValueOverrideFieldToChange fieldToChange)
        {
            DateTime today = DateTime.Today;
            var oldFairValue = 100;
            var oldMarketPrice = 120;
            var oldPurchasePrice = 150;

            var newFairValue = oldFairValue + (fieldToChange == FairValueOverrideFieldToChange.FairValue ? 1 : 0);
            var newMarketPrice = oldMarketPrice + (fieldToChange == FairValueOverrideFieldToChange.Price ? 1 : 0);
            var newPurchasePrice = oldPurchasePrice + (fieldToChange == FairValueOverrideFieldToChange.Price ? 1 : 0);

            int awardId = CreateAward(awardType);
            overridesPage = new GrantDetailsOverrides(Driver, awardType.GetDescription(), awardId.ToString(), SecuredPage).Load();
            overridesPage.AddAwardFairValue(today, today, oldFairValue, oldMarketPrice, oldPurchasePrice);
            GrantDetailsActions.Save();
            overridesPage.Reload();
            Assert.That(overridesPage.FairAwardValuesGrid.Count, Is.EqualTo(1));

            overridesPage.AddAwardFairValue(today, today, newFairValue, newMarketPrice, newPurchasePrice);
            new Alert(Driver).ExpectingWarning().Load().Close();
            Assert.That(overridesPage.FairAwardValuesGrid.Count, Is.EqualTo(1));

            overridesPage.FairAwardValuesGrid.SelectRow(0);
            overridesPage.DeleteSelectedAwardFairValue();
            Assert.That(overridesPage.FairAwardValuesGrid.Count, Is.EqualTo(0));

            overridesPage.AddAwardFairValue(today, today, newFairValue, newMarketPrice, newPurchasePrice);
            GrantDetailsActions.Save();
            overridesPage.Reload();
            Assert.That(overridesPage.FairAwardValuesGrid.Count, Is.EqualTo(1));

            var data = overridesPage.FairAwardValuesGrid.GetData();
            Assert.That(data.Rows.Count, Is.EqualTo(1));
            Assert.That(DiabloHelper.ParseDate(data.Rows[0].Field<string>("As Of Date")), Is.EqualTo(today));
            Assert.That(decimal.Parse(data.Rows[0].Field<string>("Fair Value")), Is.EqualTo(newFairValue));
            Assert.That(decimal.Parse(data.Rows[0].Field<string>("Market Price")), Is.EqualTo(newMarketPrice));
            Assert.That(decimal.Parse(data.Rows[0].Field<string>("Purchase Price")), Is.EqualTo(newPurchasePrice));
        }

        [Priority(3)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.RSP)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.CPSUB)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSUM)]
        public void DontAllowToModifyGrantOverrides_TC16778(AwardType awardType)
        {
            DateTime today = DateTime.Today;

            // Create an award and open its overrides page
            int awardId = CreateAward(awardType);
            overridesPage = new GrantDetailsOverrides(Driver, awardType.GetDescription(), awardId.ToString(), SecuredPage).Load();

            // Check that expense override cells are not editable

            overridesPage.AddExpence(today, 100, 200, 300);
            Assert.That(overridesPage.ExpenseGrid.Count, Is.EqualTo(1));

            Assert.That(overridesPage.ExpenseGrid.IsEditable("As Of Date", 0), Is.False);
            Assert.That(overridesPage.ExpenseGrid.IsEditable("Expense To Date", 0), Is.False);
            Assert.That(overridesPage.ExpenseGrid.IsEditable("CE Expense To Date", 0), Is.False);
            Assert.That(overridesPage.ExpenseGrid.IsEditable("Vested Expense", 0), Is.False);

            Driver.ScrollToTop();
            overridesPage.ExpenseGrid.SelectRow(0);
            overridesPage.DeleteSelectedExpence();
            Assert.That(overridesPage.ExpenseGrid.Count, Is.EqualTo(0));

            // Check that forfeiture rate override cells are not editable

            overridesPage.AddForfeitureRate(today, 5);
            Assert.That(overridesPage.ForfeitureRateGrid.Count, Is.EqualTo(1));

            Assert.That(overridesPage.ForfeitureRateGrid.IsEditable("As Of Date", 0), Is.False);
            Assert.That(overridesPage.ForfeitureRateGrid.IsEditable("Forfeiture %", 0), Is.False);

            Driver.ScrollToTop();
            overridesPage.ForfeitureRateGrid.SelectRow(0);
            overridesPage.DeleteSelectedForfeitureRates();
            Assert.That(overridesPage.ForfeitureRateGrid.Count, Is.EqualTo(0));

            // Check that service period override cells are not editable

            overridesPage.AddServicePeriodOverride(today, DateTime.Today.AddMonths(1), DateTime.Today.AddMonths(2), false);
            Assert.That(overridesPage.ServicePeriodGrid.Count, Is.EqualTo(1));

            Assert.That(overridesPage.ServicePeriodGrid.IsEditable("As Of Date", 0), Is.False);
            Assert.That(overridesPage.ServicePeriodGrid.IsEditable("Service Period Begin Date", 0), Is.False);
            Assert.That(overridesPage.ServicePeriodGrid.IsEditable("Service Period End Date", 0), Is.False);
            Assert.That(overridesPage.ServicePeriodGrid.IsEditable("Recognize Unamortized Expense Straightline from the As of Date", 0), Is.False);

            Driver.ScrollToTop();
            overridesPage.ServicePeriodGrid.SelectRow(0);
            overridesPage.DeleteServicePeriods();
            Assert.That(overridesPage.ServicePeriodGrid.Count, Is.EqualTo(0));

            // Check that fair value override cells are not editable

            if (awardType.IsOptionGrant())
            {
                overridesPage.AddOptionFairValue(today, today, 2, 30, 3, 4, 35, 8);
                Assert.That(overridesPage.FairValuesGrid.Count, Is.EqualTo(1));

                Assert.That(overridesPage.FairValuesGrid.IsEditable("As Of Date", 0), Is.False);
                Assert.That(overridesPage.FairValuesGrid.IsEditable("Fair Value", 0), Is.False);
                Assert.That(overridesPage.FairValuesGrid.IsEditable("Volatility Rate", 0), Is.False);
                Assert.That(overridesPage.FairValuesGrid.IsEditable("Expected Term", 0), Is.False);
                Assert.That(overridesPage.FairValuesGrid.IsEditable("Market Price", 0), Is.False);
                Assert.That(overridesPage.FairValuesGrid.IsEditable("Risk Free Rate", 0), Is.False);
                Assert.That(overridesPage.FairValuesGrid.IsEditable("Dividend Rate", 0), Is.False);
                Assert.That(overridesPage.FairValuesGrid.IsEditable("Tranche Date", 0), Is.False);

                Driver.ScrollToTop();
                overridesPage.FairValuesGrid.SelectRow(0);
                overridesPage.DeleteSelectedFairValue();
                Assert.That(overridesPage.FairValuesGrid.Count, Is.EqualTo(0));
            }
            else
            {
                overridesPage.AddAwardFairValue(today, today, 30, 35, 25);
                Assert.That(overridesPage.FairAwardValuesGrid.Count, Is.EqualTo(1));

                Assert.That(overridesPage.FairAwardValuesGrid.IsEditable("As Of Date", 0), Is.False);
                Assert.That(overridesPage.FairAwardValuesGrid.IsEditable("Fair Value", 0), Is.False);
                Assert.That(overridesPage.FairAwardValuesGrid.IsEditable("Market Price", 0), Is.False);
                Assert.That(overridesPage.FairAwardValuesGrid.IsEditable("Purchase Price", 0), Is.False);
                Assert.That(overridesPage.FairAwardValuesGrid.IsEditable("Tranche Date", 0), Is.False);

                Driver.ScrollToTop();
                overridesPage.FairAwardValuesGrid.SelectRow(0);
                overridesPage.DeleteSelectedAwardFairValue();
                Assert.That(overridesPage.FairAwardValuesGrid.Count, Is.EqualTo(0));
            }
        }

        [Priority(1)]
        [TestCase(15810, TermReason.DueToDisability)]
        [TestCase(15811, TermReason.ForCause)]
        public void ChangingPlanSettingsDoesntChangeProvisionOverrides(int tc, TermReason termReason)
        {
            const AwardType awardType = AwardType.NQSO;
            DateTime awardDate = DateTime.Today.AddMonths(-12);
            int monthsToVestAfterTermination = 24;

            // Create a plan.
            // Initially, the action for termination is set to "forfeit in 7 days"
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            var terminationAction = plan.TerminationConfigurations.Single(t => t.AwardType == awardType).TerminationConfigurations.Single(c => c.TerminationType == TerminationType.Disability);
            terminationAction.TerminationAction = TerminationAction.Forfeit;
            terminationAction.TerminationExercisePeriod = TerminationExercisePeriod.Days;
            terminationAction.TerminationExercisePeriodUnits = 7;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create equity holder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, null, awardDate);
            award.AwardNumber = GetNextName();
            TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the grant profile page and override the action with "continue to vest for 24 months"
            var grantProfilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            grantProfilePage.SelectTerminationAction(termReason, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, monthsToVestAfterTermination);
            grantProfilePage.Actions.Save();

            // Open the plan settings page and change the action to "forfeit in 0 months"
            var planTerminationSettingsPage = new PlanDetailsTermination(Driver, plan.Id.ToString(), SecuredPage).Load();
            var section = planTerminationSettingsPage.GetConfig(awardType);
            section.Set(termReason, TerminationAction.Forfeit, TerminationExercisePeriod.Months, 0);
            PlanDetailsActions.Save();

            // Terminate the participant as of 6 months ago
            var participantProfilePage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();
            participantProfilePage.Terminate(DateTime.Today.AddMonths(-6), termReason);

            // Open the grant profile page and verify that the action is still set to "continue to vest for 24 months"
            grantProfilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(grantProfilePage.TerminationAction(termReason), Is.EqualTo(TerminationAction.ContinueVest));
            Assert.That(grantProfilePage.TerminationExercisePeriod(termReason), Is.EqualTo(TerminationExercisePeriod.Months));
            Assert.That(grantProfilePage.TerminationPeriodUnits(termReason), Is.EqualTo(24));

            // Exercise the grant to verify it is not forfeited (as it would be if the override were not in effect)
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            NewOptionExercisePage.SaveExercise(DateTime.Today, ((IStockOption)award).SharesGranted, ExerciseStatus.Settled, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);
        }

        private int CreateAward(AwardType awardType)
        {
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id);
            award.AwardNumber = GetNextName();
            // Too many shares in ISO grants given to a single participant will lead to a 422(d) non-compliance warning.
            if (award is IStockOption)
            {
                ((IStockOption)award).SharesGranted = 20;
            }
            award = FixtureTemporaryEntities.CreateAndGetAward(award);
            return award.Id;
        }

        public enum ExpenseOverrideFieldToChange
        {
            ExpenseToDate,
            CEExpenseToDate,
            VestedExpense
        }

        public enum FairValueOverrideFieldToChange
        {
            FairValue,
            Price
        }

        public enum ServicePeriodOverrideFieldToChange
        {
            Dates,
            RecognizeStraightline
        }
    }
}
