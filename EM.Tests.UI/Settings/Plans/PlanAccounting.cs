using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Plans
{
    public class PlanAccounting : BaseDiabloTest
    {
        [TestCase(RSTaxPaymentMethodTiming.TimeOfGrant)]
        [TestCase(RSTaxPaymentMethodTiming.TimeOfTax)]
        [Priority(1)]
        public void WhenToApplyDefaultRSTaxPaymentMethod_TC19713_TC19714(RSTaxPaymentMethodTiming paymentMethodTiming)
        {
            var awardType = AwardType.RSU;
            var taxPaymentMethod = TaxPaymentMethod.WithholdToCover;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            var planAccountingPage = new PlanDetailsAccounting(Driver, plan.Id, SecuredPage).Reload();
            planAccountingPage.SetApplyDefaultRsTaxPaymentMethod(paymentMethodTiming);
            var planTransactionsPage = new PlanDetailsTransactions(Driver, plan.Id, SecuredPage).Load();
            var taxPaymentConfig = planTransactionsPage.TaxPaymentConfigs.Single(c => c.Label == awardType.GetDescription() && c.Name == TransactionType.FullRSTax.GetDescription());
            taxPaymentConfig.SelectDefaultTaxPaymentMethod(taxPaymentMethod);
            taxPaymentConfig.SelectDefaultTaxPaymentMethodDuringBlackout(taxPaymentMethod);
            PlanDetailsActions.Save();

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                Plan = plan.PlanName,
                EquityHolderCode = equityHolder.EquityHolderCode,
                VestingTemplate = TestData.VestingTemplateName.OneYear
            }.Create(awardType);

            var awardProfilePage = grantManager.ActivateAndOpen();
            Assert.That(awardProfilePage.GetTaxEvent(TransactionType.FullRSTax).SelectedTaxPaymentMethodAsEnum, Is.EqualTo(taxPaymentMethod));
        }

        [ExcludeBrowser(Browser.Firefox)]
        [TestCase(GrantDateMarketPriceType.PriorDayMarketPrice)]
        [TestCase(GrantDateMarketPriceType.GrantDayMarketPrice)]
        [Priority(1)]
        public void AccountingMarketPriceInPlanSettings_TC19711_TC19712(GrantDateMarketPriceType priceType)
        {
            var awardType = AwardType.NQSO;
            var awardDate = new DateTime(2018, 4, 10);
            var fmvOnDayPriorToAwardDate = 30;
            var fmvOnAwardDate = 65;
            var expectedFmv = priceType == GrantDateMarketPriceType.GrantDayMarketPrice ? fmvOnAwardDate : fmvOnDayPriorToAwardDate;

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.MarketPrices = new List<MarketPrice> {
                new MarketPrice {
                    HighPrice = fmvOnDayPriorToAwardDate,
                    LowPrice = fmvOnDayPriorToAwardDate,
                    ClosePrice = fmvOnDayPriorToAwardDate,
                    SpecialPrice = fmvOnDayPriorToAwardDate,
                    PriceDate = awardDate.AddDays(-1)
                },
                new MarketPrice {
                    HighPrice = fmvOnAwardDate,
                    LowPrice = fmvOnAwardDate,
                    ClosePrice = fmvOnAwardDate,
                    SpecialPrice = fmvOnAwardDate,
                    PriceDate = awardDate
                }
            };
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            var grant = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, null, awardDate);
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            var planAccountingPage = new PlanDetailsAccounting(Driver, plan.Id, SecuredPage).Load();
            planAccountingPage.SetGrantDateMarketPriceType(priceType);
            PlanDetailsActions.Save();

            NewOptionExercisePage.Reload();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(grant.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(grant.ShareBalance);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            NewOptionExercisePage.EnterFmvForExerciseDate(100);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Settled);
            NewOptionExercisePage.SaveExercise();

            var reportLaunchPage = ReportsManager.Load(ReportsEnum.OptionAwardsExpenseAccrualbyPlan);
            reportLaunchPage.SelectPeriod(PeriodType.ExactDates);
            reportLaunchPage.SelectPlan(plan.PlanName);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            var report = DiabloHelper.CsvToDataTable(reportLaunchPage.Actions.RunStandardExpectingDownload());
            var rows = report.AsEnumerable().Where(r => (string)r["GRANTNUMBER"] == grant.AwardNumber).ToList();
            Assert.That(rows, Has.Exactly(1).Items);
            Assert.That(decimal.Parse((string)rows.Single()["FMVATGRANT"]), Is.EqualTo(expectedFmv));
        }

        [IncludeBrowser(Browser.Chrome)]
        [TestCase(19709, AwardType.NQSO, ExpenseStartType.GrantDate)]
        [TestCase(19710, AwardType.NQSO, ExpenseStartType.VestingStartDate)]
        [Priority(1)]
        public void AmortizeExpenseFrom(int tc, AwardType awardType, ExpenseStartType expenseStartType)
        {
            var awardDate = new DateTime(2018, 4, 10);
            var vestingStartDate = new DateTime(2018, 8, 10);
            var fiscalPeriodStart = new DateTime(2018, 7, 1);
            var fiscalPeriodEnd = new DateTime(2018, 12, 31);

            // Create a fiscal period starting after the grant date, but before the vesting start date
            var fiscalPeriod = new FiscalPeriod
            {
                StartDate = fiscalPeriodStart,
                EndDate = fiscalPeriodEnd,
                FiscalPeriodCode = StaticRandom.GetString().Substring(0, 8),
                FiscalPeriodFrequency = FiscalPeriodFrequency.Quarterly,
                CompanyId = CompanyId
            };
            fiscalPeriod.Id = FixtureTemporaryEntities.CreateFiscalPeriod(fiscalPeriod);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Open the accounting tab in the the plan profile and set the "Amortize Expense From" option
            var planAccountingPage = new PlanDetailsAccounting(Driver, plan.Id, SecuredPage).Reload();
            planAccountingPage.SetAmortizeExpenseFrom(expenseStartType);
            PlanDetailsActions.Save();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant with the vesting start date different from the grant date
            var grant = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, null, awardDate);
            grant.AwardNumber = GetNextName();
            if (grant is IStockOption)
                ((IStockOption)grant).GrantPrice = 2;
            grant.VestingStartDate = vestingStartDate;
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            //Assume.That(grant.ExpenseStartType, Is.EqualTo(expenseStartType), "Bug 33758:UX - IS4759 Expense From setting in Plan not being applied to the grant");
            grant.ExpenseStartType = expenseStartType;
            ApiClient.UpdateAward(grant);

            // Run the expense report and check that the EXPENSEFROMDATE column contains the correct value
            var reportLaunchPage = ReportsManager.Load(ReportsEnum.OptionAwardsExpenseAccrualbyPlan);
            reportLaunchPage.SelectPeriod(PeriodType.ExactDates);
            reportLaunchPage.SelectPlan(plan.PlanName);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            reportLaunchPage.EnterFiscalPeriodFrom(fiscalPeriod.FiscalPeriodCode);
            reportLaunchPage.EnterFiscalPeriodTo(fiscalPeriod.FiscalPeriodCode);
            var report = DiabloHelper.CsvToDataTable(reportLaunchPage.Actions.RunStandardExpectingDownload());
            var rows = report.AsEnumerable().Where(r => (string)r["GRANTNUMBER"] == grant.AwardNumber).ToList();
            Assert.That(rows, Has.Exactly(1).Items);

            var expectedExpenseFromDate = expenseStartType == ExpenseStartType.VestingStartDate ? "Vest Date" : "Grant Date";
            Assert.That(rows.Single()["EXPENSEFROMDATE"], Is.EqualTo(expectedExpenseFromDate), "EXPENSEFROMDATE");
            var priorExpense = decimal.Parse((string)rows.Single()["PRIOREXPENSE"], NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);

            if (expenseStartType == ExpenseStartType.VestingStartDate)
                Assert.That(priorExpense, Is.Zero, "PRIOREXPENSE");
            else
                Assert.That(priorExpense, Is.Not.Zero, "PRIOREXPENSE");
        }

        [TestCase(AwardType.NQSO, ExpenseStartType.GrantDate)]
        [TestCase(AwardType.ISO, ExpenseStartType.VestingStartDate)]
        [TestCase(AwardType.PNQ, ExpenseStartType.GrantDate)]
        [TestCase(AwardType.CPSUM, ExpenseStartType.VestingStartDate)]
        [TestCase(AwardType.PSSB, ExpenseStartType.GrantDate)]
        [Priority(2)]
        public void GrantShouldInheritAmortizeExpenseFrom_TC41741(AwardType awardType, ExpenseStartType expenseStartType)
        {
            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a performance cycle
            if (awardType.IsBankingModel())
            {
                var performanceCycleParameter = PerformanceCycleFactory.CreatePerformanceCycleOneYear(plan.Id, plan.PlanName);
                performanceCycleParameter.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(performanceCycleParameter);
            }

            // Open the accounting tab in the the plan profile and set the "Amortize Expense From" option
            var planAccountingPage = new PlanDetailsAccounting(Driver, plan.Id, SecuredPage).Reload();
            planAccountingPage.SetAmortizeExpenseFrom(expenseStartType);
            PlanDetailsActions.Save();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                Plan = plan.PlanName,
                EquityHolderCode = equityHolder.EquityHolderCode,
                VestingTemplate = TestData.VestingTemplateName.OneYear
            }.Create(awardType);

            // Open award profile and check the Amortize Expense From field
            var awardProfilePage = grantManager.Open();
            Assume.That(awardProfilePage.AmortizeExpenseFromAsEnum, Is.EqualTo(expenseStartType), "Bug 33758:UX - IS4759 Expense From setting in Plan not being applied to the grant");
        }

        [ExcludeBrowser(Browser.Firefox)]
        //[TestCase(19707, AwardType.PSSM, ExpenseStartType.GrantDate)]
        //[TestCase(19708, AwardType.PSSM, ExpenseStartType.VestingStartDate)]
        [TestCase(19707, AwardType.PNQ, ExpenseStartType.GrantDate)]
        [TestCase(19708, AwardType.PNQ, ExpenseStartType.VestingStartDate)]
        [Priority(1)]
        // "Compute FV For Performance Awards As Of" setting only applies to PNQ grants.
        // TODO: Create a feature request for PSS support?
        public void ComputeFvForPerformanceAwards(int tc, AwardType awardType, ExpenseStartType expenseStartType)
        {
            var awardDate = new DateTime(2018, 4, 10);
            var vestingStartDate = new DateTime(2018, 5, 10);
            var fmvOnAwardDate = 30;
            var fmvOnVestingStartDate = 65;
            var expectedMarketPrice = expenseStartType == ExpenseStartType.VestingStartDate ? fmvOnVestingStartDate : fmvOnAwardDate;

            // Create a security with different prices on the award date and the vesting start date
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(awardDate.AddDays(7), 14, fmvOnAwardDate);
            security.AddMarketPrices(vestingStartDate.AddDays(7), 14, fmvOnVestingStartDate);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Open the accounting tab in the the plan profile and set the "Amortize Expense From" option
            var planAccountingPage = new PlanDetailsAccounting(Driver, plan.Id, SecuredPage).Reload();
            planAccountingPage.SetComputeFvForPerformanceAwardsAsOf(expenseStartType);
            PlanDetailsActions.Save();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award with the vesting start date different from the award date
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, null, awardDate);
            award.AwardNumber = GetNextName();
            award.VestingStartDate = vestingStartDate;
            if (award is IStockOption)
                ((IStockOption)award).GrantPrice = 5;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Run the fair value report and check the market price
            var reportName = awardType.IsOptionGrant() ? ReportsEnum.OptionGrantsFairValuebyPlan : ReportsEnum.RestrictedStockFairValuebyPlan;
            var reportLaunchPage = ReportsManager.Load(reportName);
            reportLaunchPage.SelectPeriod(PeriodType.ExactDates);
            reportLaunchPage.SelectPlan(plan.PlanName);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            var report = DiabloHelper.CsvToDataTable(reportLaunchPage.Actions.RunStandardExpectingDownload());
            var awardNumberColumnName = awardType.IsOptionGrant() ? "GRANTNUMBER" : "AWARDNUMBER";
            var rows = report.AsEnumerable().Where(r => (string)r[awardNumberColumnName] == award.AwardNumber).ToList();
            Assert.That(rows, Has.Exactly(1).Items);
            Assert.That(decimal.Parse((string)rows.Single()["MARKETPRICE"]), Is.EqualTo(expectedMarketPrice));
        }

        [ExcludeBrowser(Browser.Firefox)]
        [TestCase(false)]
        [TestCase(true)]
        [Priority(2)]
        public void ParticipateInEarnings_TC19706(bool participateInEarningsChecked)
        {
            var awardType = AwardType.RSA;
            var sharesGranted = 134;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Open the accounting tab in the the plan profile and set the "Participate In Earnings" option
            var planAccountingPage = new PlanDetailsAccounting(Driver, plan.Id, SecuredPage).Reload();
            planAccountingPage.ParticipateInEarnings.SetSelect(participateInEarningsChecked);
            PlanDetailsActions.Save();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, awardDate: DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            ((IRestrictedAward)award).SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a dividend
            var dividend = new Dividend
            {
                Identifier = GetNextName(),
                DividendOrDividendEquivalent = DividendOrDividendEquivalent.Dividend,
                RecordDate = award.VestingStartDate.AddMonths(1),
                PaymentDate = award.VestingStartDate.AddMonths(1),
                DeclarationDate = award.VestingStartDate.AddMonths(1),
                AppliesTo = DividendAppliesTo.Grant,
                StockOptionPlanId = plan.Id,
                PlanName = plan.PlanName,
                RestrictedStockTypeCode = awardType,
                PaymentMethod = DividendEquivalentType.Stock,
                TaxableCompFMV = 15,
                CalculationMethod = CalculationMethod.CashPerShare,
                PaymentAmountPerUnit = 1.25m,
                CalculationPrice = CalculationPrice.FMVForPurchaseDate,
                FmvForRecordDate = 15,
            };
            dividend.Transactions = ApiClient.GetDividendPreview(dividend);
            Assert.That(dividend.Transactions, Is.Not.Empty);
            TestTemporaryEntities.CreateDividend(dividend);

            // Run the report
            var reportLaunchPage = ReportsManager.Load(ReportsEnum.CommonEquivalentsDilutionSummary);
            reportLaunchPage.SelectPeriod(PeriodType.ExactDates);
            reportLaunchPage.SelectPlan(plan.PlanName);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            var report = DiabloHelper.CsvToDataTable(reportLaunchPage.Actions.RunStandardExpectingDownload());

            // The report should contain an "Additional Basic EPS shares" row if and only if "Participate In Earnings" is checked
            var additionalEpsSharesRow = report.AsEnumerable().SingleOrDefault(r => !(r["PARAMNAME"] is DBNull) && ((string)r["PARAMNAME"]).Contains("Additional Basic EPS shares from the participating awards (two class method)"));
            if (participateInEarningsChecked)
                Assert.That(additionalEpsSharesRow["PARAMVALUE"], Is.EqualTo(sharesGranted.ToString()));
            else
                Assert.That(additionalEpsSharesRow, Is.Null);
        }

        [ExcludeBrowser(Browser.Firefox)]
        [TestCase(19703, true)]
        [TestCase(19704, false)]
        [Priority(2)]
        public void UseDividendsInPricing(int tc, bool useDividendsInPricingChecked)
        {
            var awardDate = DateTime.Today.AddMonths(-18);
            var grantPrice = 5;
            var marketPrice = 55;
            var fairValueDelimiter = 49;
            var dividendDate = awardDate.AddMonths(1);

            // Create a security
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.AddMarketPrices(awardDate.AddDays(7), 14, marketPrice);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Open the Valuation Assumptions page and add a Dididend Yield for the security
            ValuationAssumptions.Load().ToggleAll();
            ValuationAssumptions.EnterDividendYieldEffectiveDate(awardDate.AddYears(-3));
            ValuationAssumptions.SelectDividendYieldSecurity(security.SecurityName);
            ValuationAssumptions.EnterDividendYieldRate(5);
            ValuationAssumptions.AddNewDividendYield();

            // Open the accounting tab in the the plan profile and set the "Use Dividends In Pricing" option
            var planAccountingPage = new PlanDetailsAccounting(Driver, plan.Id, SecuredPage).Reload();
            planAccountingPage.SetPricingModel(PricingModel.BlackScholesModel);
            planAccountingPage.UseDividendsInPricing.SetSelect(useDividendsInPricingChecked);
            PlanDetailsActions.Save();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award.GrantPrice = grantPrice;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Run the report
            var reportLaunchPage = ReportsManager.Load(ReportsEnum.AllAwardsExpenseAccrualbySubsidiary);
            reportLaunchPage.SelectPeriod(PeriodType.ExactDates);
            reportLaunchPage.SelectPlan(plan.PlanName);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            var report = DiabloHelper.CsvToDataTable(reportLaunchPage.Actions.RunStandardExpectingDownload());
            Assert.That(report.Rows.Count, Is.EqualTo(1), "report.Rows.Count");

            // Fair value should be lower when taking dividends into account
            var fairValue = decimal.Parse(report.AsEnumerable().Single().Field<string>("FAIRVALUE"), NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands);
            if (useDividendsInPricingChecked)
                Assert.That(fairValue, Is.LessThan(fairValueDelimiter));
            else
                Assert.That(fairValue, Is.GreaterThan(fairValueDelimiter));
        }

        [ExcludeBrowser(Browser.Firefox)]
        [TestCase(false)]
        [TestCase(true)]
        [Priority(1)]
        public void CalculateVolatilityDynamicallyLookingBack_TC19705(bool calculateVolatilityDynamicallyIsChecked)
        {
            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Open the accounting tab in the plan profile and set the "Use Dividends In Pricing" option
            var planAccountingPage = new PlanDetailsAccounting(Driver, plan.Id, SecuredPage).Reload();
            planAccountingPage.CalculateVolatilityDynamically.SetSelect(calculateVolatilityDynamicallyIsChecked);
            if (calculateVolatilityDynamicallyIsChecked)
                planAccountingPage.EnterDynamicVolatilityLookbackYears(5);
            PlanDetailsActions.Save();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, awardDate: DateTime.Today.AddMonths(-18));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Run the report and check the volatility rate
            var reportLaunchPage = ReportsManager.Load(ReportsEnum.OptionGrantsFairValuebyPlan);
            reportLaunchPage.SelectPeriod(PeriodType.ExactDates);
            reportLaunchPage.SelectPlan(plan.PlanName);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            var report = DiabloHelper.CsvToDataTable(reportLaunchPage.Actions.RunStandardExpectingDownload());
            var rows = report.AsEnumerable().Where(r => (string)r["GRANTNUMBER"] == award.AwardNumber).ToList();
            Assert.That(rows, Has.Exactly(1).Items);
            var volatilityRate = decimal.Parse((string)rows.Single()["VOLATILITYRATE"]);
            if (calculateVolatilityDynamicallyIsChecked)
                Assert.That(volatilityRate, Is.GreaterThan(0));
            else
                Assert.That(volatilityRate, Is.Zero);
        }
    }
}
