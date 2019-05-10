using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using EM.Tests.Core;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Reports
{
    public class RunWebReport : BaseDiabloTest
    {
        // Bug 30993:UX - Some reports won't run as summary only
        [TestCase(16881, ReportsEnum.DisclosureRSAwardSummary, true/*, Ignore = "Bug 34947:UX - Disclosure RS Award Summary report is blank"*/)]
        [TestCase(16886, ReportsEnum.OptionSARExercises, true)]
        //[TestCase(16891, ReportsEnum.OptionsOutstanding, true)] // moved to RunWebReport2
        [TestCase(16896, ReportsEnum.OptionsOutstandingByDepartment, true)]
        [TestCase(16923, ReportsEnum.DeferredTaxOptionsExpirationbyAward, true)]
        [TestCase(16927, ReportsEnum.RestrictedStockDailyTransactionRecap, true)]
        [TestCase(16917, ReportsEnum.OptionForfeitures, true)]
        [TestCase(18267, ReportsEnum.BranchAssignments, true)]

        [TestCase(16882, ReportsEnum.DisclosureRSAwardSummary)]
        [TestCase(16887, ReportsEnum.OptionSARExercises)]
        [TestCase(16892, ReportsEnum.OptionsOutstanding)]
        [TestCase(16897, ReportsEnum.OptionsOutstandingByDepartment)]
        [TestCase(16929, ReportsEnum.RestrictedStockDailyTransactionRecap)]
        [TestCase(16936, ReportsEnum.OptionFutureVestingReport)]
        [TestCase(16942, ReportsEnum.RSCancellationReport)]
        [TestCase(16953, ReportsEnum.StockOptionDailyTransactionRecap)]
        [TestCase(16959, ReportsEnum.OptionFutureVestingReport)]
        [TestCase(18118, ReportsEnum.APICFAS12Pool)]
        [TestCase(18185, ReportsEnum.OptionsGranted)]

        // [TestCase(23408, ReportsEnum.RestrictedAwardStatus)] // moved to RunWebReport2
        [TestCase(23410, ReportsEnum.OptionSARExercises)]
        [TestCase(23413, ReportsEnum.AllAwardsExpenseAccrualbySubsidiary)]
        [TestCase(23416, ReportsEnum.OptionForfeitures)]
        [TestCase(23425, ReportsEnum.RSCancellationReport)]
        [TestCase(23426, ReportsEnum.DisclosureOptionDetail)]
        [TestCase(23427, ReportsEnum.EmployeeWagesReport)]
        [TestCase(23428, ReportsEnum.OptionFutureVestingReport)]
        [TestCase(23429, ReportsEnum.VestingTaxEventSummary)]
        [TestCase(23430, ReportsEnum.CapitalizationTableSummary)]
        [TestCase(23431, ReportsEnum.CommonEquivalentsDilutionSummary)]
        [TestCase(28852, ReportsEnum.DisclosureRSAwardSummary)]
        [TestCase(33942, ReportsEnum.Rule701OptionDetailReport)] // TODO run rerpot send time and compare number of records
        [TestCase(35588, ReportsEnum.CapTableAnalyticsDataValidationErrors)]

        [TestCase(0, ReportsEnum.AccountingEntriesLiabbyAwardType)]
        [TestCase(0, ReportsEnum.AccountingEntriesLiabbyBranch)]
        [TestCase(0, ReportsEnum.AccountingEntriesLiabbyCountry)]
        [TestCase(0, ReportsEnum.AccountingEntriesLiabbyDepartment)]
        [TestCase(0, ReportsEnum.AccountingEntriesLiabbyExpGroup)]
        [TestCase(0, ReportsEnum.AccountingEntriesLiabbyName)]
        [TestCase(0, ReportsEnum.AccountingEntriesLiabbyPlan)]
        [TestCase(0, ReportsEnum.AccountingEntriesLiabbySection)]
        [TestCase(0, ReportsEnum.AccountingEntriesLiabbySubsidiary)]
        [TestCase(0, ReportsEnum.AccountingEntriesLiabbyTaxEntity)]
        [TestCase(0, ReportsEnum.AccountingEntriesOptionsbyAwardType)]
        [TestCase(0, ReportsEnum.AccountingEntriesOptionsbyBranch)]
        [TestCase(0, ReportsEnum.AccountingEntriesOptionsbyCountry)]
        // [TestCase(0, ReportsEnum.AccountingEntriesOptionsbyDepartment)] // moved to RunWebReport2
        [TestCase(0, ReportsEnum.AccountingEntriesOptionsbyExpGroup)]
        [TestCase(0, ReportsEnum.AccountingEntriesOptionsbyName)]
        [TestCase(0, ReportsEnum.AccountingEntriesOptionsbyPlan)]
        [TestCase(0, ReportsEnum.AccountingEntriesOptionsbySection)]
        [TestCase(0, ReportsEnum.AccountingEntriesOptionsbySubsidiary)]
        [TestCase(0, ReportsEnum.AccountingEntriesOptionsbyTaxEntity)]
        [TestCase(0, ReportsEnum.AccountingEntriesRSbyAwardType)]
        [TestCase(0, ReportsEnum.AccountingEntriesRSbyBranch)]
        [TestCase(0, ReportsEnum.AccountingEntriesRSbyCountry)]
        [TestCase(0, ReportsEnum.AccountingEntriesRSbyDepartment)]
        //[TestCase(0, ReportsEnum.AccountingEntriesRSbyExpGroup)] // moved to RunWebReport2
        [TestCase(0, ReportsEnum.AccountingEntriesRSbyName)]
        [TestCase(0, ReportsEnum.AccountingEntriesRSbyPlan)]
        [TestCase(0, ReportsEnum.AccountingEntriesRSbySection)]
        //[TestCase(0, ReportsEnum.AccountingEntriesRSbySubsidiary)]] // moved to RunWebReport2
        [TestCase(0, ReportsEnum.AccountingEntriesRSbyTaxEntity)]

        [TestCase(0, ReportsEnum.AccountOpeningImportTemplate)]
        [TestCase(0, ReportsEnum.AwardExchangeReprice)]
        [TestCase(0, ReportsEnum.AwardForfeiturePctDetails)]
        [TestCase(0, ReportsEnum.AwardNoticeDownloadList)]
        [TestCase(0, ReportsEnum.AwardTreatmentatTerminationReport)]
        [TestCase(0, ReportsEnum.AwardVestingScheduleDetail)]
        [TestCase(0, ReportsEnum.BranchAssignments)]
        [TestCase(0, ReportsEnum.BrokerageOrders)]
        [TestCase(0, ReportsEnum.CancellationForfeitureExpirationsbySystemEntryDate)]
        [TestCase(0, ReportsEnum.CancellationForfeitureExpirationsbyTransactionDate)]
        //[TestCase(0, ReportsEnum.CapitalizationSummaryReport)]
        [TestCase(0, ReportsEnum.CapitalizationTableDetails)]
        [TestCase(0, ReportsEnum.CashDistributionofDividendEquivalentFractionalResidual)]
        [TestCase(0, ReportsEnum.CashSettledSARPayrollDistribution)]
        [TestCase(0, ReportsEnum.CommonEquivalentsCapitalizationOnly)]
        [TestCase(0, ReportsEnum.CommonEquivalentsDetailAllOthers)]
        [TestCase(0, ReportsEnum.CommonEquivalentsDetailRSandPerfRS)]
        [TestCase(0, ReportsEnum.CommonEquivalentsDilutionSummary)]
        [TestCase(0, ReportsEnum.CommonStockOutstanding)]
        [TestCase(0, ReportsEnum.CompanySettlementDistributionReport)]
        [TestCase(0, ReportsEnum.CostSharingDTAExpenseReconciliation)]
        [TestCase(0, ReportsEnum.CRSUCPSUPayoutReport)]

        //[TestCase(0, ReportsEnum.DeferredTaxDTATrackingOptions)]
        //[TestCase(0, ReportsEnum.DeferredTaxDTATrackingRS)]
        //[TestCase(0, ReportsEnum.DeferredTaxLiabilityAwardsCompExpense)]
        //[TestCase(0, ReportsEnum.DeferredTaxLiabilityAwardsForfeitures)]
        //[TestCase(0, ReportsEnum.DeferredTaxLiabilityAwardsSettlements)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionAwardsISODDs)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsCompExpensebyAward)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsCompExpensebyBranch)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsCompExpensebyCntry)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsCompExpensebyDept)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsCompExpensebyExpGrp)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsCompExpensebyName)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsCompExpensebyPlan)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsCompExpensebySect)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsCompExpensebySub)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsCompExpensebyTaxEnt)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExercisesbyAward)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExercisesbyBranch)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExercisesbyCntry)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExercisesbyDept)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExercisesbyExpGrp)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExercisesbyName)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExercisesbyPlan)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExercisesbySect)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExercisesbySub)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExercisesbyTaxEnt)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExpirationbyAward)]

        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExpirationbyBranch)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExpirationbyCntry)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExpirationbyDept)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExpirationbyExpGrp)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExpirationbyName)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExpirationbyPlan)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExpirationbySect)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExpirationbySub)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsExpirationbyTaxEnt)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsForfeitsbyAward)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsForfeitsbyBranch)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsForfeitsbyCntry)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsForfeitsbyDept)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsForfeitsbyExpGrp)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsForfeitsbyName)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsForfeitsbyPlan)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsForfeitsbySect)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsForfeitsbySub)]
        //[TestCase(0, ReportsEnum.DeferredTaxOptionsForfeitsbyTaxEnt)]
        //[TestCase(0, ReportsEnum.DeferredTaxReconciliationReport)]
        //[TestCase(0, ReportsEnum.DeferredTaxRestrictedStockExpensebyAward)]
        //[TestCase(0, ReportsEnum.DeferredTaxRestrictedStockExpensebyBranch)]
        //[TestCase(0, ReportsEnum.DeferredTaxRestrictedStockExpensebyCntry)]
        //[TestCase(0, ReportsEnum.DeferredTaxRestrictedStockExpensebyDept)]
        //[TestCase(0, ReportsEnum.DeferredTaxRestrictedStockExpensebyExpGrp)]
        //[TestCase(0, ReportsEnum.DeferredTaxRestrictedStockExpensebyName)]
        //[TestCase(0, ReportsEnum.DeferredTaxRestrictedStockExpensebyPlan)]
        //[TestCase(0, ReportsEnum.DeferredTaxRestrictedStockExpensebySect)]
        //[TestCase(0, ReportsEnum.DeferredTaxRestrictedStockExpensebySub)]
        //[TestCase(0, ReportsEnum.DeferredTaxRestrictedStockExpensebyTaxEnt)]
        //[TestCase(0, ReportsEnum.DeferredTaxRestrictedStockForfeitsbyAward)]
        //[TestCase(0, ReportsEnum.DeferredTaxRestrictedStockForfeitsbyBrnch)]

        [Priority(1)]
        public void ReportRunStandard(int TC, ReportsEnum report, bool isSummary = false)
        {
            ReportsManager.Load(report).IsSummary.SetSelect(isSummary);

            ReportsLauncher launcher;
            try
            {
                launcher = ReportLaunchActions.RunStandard();
            }
            catch (LoadableComponentException)
            {
                if (report == ReportsEnum.DisclosureRSAwardSummary)
                {
                    Assert.Inconclusive("Bug 34947:UX - Disclosure RS Award Summary report is blank");
                }
                throw;
            }

            Assert.That(launcher.CompanyName, Is.EqualTo(CompanyName));
            Assert.That(launcher.ReportName, Is.EqualTo(report.Name()));
            Assert.That(launcher.ReportCode, Is.EqualTo(report.Code()));
            Assert.That(launcher.ReportRunDateAsDateTime, Is.EqualTo(DateTime.Today).Within(TimeSpan.FromDays(1)));
            if (launcher.HasReportDateRange)
            {
                Assert.That(launcher.ReportFromAsDateTime, Is.EqualTo(new DateTime(1900, 1, 1)));
                Assert.That(launcher.ReportToAsDateTime, Is.EqualTo(DateTime.Now).Within(TimeSpan.FromDays(1)));
            }
            else
            {
                log.Warn($"Report {report} has no Report Date Range");
            }
        }
    }
}
