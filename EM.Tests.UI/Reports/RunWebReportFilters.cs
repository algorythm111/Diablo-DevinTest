using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Reports
{
    public class RunWebReportFilters : BaseDiabloTest
    {
        [Priority(1)]
        [TestCase(16899, ReportsEnum.OptionsOutstandingByDepartment, "Leave")]
        [TestCase(16939, ReportsEnum.PayrollTaxReport, "Active")]
        [TestCase(16940, ReportsEnum.PayrollTaxReport, "Leave")]
        [TestCase(16941, ReportsEnum.PayrollTaxReport, "Terminated")]
        [TestCase(16943, ReportsEnum.RSCancellationReport, "Active")]
        [TestCase(16944, ReportsEnum.RSCancellationReport, "Terminated")]
        [TestCase(16960, ReportsEnum.OptionFutureVestingReport, "Terminated")]
        public void ReportRunWebWithParticipantStatus(int TC, ReportsEnum report, string participantStatus)
        {
            var page = ReportsManager.Load(report);
            page.SelectParticipantStatusInRadioList(participantStatus);
            var launcher = ReportLaunchActions.RunStandard();
            Assert.That(launcher.TitleParametersAsString, Does.Contain($"Status={participantStatus}"));
            CheckReport(launcher, report);
        }

        [TestCase(18193, ReportsEnum.RestrictedStockFutureVesting)]
        [TestCase(23713, ReportsEnum.OptionsGranted)]
        [Priority(2)]
        public void ReportRunWithFutureDateRange(int TC, ReportsEnum reportsEnum)
        {
            var from = DateTime.Today.AddYears(5);
            var to = DateTime.Today.AddYears(5).AddMonths(1);

            var page = ReportsManager.Load(reportsEnum);
            page.EnterReportFromDate(from);
            page.EnterReportToDate(to);

            var launcher = ReportLaunchActions.RunStandard();
            Assert.That(launcher.CompanyName, Is.EqualTo(CompanyName));
            Assert.That(launcher.ReportName, Is.EqualTo(reportsEnum.Name()));
            Assert.That(launcher.ReportCode, Is.EqualTo(reportsEnum.Code()));
            Assert.That(launcher.HasReportDateRange, "HasReportDateRange");
            Assert.That(launcher.ReportFromAsDateTime, Is.EqualTo(from));
            Assert.That(launcher.ReportToAsDateTime, Is.EqualTo(to).Within(TimeSpan.FromDays(1)));
            Assert.That(launcher.ReportRunDateAsDateTime, Is.EqualTo(DateTime.Today).Within(TimeSpan.FromDays(1)));
            Assert.That(launcher.NoElementsDisplayed, "NoElementsDisplayed");
        }

        [TestCase(24285, ReportsEnum.AllAwardsExpenseAccrualbySubsidiary)]
        [Priority(2)]
        public void ReportRunWithFutureAwardDateRange(int TC, ReportsEnum reportsEnum)
        {
            var page = ReportsManager.Load(reportsEnum);
            var launcher = ReportLaunchActions.RunStandard();
            CheckReport(launcher, reportsEnum);
            launcher.Dispose();

            page = ReportsManager.Load(reportsEnum);
            page.SelectPeriod(PeriodType.ExactDates);
            page.EnterAwardFromDate(DateTime.Now.AddMonths(1));
            page.EnterAwardToDate(DateTime.Now.AddMonths(2));
            launcher = ReportLaunchActions.RunStandard();
            CheckReport(launcher, reportsEnum);
            Assert.That(launcher.NoElementsDisplayed, "NoElementsDisplayed");
        }

        [TestCase(24288, ReportsEnum.RestrictedStockExpenseAccrualbyAwardType)]
        [Priority(2)]
        public void ReportRunWebWithPastAwardDateRange(int TC, ReportsEnum ReportsEnum)
        {
            var fromDate = new DateTime(2016, 1, 1);
            var toDate = new DateTime(2016, 12, 31);

            var page = ReportsManager.Load(ReportsEnum);
            page.EnterAwardFromDate(fromDate);
            page.EnterAwardToDate(toDate);
            var launcher = ReportLaunchActions.RunStandard();
            var dates = launcher.GetColumns("Award Date").Where(s => !string.IsNullOrEmpty(s)).Select(s => DiabloHelper.ParseDate(s));
            Assert.That(dates, Is.Not.Empty.And.All.LessThanOrEqualTo(toDate).And.All.GreaterThanOrEqualTo(fromDate));
        }

        [ExcludeBrowser(Browser.IE, "Poor performance (test issue)")]
        [TestCase(24286, ReportsEnum.RestrictedStockExpenseAccrualbyAwardType, Category = TestCategory.IE)]
        [TestCase(24288, ReportsEnum.RestrictedStockExpenseAccrualbyAwardType)]
        [Priority(2)]
        public void ReportRunRestrictedStockExpenseAccrualByAwardType_TC24286(int TC, ReportsEnum reportsEnum)
        {
            ReportsManager.Load(reportsEnum);
            var launcher = ReportLaunchActions.RunStandard();
            var tableNames = launcher.ReportTableHeaders;
            var tables = launcher.Tables;
            var tableColumns = tables.First().Columns;

            var allRows = tables.SelectMany(x => x.Data.AsEnumerable()).ToList();
            var grandTotalRow = allRows.Single(r => r.Field<string>(0).StartsWith("Grand "));
            var totalRows = allRows.Where(r =>
            {
                var field0 = r.Field<string>(0).Trim();
                return field0.EndsWith("Total") && !field0.StartsWith("Grand ") && !tableNames.Any(h => field0.StartsWith(h));
            }).ToList();

            Assert.That(grandTotalRow.ItemArray, Is.Not.Empty);
            Assert.That(totalRows.Select(x => x.ItemArray.Length), Is.Not.Empty.And.All.Not.Zero);

            var logLines = new List<string>();
            logLines.Add("Totals and Grand Totals:");
            logLines.AddRange(totalRows.Select(x => string.Join("\t", x.ItemArray)));
            logLines.Add(string.Join("\t", grandTotalRow.ItemArray));
            log.Debug(string.Join(Environment.NewLine, logLines));

            //Assert.Multiple(() =>
            //{
            for (int i = 0; i < grandTotalRow.ItemArray.Length; i++)
            {
                decimal total;
                if (decimal.TryParse((string)grandTotalRow.ItemArray[i], out total))
                {
                    if (tableColumns[i] == "Shares Awarded")
                        Assert.That(totalRows.Sum(t => decimal.Parse((string)t.ItemArray[i])), Is.EqualTo(total).Within(1), tableColumns[i]);
                    else
                    {
                        Assert.That(totalRows.Sum(t => decimal.Parse((string)t.ItemArray[i])),
                            Is.EqualTo(total).Within(1), tableColumns[i]);
                        Assume.That(totalRows.Sum(t => decimal.Parse((string)t.ItemArray[i])),
                            Is.EqualTo(total).Within(0.01m), tableColumns[i],
                            "Bug 41153: Inconsistent rounding in Restricted Stock - Expense Accrual report");
                    }
                }
            }
            //});
        }

        [TestCase(ReportsEnum.RestrictedStockExpenseAccrualbyAwardType)]
        [Priority(2)]
        public void RestrictedStockExpenseAccrualRounding(ReportsEnum reportsEnum)
        {
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var rsa = AwardFactory.CreateRSA(FixtureEntityBin.EquityHolder.BusinessObject.Id, plan.Id,
                TestData.VestingTemplateId.Cliff, DateTime.Today.AddMonths(-1));
            rsa.SharesGranted = 15.6m;
            TestTemporaryEntities.CreateAndGetAward(rsa, true);

            var rsu = AwardFactory.CreateRSU(FixtureEntityBin.EquityHolder.BusinessObject.Id, plan.Id,
                TestData.VestingTemplateId.Cliff, DateTime.Today.AddMonths(-1));
            rsu.SharesGranted = 12.8m;
            TestTemporaryEntities.CreateAndGetAward(rsu, true);

            var reportPage = ReportsManager.Load(reportsEnum);
            reportPage.SelectPlan(plan.PlanName);
            reportPage.SelectPeriod(PeriodType.ExactDates);
            var launcher = ReportLaunchActions.RunStandard();
            Assert.That(launcher.Tables, Has.One.Items, "launcher.Tables");

            var rows = launcher.Tables.Single().Data.AsEnumerable();
            var rsaTotal = rows.Single(r => r.StringField("Award Type") == "RSA Total").DecimalField("Shares Awarded");
            var rsuTotal = rows.Single(r => r.StringField("Award Type") == "RSU Total").DecimalField("Shares Awarded");
            var grandTotal = rows.Single(r => r.StringField("Award Type") == "Grand Totals").DecimalField("Shares Awarded");

            Assume.That(grandTotal, Is.EqualTo(rsaTotal + rsuTotal), "Bug 41153: Inconsistent rounding in Restricted Stock - Expense Accrual report");
        }

        [TestCase(ReportsEnum.ParticipantSummary)]
        [Priority(2)]
        public void ReportRunWithPastDateRange_TC28812(ReportsEnum reportsEnum)
        {
            var fromDate = new DateTime(1900, 1, 1);
            var toDate = new DateTime(2016, 12, 31);

            ReportsManager.Load(reportsEnum)
                .EnterReportFromDate(fromDate)
                .EnterReportToDate(toDate);

            var launcher = ReportLaunchActions.RunStandard();

            Assert.That(launcher.CompanyName, Is.EqualTo(CompanyName));
            Assert.That(launcher.ReportName, Is.EqualTo(reportsEnum.Name()));
            Assert.That(launcher.ReportCode, Is.EqualTo(reportsEnum.Code()));
            Assert.That(launcher.ReportRunDateAsDateTime, Is.EqualTo(DateTime.Today).Within(TimeSpan.FromDays(1)));
            Assert.That(launcher.HasReportDateRange, "HasReportDateRange");
            Assert.That(launcher.ReportFromAsDateTime, Is.EqualTo(fromDate));
            Assert.That(launcher.ReportToAsDateTime, Is.EqualTo(toDate).Within(TimeSpan.FromDays(1)));
        }

        [Test]
        [Priority(2)]
        public void NameAndAddressReportDoesNotContainTimeInDates_TC23719()
        {
            var report = ReportsManager.RunStandard(ReportsEnum.NameAndAddress);
            var hireDates = report.GetColumn("HireDate");
            var terminationDates = report.GetColumn("TerminationDate");
            var dates = hireDates.Concat(terminationDates).Where(s => !string.IsNullOrWhiteSpace(s));

            foreach (var date in dates)
            {
                log.Debug("Testing date string: " + date);
                DateTime.Parse(date, CultureInfo.InvariantCulture);
            }
        }

        [Test]
        [Priority(1)]
        public void ReportRunWebExpenseAccrualGrantNumberLink_TC27552()
        {
            var page = ReportsManager.Load(ReportsEnum.AllAwardsExpenseAccrualbySubsidiary);
            page.SelectPeriod(PeriodType.Monthly);
            var launcher = ReportLaunchActions.RunStandard();
            var table = launcher.Tables.First();
            var index = table.Columns.TakeWhile(x => x != "Award Number").Count();
            var awardNumer = table.Data.Rows[0].Field<string>("Award Number");
            var subreport = table.OpenReport(0, index);
            Assert.That(subreport.Contains(awardNumer));
        }

        /// <summary>
        /// 1. Select a grant that has multiple exercises.  
        /// 2. Reports > Run Reports > Participant Summary
        /// 3. Filter for the grant that was identified in step 1:
        /// Result: Exercises on the report need to match exactly what is in the transaction.
        /// </summary>
        [Test]
        [Priority(1)]
        public void RunParticipantSummaryReportMultipleExercisesOnGrant_TC28569()
        {
            var reportsEnum = ReportsEnum.ParticipantSummary;
            var awardDate = DateTime.SpecifyKind(DateTime.Now.AddDays(-5), DateTimeKind.Unspecified);
            var exerciseDates = new[]
            {
                awardDate.AddDays(2),
                awardDate.AddDays(3),
                awardDate.AddDays(4),
            };

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateISO(equityHolder.Id, awardDate: awardDate);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            foreach (var date in exerciseDates)
            {
                var exercise = TransactionFactory.CreateExerciseSubmission(award);
                exercise.ExerciseDate = date;
                exercise.SharesToExercise = 10;
                exercise.FMVforExerciseDate = 50;
                exercise.ExerciseStatus = ExerciseStatus.Transacted;
                exercise.Id = TestTemporaryEntities.CreateExercise(exercise);
            }

            var page = ReportsManager.Load(reportsEnum);
            page.AddParticipantToFilter(equityHolder.LastName);
            var launcher = ReportLaunchActions.RunStandard();
            var list = launcher.GetReportCells();

            foreach (var date in exerciseDates)
            {
                Assert.That(list.Where(x => x.Value() == DiabloHelper.Date(date)), Has.Exactly(1).Items, date.ToShortDateString());
            }
        }

        [Test]
        [Priority(2)]
        public void OptionGroupPricingReportReturnsWithNoError_TC30321()
        {
            const ReportsEnum reportsEnum = ReportsEnum.DisclosureOptionGroupPricing;
            var page = ReportsManager.Load(reportsEnum);
            page.EnterPriceRange("0-50, 50.10-100");
            var report = ReportLaunchActions.RunStandard();
            CheckReport(report, reportsEnum);
        }

        [Test]
        [Priority(2)]
        public void OptionForfeituresReportPullingDetailsFromLastGrantIntoThePlanTotalLine_TC30397()
        {
            var reportsEnum = ReportsEnum.OptionForfeitures;
            var fromDate = new DateTime(2017, 9, 1);
            var toDate = new DateTime(2017, 9, 30);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var equityHolder2 = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder2.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder2);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, fromDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var award2 = AwardFactory.CreateNQSO(equityHolder2.Id, plan.Id, TestData.VestingTemplateId.Cliff, fromDate);
            award2.AwardNumber = GetNextName();
            award2 = TestTemporaryEntities.CreateAndGetAward(award2, true);

            equityHolder.EquityHolderCompanyInfo.Status = EquityHolderStatus.Terminated;
            equityHolder.EquityHolderCompanyInfo.StatusAsOf = fromDate.AddDays(10);
            equityHolder.EquityHolderCompanyInfo.TerminationType = TermReason.ForCause.GetDescription();
            ApiClient.UpdateEquityHolder(equityHolder);

            equityHolder2.EquityHolderCompanyInfo.Status = EquityHolderStatus.Terminated;
            equityHolder2.EquityHolderCompanyInfo.StatusAsOf = fromDate.AddDays(20);
            equityHolder2.EquityHolderCompanyInfo.TerminationType = TermReason.ForCause.GetDescription();
            ApiClient.UpdateEquityHolder(equityHolder2);

            ReportsManager.Load(reportsEnum)
                .EnterReportFromDate(fromDate)
                .EnterReportToDate(toDate)
                .SelectPeriod(PeriodType.ExactDates)
                .SelectPlan(plan.PlanName);
            var report = ReportLaunchActions.RunStandard();

            Assert.That(report.CompanyName, Is.EqualTo(CompanyName));
            Assert.That(report.ReportName, Is.EqualTo(reportsEnum.Name()));
            Assert.That(report.ReportCode, Is.EqualTo(reportsEnum.Code()));
            Assert.That(report.ReportFromAsDateTime, Is.EqualTo(fromDate).Within(TimeSpan.FromDays(1)));
            Assert.That(report.ReportToAsDateTime, Is.EqualTo(toDate).Within(TimeSpan.FromDays(1)));
            Assert.That(report.ReportRunDateAsDateTime, Is.EqualTo(DateTime.Today).Within(TimeSpan.FromDays(1)));

            var ccc = report.Data.Columns;

            var participantRows = report.Data.AsEnumerable().Where(r => r.StringField("ID") != "");
            var grantTypeRow = report.Data.AsEnumerable().Single(r => r.StringField("Name") == "NQSO Total");
            var planRow = report.Data.AsEnumerable().Single(r => r.StringField("Name") == plan.PlanName + " Total");
            var grandTotalsRow = report.Data.AsEnumerable().Single(r => r.StringField("Name") == "Grand Totals");
            var totalsRows = new[] { grantTypeRow, planRow, grandTotalsRow };

            var columnsThatShouldBeBlankInTotals = new[] {
                "ID",
                "Option Type",
                "Option Number",
                "Grant Date",
                "Grant Price",
                "Forfeiture Date",
                "Forfeiture Reason",
                "Vested Balance",
                "Vested Expiration"
            };
            Assert.That(columnsThatShouldBeBlankInTotals.Select(c => grantTypeRow.StringField(c)), Has.All.Empty);
            Assert.That(columnsThatShouldBeBlankInTotals.Select(c => planRow.StringField(c)), Has.All.Empty);
            Assert.That(columnsThatShouldBeBlankInTotals.Select(c => grandTotalsRow.StringField(c)), Has.All.Empty);

            Assert.That(participantRows, Has.Exactly(2).Items);
            Assert.That(totalsRows.Select(r => r.DecimalField("Shares Granted")), Has.All.EqualTo(participantRows.Sum(r => r.DecimalField("Shares Granted"))));
            Assert.That(totalsRows.Select(r => r.DecimalField("Shares Exercised")), Has.All.EqualTo(participantRows.Sum(r => r.DecimalField("Shares Exercised"))));
            Assert.That(totalsRows.Select(r => r.DecimalField("Prior Forfeited")), Has.All.EqualTo(participantRows.Sum(r => r.DecimalField("Prior Forfeited"))));
            Assert.That(totalsRows.Select(r => r.DecimalField("Current Forfeited")), Has.All.EqualTo(participantRows.Sum(r => r.DecimalField("Current Forfeited"))));
            Assert.That(totalsRows.Select(r => r.DecimalField("Current Expired")), Has.All.EqualTo(participantRows.Sum(r => r.DecimalField("Current Expired"))));
        }


        [Priority(1)]
        [TestCase(30316, ReportsEnum.DisclosureOptionSummary)]
        [TestCase(30316, ReportsEnum.DisclosureOptionDetail)]
        [TestCase(30316, ReportsEnum.OptionGrantsFairValuebyAwardType)]
        [TestCase(30316, ReportsEnum.RestrictedStockFairValuebyCountry)]
        [TestCase(30316, ReportsEnum.AwardDetail)] // Bug 28254:UX - 'Award Detail' report fails with IFRS selected -- fixed
        [TestCase(16903, ReportsEnum.AllAwardsExpenseAccrualbySubsidiary)]
        [TestCase(16910, ReportsEnum.RestrictedStockExpenseAccrualbyAwardType)]
        public void ReportRunWithAccountingSettingIFRS(int TC, ReportsEnum report)
        {
            ReportsManager.Load(report).SelectAccountingStandard(AccStandard.IFRS);

            ReportsLauncher launcher;
            try
            {
                launcher = ReportLaunchActions.RunStandard();
            }
            catch (UnexpectedErrorException)
            {
                if (report == ReportsEnum.DisclosureOptionSummary)
                {
                    Assert.Inconclusive("Bug 36684: Disclosure - Option Summary report fails with Unexpected Error when there is a grant with fractional shares");
                }

                throw;
            }

            CheckReport(launcher, report);
        }

        [Test]
        [Priority(2)]
        public void RestrictedBasedAwardTransactionStatement_TC29285()
        {
            var reportsEnum = ReportsEnum.RestrictedBasedAwardTransactionStatement;
            var page = ReportsManager.Load(reportsEnum);
            page.SelectParticipantStatusInDropDown(EquityHolderStatus.Active);

            var report = ReportLaunchActions.RunStandard();
            CheckReport(report, reportsEnum);
        }


        [Priority(2)]
        [TestCase(30593, ReportsEnum.StockLedger)]
        public void RunStandardWithSecurityFilter(int TC, ReportsEnum report)
        {
            var security = TestData.SecurityName.OptionShares;
            ReportsManager.Load(report).SelectSecurity(security);

            var launch = ReportLaunchActions.RunStandard();
            CheckReport(launch, report);

            // TODO check that applies the filter correctly only has grants with the security specified
        }

        [Test]
        [Priority(2)]
        public void IncludeGrantsOnOwnershipPctSummaryReport_TC30553()
        {
            var page = ReportsManager.Load(ReportsEnum.OwnershipPercentSummaryReport);

            page.IsSummary.Select();
            page.IncludeGrantsBox.Deselect();
            var report = ReportLaunchActions.RunStandard();
            int numberOfRecordsExcludingGrants = report.GetReportColumnValues(0).Count;
            report.Dispose();

            page.IsSummary.Select();
            page.IncludeGrantsBox.Select();
            report = ReportLaunchActions.RunStandard();
            int numberOfRecordsIncludingGrants = report.GetReportColumnValues(0).Count;
            Assert.That(numberOfRecordsIncludingGrants, Is.GreaterThan(numberOfRecordsExcludingGrants));
        }

        [Test]
        [Priority(2)]
        // Bug 32062:UX - PSUB cannot be processed when grant date is Feb 28
        public void PlanShareReserveHistoryReportShouldShowSharesReturningToPlanAfterPerformanceCancellationOfPsuAward_TC24290()
        {
            var report = ReportsEnum.RSCancellationReport;
            var grantDate = DateTime.Today.AddYears(-1).AddMonths(-2);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreatePSUM(equityHolder.Id, vestingTemplateId: TestData.VestingTemplateId.OneYear, awardDate: grantDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var plan = ApiClient.GetPlan(award.PlanId);
            ApiClient.CreateMarketPrices(plan.Security.Id, grantDate.AddDays(2));

            var page = ReportsManager.Load(report);
            page.AddParticipantToFilter(equityHolder.LastName);
            var launcher = ReportLaunchActions.RunStandard();
            Assert.That(launcher.NoElementsDisplayed, "NoElementsDisplayed");

            // Simple performance event complete action - with 0 performance
            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, 0);
            page = ReportsManager.Load(report);
            page.AddParticipantToFilter(equityHolder.LastName);
            launcher = ReportLaunchActions.RunStandard();
            Assert.That(launcher.NoElementsDisplayed, Is.False, "NoElementsDisplayed");
            Assert.That(decimal.Parse(launcher.Summaries.Last().Text), Is.EqualTo(award.SharesGranted));
        }

        [Test]
        [Priority(1)]
        public void ReportDepartmentAssignmentTerminationDates_TC31204()
        {
            var lookup = LookupFactory.CreateLookup(LookupCategory.Department, GetNextName(), GetNextName());
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var participantDetailsProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);

            var terminationDate = DateTime.Today;
            var terminationType = TermReason.DueToRetirement;
            var departmentAsOfDate = equityHolder.AsOfDate.AddDays(1);

            participantDetailsProfile.Load();
            participantDetailsProfile.Terminate(terminationDate, terminationType);
            var participantDetailsEmpl = ParticipantDetailsTabBar.OpenEmployment();
            participantDetailsEmpl.SelectDepartment(lookup.Value);
            participantDetailsEmpl.EnterDepartmentAsOfDate(departmentAsOfDate);
            ParticipantDetailsActions.Save();

            var report = ReportsManager.RunStandard(ReportsEnum.DepartmentAssignments);
            var table = report.Tables.First();
            var row = table.Data.AsEnumerable().Single(r => (string)r["Equityholder Code"] == equityHolder.EquityHolderCode);
            var name = (string)row["Name"];
            var hireDate = DiabloHelper.ParseDate((string)row["Hire Date"]);
            var termDate = DiabloHelper.ParseDate((string)row["Term Date"]);
            var department = (string)row["Department"];
            var assignmentDate = DiabloHelper.ParseDate((string)row["Assignment Date"]);

            Assert.Multiple(() =>
            {
                Assert.That(name, Is.EqualTo(equityHolder.DisplayName.Trim()));
                Assert.That(hireDate, Is.EqualTo(equityHolder.AsOfDate));
                Assert.That(termDate, Is.EqualTo(terminationDate));
                Assert.That(department, Is.EqualTo(lookup.Value));
                Assert.That(assignmentDate, Is.EqualTo(departmentAsOfDate));
            });
        }

        [Test]
        [Priority(1)]
        public void ParticipantSummaryReportHTMLShow3DecimalGrantPrice_TC31899()
        {
            var report = ReportsManager.RunStandard(ReportsEnum.ParticipantSummary);
            var prices = report.GetColumns("Grant Price");
            Assert.That(prices, Is.Not.Empty.And.All.Match(@"\$\d+\.\d{3}"));
        }

        private void CheckReport(ReportsLauncher launcher, ReportsEnum report)
        {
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
