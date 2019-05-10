using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc.TemporaryCompany
{
    [Category(TestCategory.TakesLongTime)]
    public class AccountingModels : BaseDiabloTempCompanyTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private VestingTemplate vestingTemplate;
        private EquityHolder equityHolder;

        [SetUp]
        public void SetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.AddMarketPrices(DateTime.Today.AddYears(1), 366 * 6, 50);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = security.SecurityName;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            vestingTemplate = VestingTemplateFactory.CreateOneMonth("One Month");
            vestingTemplate.Id = TestTemporaryEntities.CreateVestingTemplate(vestingTemplate);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [ExcludeBrowser(Browser.Firefox)]
        [TestCase(19679, AwardType.NQSO, PricingModel.BlackScholesModel, GrantLifeModel.SingleLife, ExpenseAllocation.StraightLine, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19680, AwardType.NQSO, PricingModel.FASBMinimumValueModel, GrantLifeModel.SingleLife, ExpenseAllocation.StraightLine, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19681, AwardType.NQSO, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.StraightLine, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19682, AwardType.NQSO, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.Graded, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(0, AwardType.NQSO, PricingModel.FASBMinimumValueModel, GrantLifeModel.SingleLife, ExpenseAllocation.Graded, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(0, AwardType.NQSO, PricingModel.FASBMinimumValueModel, GrantLifeModel.SingleLife, ExpenseAllocation.StraightLine, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.AllAwardsUseModifiedStraightLine)]
        [TestCase(0, AwardType.NQSO, PricingModel.FASBMinimumValueModel, GrantLifeModel.SingleLife, ExpenseAllocation.Graded, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.AllAwardsUseModifiedStraightLine)]
        [TestCase(19683, AwardType.NQSO, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.Graded, ExpenseAllocation.Graded, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19684, AwardType.NQSO, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.Graded, ExpenseAllocation.Graded, StraightLineExpensingMethod.ISONQSplitAwardsUseModifiedSL)]

        [TestCase(19685, AwardType.RSA, PricingModel.BlackScholesModel, GrantLifeModel.SingleLife, ExpenseAllocation.StraightLine, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(0, AwardType.RSA, PricingModel.FASBMinimumValueModel, GrantLifeModel.SingleLife, ExpenseAllocation.Graded, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19686, AwardType.RSA, PricingModel.FASBMinimumValueModel, GrantLifeModel.SingleLife, ExpenseAllocation.StraightLine, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19687, AwardType.RSA, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.StraightLine, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19688, AwardType.RSA, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.Graded, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19689, AwardType.RSA, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.Graded, ExpenseAllocation.Graded, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19690, AwardType.RSA, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.Graded, ExpenseAllocation.Graded, StraightLineExpensingMethod.ISONQSplitAwardsUseModifiedSL)]

        [TestCase(19691, AwardType.RSU, PricingModel.BlackScholesModel, GrantLifeModel.SingleLife, ExpenseAllocation.StraightLine, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19692, AwardType.RSU, PricingModel.FASBMinimumValueModel, GrantLifeModel.SingleLife, ExpenseAllocation.StraightLine, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19693, AwardType.RSU, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.StraightLine, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19694, AwardType.RSU, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.Graded, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19695, AwardType.RSU, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.Graded, ExpenseAllocation.Graded, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19696, AwardType.RSU, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.Graded, ExpenseAllocation.Graded, StraightLineExpensingMethod.ISONQSplitAwardsUseModifiedSL)]

        [TestCase(19697, AwardType.PNQ, PricingModel.BlackScholesModel, GrantLifeModel.SingleLife, ExpenseAllocation.StraightLine, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19698, AwardType.PNQ, PricingModel.FASBMinimumValueModel, GrantLifeModel.SingleLife, ExpenseAllocation.StraightLine, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19699, AwardType.PNQ, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.StraightLine, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19700, AwardType.PNQ, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.Graded, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19701, AwardType.PNQ, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.Graded, ExpenseAllocation.Graded, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(19702, AwardType.PNQ, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.Graded, ExpenseAllocation.Graded, StraightLineExpensingMethod.ISONQSplitAwardsUseModifiedSL)]

        [TestCase(0, AwardType.PSSM, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.Graded, ExpenseAllocation.StraightLine, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [TestCase(0, AwardType.PSSM, PricingModel.FASBMinimumValueModel, GrantLifeModel.MultipleLife, ExpenseAllocation.StraightLine, ExpenseAllocation.Graded, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL)]
        [Priority(2)]
        public void AccountingModel(int tc, AwardType awardType, PricingModel pricingModel, GrantLifeModel grantLifeModel, ExpenseAllocation expenseAllocationNonPerformance, ExpenseAllocation expenseAllocationPerformance, StraightLineExpensingMethod straightLineExpensingMethod)
        {
            // Q: How to distinguish FASB Minimum Value from Black Scholes?
            // A: Black Scholes fair value of an option grant increases as the volatility rate increases. 
            // FASB Minimum Value doesn't depend on the volatility rate.

            // Q: How to distinguish Straight Line from Graded?
            // A: With Pure Straight Line, the expense halfway through the vesting period will be 50% of the total expense. 
            // With Modified Straight Line -- [1st tranche] + [2nd tranche]
            // With Graded -- [1st tranche] + [2nd tranche]  + 2/3*[3rd tranche] + 1/2*[4th tranche].

            // Q: How to distinguish Single Life from Multiple Life?
            // A: With Single Life, the fair value report has a single value for the whole grant.
            // With Multiple Life, there is a fair value for each tranche.

            // Q: How to distinguish Single Life from Multiple Life for RS?
            // A: There is no difference for RS.

            // Q: Does Single Life vs Multiple Life have any effect on the expense calculation?
            // A: Expense using Multiple Life should be less than expense using Single Life.

            // Q: Should the "Expense Allocation Performance Awards" setting apply to PNQ?
            // A: No

            var awardDate = DateTime.Today.AddYears(-3);
            var reportDate = DateTime.Today.AddYears(-1);
            var expenseAllocation = awardType.IsPerformance() && !awardType.IsOptionGrant() ? expenseAllocationPerformance : expenseAllocationNonPerformance;

            // Open the accounting tab in the plan profile and set the accounting model options
            var planAccountingPage = new PlanDetailsAccounting(Driver, plan.Id, SecuredPage).Reload();
            planAccountingPage.SetPricingModel(pricingModel);
            planAccountingPage.SetGrantLifeModel(grantLifeModel);
            planAccountingPage.SetExpenseAllocationNonPerformance(expenseAllocationNonPerformance);
            planAccountingPage.SetExpenseAllocationPerformance(expenseAllocationPerformance);
            planAccountingPage.SetStraightLineExpensingMethod(straightLineExpensingMethod);
            PlanDetailsActions.Load().Save();

            // Create an expected term in days after vesting so that Single Life expense and Multiple Life expense are different
            ApiClient.CreateExpectedLife(new PricingTermExpectedLife
            {
                AsOfDate = new DateTime(2001, 1, 1),
                DaysAfterVest = 180
            });

            // Create a template for uneven vesting
            var vestingTemplate = VestingTemplateFactory.CreateYears(10m, 10m, 40m, 40m);
            vestingTemplate.Id = ApiClient.SaveVestingTemplate(vestingTemplate, false).CheckSuccess().CreatedIds.Single();

            // Create a performance cycle
            if (awardType.IsBankingModel())
            {
                var performanceCycle = PerformanceCycleFactory.CreatePerformanceCycle(plan, vestingTemplate, GetNextName());
                performanceCycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(performanceCycle);
            }

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestingTemplate.Id, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            if (award is IStockOption)
                ((IStockOption)award).GrantPrice = 2;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Run the fair value report and check if there is a single row or a row per tranche
            if (awardType.IsOptionGrant())
            {
                var fairValueRows = GetFairValueReportRows(plan.PlanName);
                Assert.That(fairValueRows.Count, Is.EqualTo(grantLifeModel == GrantLifeModel.MultipleLife && awardType.IsOptionGrant() ? 4 : 1));
            }

            // Run the expense report
            var oldRow = GetAwardExpenseReportRow(plan.PlanName, award.AwardNumber, reportDate);

            // Add a volatility rate
            var volatilityRate = new VolatilityRate
            {
                AllExpectedTerms = true,
                Rate = 250,
                SecurityId = security.Id,
                EffectiveDate = award.GrantDate.AddDays(-1)
            };
            TestTemporaryEntities.CreateVolatilityRate(volatilityRate);

            // Run the expense report again an see if the fair value has changed
            var newRow = GetAwardExpenseReportRow(plan.PlanName, award.AwardNumber, reportDate);

            if (pricingModel == PricingModel.BlackScholesModel && awardType.IsOptionGrant())
                Assert.That(newRow.DecimalField("FAIRVALUE"), Is.GreaterThan(oldRow.DecimalField("FAIRVALUE")));
            else
                Assert.That(newRow.DecimalField("FAIRVALUE"), Is.EqualTo(oldRow.DecimalField("FAIRVALUE")));

            // Check which fraction of the total expense is the current expense 
            var currentExpense = newRow.DecimalField("CURRENTEXPENSE");
            var totalExpense = newRow.DecimalField("TOTALEXPENSE");
            double expectedFractionOfTotalExpense;
            if (expenseAllocation == ExpenseAllocation.Graded)
                expectedFractionOfTotalExpense = 0.6667;
            else if (expenseAllocation == ExpenseAllocation.StraightLine)
            {
                if (straightLineExpensingMethod == StraightLineExpensingMethod.AllAwardsUseModifiedStraightLine)
                    expectedFractionOfTotalExpense = 0.2;
                else
                    expectedFractionOfTotalExpense = 0.5;
            }
            else
                throw new ArgumentException($"grantLifeModel = {grantLifeModel}; expenseAllocation = {expenseAllocation}");
            Assert.That(currentExpense / totalExpense, Is.EqualTo(expectedFractionOfTotalExpense).Within(0.02), "CURRENTEXPENSE / TOTALEXPENSE");

            if (grantLifeModel == GrantLifeModel.MultipleLife)
            {
                // Change the grant life model to Single Life
                planAccountingPage = new PlanDetailsAccounting(Driver, plan.Id, SecuredPage).Reload();
                planAccountingPage.SetGrantLifeModel(GrantLifeModel.SingleLife);
                PlanDetailsActions.Load().Save();

                // Run the expense report again an see if the expense has changed
                var rowSingleLife = GetAwardExpenseReportRow(plan.PlanName, award.AwardNumber, reportDate);

                if (awardType.IsOptionGrant())
                    Assert.That(rowSingleLife.DecimalField("TOTALEXPENSE"), Is.GreaterThan(newRow.DecimalField("TOTALEXPENSE")));
                else
                    Assert.That(rowSingleLife.DecimalField("TOTALEXPENSE"), Is.EqualTo(newRow.DecimalField("TOTALEXPENSE")));
            }
        }

        [TestCase(19683, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL, false)]
        [TestCase(19684, StraightLineExpensingMethod.ISONQSplitAwardsUseModifiedSL, false)]
        [TestCase(19683, StraightLineExpensingMethod.GreaterOfPureOrModifiedSL, true)]
        [TestCase(19684, StraightLineExpensingMethod.ISONQSplitAwardsUseModifiedSL, true)]
        public void ExpensingMethodForSplitISO(int tc, StraightLineExpensingMethod straightLineExpensingMethod, bool split)
        {
            var awardType = AwardType.ISO;
            var awardDate = DateTime.Today.AddYears(-3);
            var reportDate = DateTime.Today.AddYears(-1);
            var expenseAllocation = ExpenseAllocation.StraightLine;

            // Open the accounting tab in the plan profile and set the accounting model options
            var planAccountingPage = new PlanDetailsAccounting(Driver, plan.Id, SecuredPage).Reload();
            planAccountingPage.SetPricingModel(PricingModel.FASBMinimumValueModel);
            planAccountingPage.SetGrantLifeModel(GrantLifeModel.MultipleLife);
            planAccountingPage.SetExpenseAllocationNonPerformance(expenseAllocation);
            planAccountingPage.SetExpenseAllocationPerformance(expenseAllocation);
            planAccountingPage.SetStraightLineExpensingMethod(straightLineExpensingMethod);
            PlanDetailsActions.Load().Save();

            // Create a template for uneven vesting
            var vestingTemplate = VestingTemplateFactory.CreateYears(10m, 10m, 40m, 40m);
            vestingTemplate.Id = TestTemporaryEntities.CreateVestingTemplate(vestingTemplate);

            // Create an award
            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestingTemplate.Id, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 30000;
            award.GrantPrice = 2;
            award = ApiClient.CreateAndGetAward(award, true);

            // Process an ISO split
            if (split)
            {
                var adjustmentResult = ApiClient.AdjustISO422(award.Id);
                Assert.That(adjustmentResult, Is.EqualTo("Shares have been appropriately allocated to conform to IRC Section 422 vesting limits."));
            }

            // Run the expense report and check which fraction of the total expense is the current expense 
            var reportRow = GetAwardExpenseReportRow(plan.PlanName, award.AwardNumber, reportDate);
            var currentExpense = reportRow.DecimalField("CURRENTEXPENSE");
            var totalExpense = reportRow.DecimalField("TOTALEXPENSE");
            double expectedFractionOfTotalExpense;
            if (expenseAllocation == ExpenseAllocation.Graded)
                expectedFractionOfTotalExpense = 0.6667;
            else if (expenseAllocation == ExpenseAllocation.StraightLine)
            {
                if (split && straightLineExpensingMethod == StraightLineExpensingMethod.AllAwardsUseModifiedStraightLine)
                    expectedFractionOfTotalExpense = 0.2;
                else
                    expectedFractionOfTotalExpense = 0.5;
            }
            else
                throw new ArgumentException($"expenseAllocation = {expenseAllocation}");
            Assert.That(currentExpense / totalExpense, Is.EqualTo(expectedFractionOfTotalExpense).Within(0.02), "CURRENTEXPENSE / TOTALEXPENSE");
        }

        private DataRow GetAwardExpenseReportRow(string planName, string awardNumber, DateTime date)
        {
            var reportLaunchPage = ReportsManager.Load(ReportsEnum.AllAwardsExpenseAccrualbySubsidiary);
            reportLaunchPage.SelectPeriod(PeriodType.ExactDates);
            reportLaunchPage.SelectPlan(planName);
            reportLaunchPage.EnterReportToDate(date);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            var report = DiabloHelper.CsvToDataTable(reportLaunchPage.Actions.RunStandardExpectingDownload());
            return report.AsEnumerable().Single(r => (string)r["AWARDNUMBER"] == awardNumber);
        }

        private IEnumerable<DataRow> GetFairValueReportRows(string planName)
        {
            var reportLaunchPage = ReportsManager.Load(ReportsEnum.OptionGrantsFairValuebyPlan);
            reportLaunchPage.SelectPeriod(PeriodType.ExactDates);
            reportLaunchPage.SelectPlan(planName);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            var report = DiabloHelper.CsvToDataTable(reportLaunchPage.Actions.RunStandardExpectingDownload());
            return report.AsEnumerable();
        }
    }
}
