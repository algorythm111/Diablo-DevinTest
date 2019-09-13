using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Awards.Helpers;
using System.Diagnostics;
using EM.Tests.Core;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc.TemporaryCompany
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class TemporaryCompanyReports : BaseDiabloTempCompanyTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private VestingTemplate vestingTemplateOneMonth;
        private VestingTemplate vestingTemplateOneYear;
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            vestingTemplateOneMonth = VestingTemplateFactory.CreateOneMonth("One Month");
            vestingTemplateOneMonth.Id = FixtureTemporaryEntities.CreateVestingTemplate(vestingTemplateOneMonth);

            vestingTemplateOneYear = VestingTemplateFactory.CreateSingleSegment(CommonDateType.Years, 1, VestFrequency.OnceAtEnd, GetNextName());
            vestingTemplateOneYear.Id = FixtureTemporaryEntities.CreateVestingTemplate(vestingTemplateOneYear);
        }

        [SetUp]
        public void SetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.AddMarketPrices(DateTime.Today.AddYears(1), 366 * 6, 50);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = security.SecurityName;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [IncludeBrowser(Browser.Chrome)]
        [TestCase("None")]
        [TestCase("Include on Top")]
        [TestCase("Include on Bottom")]
        [Priority(4)]
        public void ReportParametersOnCsv_TC22250(string reportParametersOnCsv)
        {
            CompanyGeneral.Load();
            CompanyGeneral.SelectReportParametersOnCsv(reportParametersOnCsv);
            CompanyActions.SaveAndExit();

            var award = AwardFactory.CreateISO(equityHolder.Id, plan.Id, vestingTemplateOneMonth.Id);
            award.AwardNumber = GetNextName();
            award = ApiClient.CreateAndGetAward(award, true);

            var reportLaunchPage = ReportsManager.Load(ReportsEnum.OptionGrantsFairValuebyPlan);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            var reportFileName = reportLaunchPage.Actions.RunStandardExpectingDownload();
            var csv = DiabloHelper.CsvFromFile(reportFileName);

            var headerRowIndex = csv.FindIndex(r => r.Contains("GRANTNUMBER") && r.Contains("GRANTDATE") && r.Contains("FAIRVALUE") && r.Contains("EQUITYHOLDERCODE"));
            var companyNameRowIndex = csv.FindIndex(r => r.SequenceEqual(new[] { "Report Company", CompanyName }));

            if (reportParametersOnCsv == "None")
            {
                Assert.That(companyNameRowIndex, Is.EqualTo(-1));
                Assert.That(headerRowIndex, Is.EqualTo(0));
            }
            else if (reportParametersOnCsv == "Include on Top")
            {
                Assert.That(companyNameRowIndex, Is.EqualTo(0));
                Assert.That(headerRowIndex, Is.GreaterThan(companyNameRowIndex));
            }
            else if (reportParametersOnCsv == "Include on Bottom")
            {
                Assert.That(headerRowIndex, Is.EqualTo(0));
                Assert.That(companyNameRowIndex, Is.GreaterThan(headerRowIndex));
            }
        }

        [TestCase(AwardType.NQSO, "0.000000012345678901234567")]
        [TestCase(AwardType.NQSO, "0.00000012345678901234567")]
        [TestCase(AwardType.NQSO, "0.75")]
        [TestCase(AwardType.NQSO, "11.11")]
        public void ReportRunDisclosureOptionSummaryWithFractionalShares(AwardType awardType, string sharesGrantedAsString)
        {
            var sharesGranted = decimal.Parse(sharesGrantedAsString);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            new GrantManager(Driver, SecuredPage)
            {
                SharesGranted = sharesGrantedAsString,
                GrantPrice = "5",
                Plan = plan.PlanName,
                VestingTemplate = vestingTemplateOneMonth.ScheduleName,
                GrantDate = DiabloHelper.Date(DateTime.Today.AddYears(-1)),
                EquityHolderCode = equityHolder.EquityHolderCode
            }.CreateNqso();

            GrantsList.Load();
            GrantsList.FilterReset();
            GrantsList.FilterByParticipantId(equityHolder.EquityHolderCode);
            GrantsList.Grid.SelectRow(0);
            GrantsList.Actions.ActivateSelectedPendingAndConfirm();

            var page = ReportsManager.Load(ReportsEnum.DisclosureOptionSummary);
            page.SelectPeriod(PeriodType.ExactDates);
            page.SelectPlan(plan.PlanName);
            page.SelectGrantType(awardType);
            ReportsLauncher launcher;
            try
            {
                launcher = ReportLaunchActions.RunStandard();
            }
            catch (Exception e) when (e is UnexpectedErrorException || e is LoadableComponentException)
            {
                Assert.Inconclusive("Bug 36684: Disclosure - Option Summary report fails with Unexpected Error when there is a grant with fractional shares");
                throw;
            }

            var sharesGrantedInReport = launcher.Data.FindRows("Item", "4) Shares granted during the period").First().DecimalField("Value");
            Assert.That(sharesGrantedInReport, Is.EqualTo(sharesGranted).Within(1));
            Assume.That(sharesGrantedInReport, Is.EqualTo(sharesGranted).Within(1e-8), "\"Disclosure - Option Summary\" report shows the rounded number of shares granted");
        }

        [Test]
        [Priority(1)]
        public void NoMissingLinesInStockLedgerReport_TC30515()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id, DateTime.Today.AddYears(-2));
            award.AwardNumber = GetNextName();
            award.SharesGranted = 1000;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exerciseDates = Enumerable.Range(0, 100).Select(i => DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified).AddYears(-1).AddDays(i));
            foreach (var date in exerciseDates)
            {
                var exercise = TransactionFactory.CreateExerciseSubmission(award);
                exercise.SharesToExercise = 1;
                exercise.ExerciseDate = date;
                exercise.ExerciseStatus = ExerciseStatus.Settled;
                ApiClient.SubmitNewExercise(exercise);
            }

            var page = ReportsManager.Load(ReportsEnum.StockLedger);
            page.SelectPeriod(PeriodType.ExactDates);
            page.SelectSecurity(security.SecurityName);
            var launcher = ReportLaunchActions.RunStandard();

            var issueDates = launcher.Data.AsEnumerable().Select(r => r.DateField("Date Issued"));
            Assert.That(issueDates, Is.EquivalentTo(exerciseDates));
        }

        [Test]
        [Priority(2)]
        public void RunAccountingEntriesReportMultipleTimes_TC38052()
        {
            var reports = new[] {
                ReportsEnum.AccountingEntriesOptionsbyCountry,
                ReportsEnum.AccountingEntriesOptionsbyPlan,
                ReportsEnum.AccountingEntriesRSbyAwardType,
                ReportsEnum.AccountingEntriesRSbySubsidiary
            };

            foreach (var report in reports)
                for (int i = 0; i < 3; ++i)
                    ReportsManager.RunStandard(report).Dispose();
        }

        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.PSUM)]
        [Priority(2)]
        public void AddServicePeriodOverrideRecognizingExpenseFromAsofDate_TC37604(AwardType awardType)
        {
            var awardDate = DateTime.SpecifyKind(DateTime.Today.AddYears(-1), DateTimeKind.Unspecified);
            var spoAsOfDate = awardDate.AddMonths(1);
            var spoEndDate = awardDate.AddYears(1).AddMonths(2);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestingTemplateOneYear.Id, null, awardDate);
            if (awardType.IsOptionGrant())
                ((IStockOption)award).GrantPrice = 1;
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var reportPage = ReportsManager.Load(ReportsEnum.AllAwardsExpenseAccrualbySubsidiary);
            reportPage.SelectReportType(ReportResponseFormat.Csv);
            reportPage.EnterReportFromDate(awardDate.AddYears(-10));
            reportPage.EnterReportToDate(spoAsOfDate.AddDays(-1));
            reportPage.SelectPeriod(PeriodType.ExactDates);
            reportPage.SelectPlan(plan.PlanName);
            reportPage.SelectGrantType(awardType.StripPerformanceAwardType());
            DateTime spoExpectedBeginDate;
            using (var csv = DiabloHelper.CsvToDataTable(ReportLaunchActions.RunStandardExpectingDownload()))
            {
                var currentExpense = csv.AsEnumerable().Single().DecimalField("CURRENTEXPENSE");
                var unamortizedExpense = csv.AsEnumerable().Single().DecimalField("UNAMORTIZEDEXPENSE");
                var daysRemaining = (spoEndDate - spoAsOfDate).TotalDays - 1;
                var daysPassed = (int)Math.Truncate((decimal)daysRemaining * currentExpense / unamortizedExpense);
                spoExpectedBeginDate = spoAsOfDate.AddDays(-daysPassed);
            }

            /*for (int i = 0; i < 500; ++i)
            {
                var expense = Db.Database.Database.SqlQuery<decimal>(
                    "select F_EMS_EXPENSE_TODATE(:in_awardid, :in_awardtype, :in_asofdate, 'Y') from dual",
                    new OracleParameter("in_awardid", award.Id),
                    new OracleParameter("in_awardtype", awardType.IsOptionGrant() ? "O" : "R"),
                    new OracleParameter("in_asofdate", awardDate.AddDays(i))).FirstOrDefault();

                Debug.WriteLine($"--- {i} --- {expense}");
            }*/

            var overridesPage = new GrantDetailsOverrides(Driver, awardType, award.Id, SecuredPage).Load();
            overridesPage.EnterServicePeriodAsOfDate(spoAsOfDate);
            overridesPage.EnterServicePeriodEnd(DiabloHelper.Date(spoEndDate));
            Assert.That(overridesPage.ServicePeriodStartEnabled, Is.True);
            overridesPage.CheckRecognize(true);
            Assert.That(overridesPage.ServicePeriodStartEnabled, Is.False);
            overridesPage.AddServicePeriodOverride();

            var row = overridesPage.ServicePeriodGrid.GetData().Rows[0];
            Assert.That(row.DateField("As of Date"), Is.EqualTo(spoAsOfDate));
            Assert.That(row.StringField("Service Period Begin Date"), Is.Empty);
            Assert.That(row.DateField("Service Period End Date"), Is.EqualTo(spoEndDate));
            Assert.That(row.BooleanField("Recognize Unamortized Expense Straightline from the As of Date"), Is.True);

            new GrantDetailsActions(Driver).SaveAndExit();
            overridesPage.Reload();

            row = overridesPage.ServicePeriodGrid.GetData().Rows[0];
            Assert.That(row.DateField("As of Date"), Is.EqualTo(spoAsOfDate));
            Assert.That(row.DateField("Service Period Begin Date"), Is.EqualTo(spoExpectedBeginDate).Within(TimeSpan.FromDays(1)));
            Assert.That(row.DateField("Service Period End Date"), Is.EqualTo(spoEndDate));
            Assert.That(row.BooleanField("Recognize Unamortized Expense Straightline from the As of Date"), Is.True);

            reportPage = ReportsManager.Load(ReportsEnum.AwardDetail);
            reportPage.SelectReportType(ReportResponseFormat.Csv);
            reportPage.AddGrantNumberToFilter(award.AwardNumber);
            using (var csv = DiabloHelper.CsvToDataTable(ReportLaunchActions.RunStandardExpectingDownload()))
            {
                var rows = csv.AsEnumerable();
                Assert.Multiple(() =>
                {
                    Assert.That(rows.FindRow("PARAMNAME", "Award Number").StringField("PARAMVALUE"), Does.StartWith(award.AwardNumber), "Award Number");
                    var servicePeriodOverrideRow = rows.Last(r => r.StringField("CATEGORY") == "SERVICE PERIOD OVERRIDE");
                    Assert.That(servicePeriodOverrideRow.DateField("PARAMNAME"), Is.EqualTo(spoAsOfDate));
                    Assert.That(servicePeriodOverrideRow.DateField("PARAMVALUE"), Is.EqualTo(spoExpectedBeginDate).Within(TimeSpan.FromDays(1)));
                    Assert.That(servicePeriodOverrideRow.DateField("PARAMVALUE2"), Is.EqualTo(spoEndDate));
                });
            }
        }

        [Test]
        [Priority(2)]
        public void SaveCompanySettingsWhenPasswordSetToNeverExpire_TC38326()
        {
            Db.Database.Database.ExecuteSqlCommand("UPDATE BS__EMS_COMPANY SET OVERRIDEEXPIREFTPPASSWORD = 'Y' WHERE COMPANYID = :companyid", CompanyId);
            Db.Database.Database.ExecuteSqlCommand("UPDATE EMS_COMPANY_EXTENDED SET NETSUITECASENUMBER = 'SC134367' WHERE COMPANYID = :companyid", CompanyId);
            Db.Database.SaveChanges();

            CompanyGeneral.Reload();
            CompanyGeneral.Actions.Save();
        }
    }
}
