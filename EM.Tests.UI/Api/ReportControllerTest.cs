using EM.BusinessLogic.Reports;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.WebApi;
using System;
using EM.BusinessLogic.Reports.Enums;
using EM.Tests.Core.Factory;
using EM.BusinessLogic.Securities.Enums;
using Newtonsoft.Json;
using System.Data;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class ReportControllerTest : BaseWebDriverTest
    {
        public ReportControllerTest()
            : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        [Category(TestCategory.Smoke)]
        [Test]
        public void Api_ReportController_GetAllAvailableReports()
        {
            var reports = ApiClient.GetAllAvailableReports();
            Assert.That(reports.Select(x => x.Name), Is.All.Not.Empty);
            Assert.That(reports.Select(x => x.ReportCode), Is.All.Not.Empty);
        }

        [Category(TestCategory.Smoke)]
        [TestCase(ReportsEnum.ParticipantHoldingsAll, "~/help/default.htm")]
        [TestCase(ReportsEnum.AwardDetail, "~/help/default.htm")]
        [TestCase(ReportsEnum.RestrictedAwardStatus, "~/help/default.htm")]
        public void Api_ReportController_GetQuickLookURL(ReportsEnum reportsEnum, string expectedQuickLookUrl)
        {
            string reportCode = reportsEnum.Code();
            var url = ApiClient.GetQuickLookURL(reportCode);
            Assert.That(url, Is.EqualTo(expectedQuickLookUrl));
        }

        [Category(TestCategory.Smoke)]
        [TestCase(ReportsEnum.ParticipantHoldingsAll)]
        [TestCase(ReportsEnum.AwardDetail)]
        [TestCase(ReportsEnum.RestrictedAwardStatus)]
        public void Api_ReportController_GetReport(ReportsEnum reportsEnum)
        {
            string reportCode = reportsEnum.Code();
            var report = ApiClient.GetReport(reportCode);
            Assert.That(report.ReportCode, Is.EqualTo(reportCode));
        }

        [Category(TestCategory.Smoke)]
        [Test]
        public void Api_ReportController_GetFavoriteReports()
        {
            ApiClient.GetFavoriteReports();
        }

        [Category(TestCategory.Smoke)]
        [Test]
        public void Api_ReportController_GetRecentReports()
        {
            ApiClient.GetRecentReports();
        }

        [Category(TestCategory.Smoke)]
        [TestCase(ReportsEnum.ParticipantHoldingsAll)]
        [TestCase(ReportsEnum.AwardDetail)]
        [TestCase(ReportsEnum.RestrictedAwardStatus)]
        public void Api_ReportController_GetFilters(ReportsEnum reportsEnum)
        {
            var reportCode = reportsEnum.Code();
            var reportFilterGraph = ApiClient.GetFilters(reportCode);
            Assert.That(reportFilterGraph.ReportCode, Is.EqualTo(reportCode));
        }

        [Category(TestCategory.Smoke)]
        [TestCase(ReportsEnum.EmployeeForm3921)]
        public void Api_ReportController_GetFormReportFilters(ReportsEnum reportsEnum)
        {
            var reportCode = reportsEnum.Code();
            var formReportFilter = ApiClient.GetFormReportFilters(reportCode);
        }

        [Category(TestCategory.Smoke)]
        [Test]
        public void Api_ReportController_GetCategorizationOptions()
        {
            var options = ApiClient.GetCategorizationOptions();
            if (EnvironmentManager.Instance.TestingEnvironment.TestingDataSource != "baml")
                Assert.That(options.Audiences, Is.Not.Empty);
            Assert.That(options.FiscalPeriods, Is.Not.Empty);
            Assert.That(options.Frequencies, Is.Not.Empty);
            Assert.That(options.Subcategories, Is.Not.Empty);
            Assert.That(options.Types, Is.Not.Empty);
        }

        [TestCase(ReportsEnum.ParticipantHoldingsAll, false)]
        [TestCase(ReportsEnum.AwardDetail, false)]
        [TestCase(ReportsEnum.RestrictedAwardStatus, false)]
        [TestCase(ReportsEnum.ParticipantHoldingsAll, true)]
        [TestCase(ReportsEnum.AwardDetail, true)]
        [TestCase(ReportsEnum.RestrictedAwardStatus, true)]
        public void Api_ReportController_RunStandardReport(ReportsEnum reportsEnum, bool isSummary)
        {
            var reportCode = reportsEnum.Code();
            var reportResult = ApiClient.RunStandardReport(reportCode, isSummary).CheckSuccess();
            Assert.That(reportResult.Report.ReportCode, Is.EqualTo(reportCode));
        }

        [Test]
        public void Api_ReportController_RunStandardReport_CommonStockOutstanding()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock, GetNextName());
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var securityTransaction = TransactionFactory.CreateSecurityTransaction(equityHolder, security);
            securityTransaction.SharesIssued = StaticRandom.GetInt(100, 500);
            ApiClient.CreateSecurityTransaction(securityTransaction);

            var filters = new ReportFilterGraph
            {
                ReportCode = ReportsEnum.CommonStockOutstanding.Code(),
                Filters = new List<ReportFilter>
                {
                    new ReportFilter
                    {
                        FilterCode = "MonthQuarter",
                        FilterType = FilterType.DropDown,
                        ReportFilterItems = new List<ReportFilterItem>
                        {
                            new ReportFilterItem {Id = "E", Value = "Exact Dates"}
                        }
                    },
                    new ReportFilter
                    {
                        FilterCode = "ReportDateRange",
                        FilterType = FilterType.DateRange,
                        ReportFilterItems = new List<ReportFilterItem>
                        {
                            new ReportFilterItem {Value = DateTime.Today.AddYears(-20).ToString("MM/dd/yyyy")},
                            new ReportFilterItem {Value = DateTime.Today.AddYears(20).ToString("MM/dd/yyyy")}
                        }
                    },
                    new ReportFilter
                    {
                        FilterCode = "Security",
                        FilterType = FilterType.DropDown,
                        ReportFilterItems = new List<ReportFilterItem>
                        {
                            new ReportFilterItem {Id = security.Id.ToString(), Value = security.SecurityName}
                        }
                    },
                }
            };

            var report = ApiClient.RunStandardReport(filters);
            var dataSet = JsonConvert.DeserializeObject<DataSet>(report.ReportData);
            var dataTable = dataSet.Tables[ReportsEnum.CommonStockOutstanding.Code()];
            var row = dataTable.AsEnumerable().Single(r => r.StringField("securityname") == security.SecurityName + " -  Total");
            var sharesIssued = row.DecimalField("sharesissued");
            Assert.That(sharesIssued, Is.EqualTo(securityTransaction.SharesIssued));
        }

        [TestCase(ReportsEnum.EmployeeForm3921)]
        public void Api_ReportController_RunFormReport(ReportsEnum reportsEnum)
        {
            var reportCode = reportsEnum.Code();
            var formReportFilter = EsppApiClient.GetFormReportFilters(reportCode);
            var reportResult = ApiClient.RunFormReport(formReportFilter).CheckSuccess();
        }

        [TestCase(ReportsEnum._25KLimitDetail)]
        [TestCase(ReportsEnum._25KLimitSummary)]
        [TestCase(ReportsEnum.AccountingEntriesEspp)]
        [TestCase(ReportsEnum.ActivateOfferingPeriodResults)]
        [TestCase(ReportsEnum.CommonEquivalentsDetailEspp)]
        // [TestCase(ReportsEnum.Contributions)] // Bug 35925:ESPP UX - UE when running EquityHolder Contributions report
        [TestCase(ReportsEnum.ContributionsRefunded)]
        [TestCase(ReportsEnum.DefTaxCompensationExpenseByTaxEntity)]
        [TestCase(ReportsEnum.DefTaxDisqualifyingDispositionsByTaxEntity)]
        [TestCase(ReportsEnum.DefTaxEsppPurchasesByTaxEntity)]
        [TestCase(ReportsEnum.DefTaxEsppSettlementCompExpenseTrueUp)]
        [TestCase(ReportsEnum.DeferredTaxEsppForfeiture)]
        [TestCase(ReportsEnum.DispositionLotDetail)]
        [TestCase(ReportsEnum.DispositionDetail)]
        [TestCase(ReportsEnum.DispositionStatus)]
        [TestCase(ReportsEnum.DispositionSummary)]
        [TestCase(ReportsEnum.EmployeeForm3922)]
        [TestCase(ReportsEnum.EsppAwardDetail)]
        [TestCase(ReportsEnum.EsppDataCheck)]
        [TestCase(ReportsEnum.EsppDispositionsInformationStatement)]
        [TestCase(ReportsEnum.EsppElectionsReportForPayroll)]
        [TestCase(ReportsEnum.EsppEligibilityReport)]
        [TestCase(ReportsEnum.EsppExpenseAccrualByCountry)]
        [TestCase(ReportsEnum.EsppExpenseAccrualByDepartment)]
        [TestCase(ReportsEnum.EsppExpenseAccrualByLocation)]
        [TestCase(ReportsEnum.EsppExpenseAccrualBySection)]
        [TestCase(ReportsEnum.EsppExpenseAccrualBySubsidiary)]
        [TestCase(ReportsEnum.EsppExpenseAccrualByTaxEntity)]
        [TestCase(ReportsEnum.EsppFasParameterReport)]
        public void Api_ReportController_ESPP_RunStandardReport(ReportsEnum reportsEnum)
        {
            var reportCode = reportsEnum.Code();
            var reportResult = EsppApiClient.RunStandardReport(reportCode).CheckSuccess();
            Assert.That(reportResult.Report.ReportCode, Is.EqualTo(reportCode));
        }

        [TestCase(ReportsEnum.IrsReportingForm3922423EsppTransfers)]
        public void Api_ReportController_ESPP_RunFormReport(ReportsEnum reportsEnum)
        {
            var reportCode = reportsEnum.Code();
            var formReportFilter = EsppApiClient.GetFormReportFilters(reportCode);
            var reportResult = EsppApiClient.RunFormReport(formReportFilter).CheckSuccess();
        }

        [Category(TestCategory.Smoke)]
        [Test]
        public void Api_ReportController_GetBatchReports()
        {
            var batchReports = ApiClient.GetBatchReports();
            Assert.That(batchReports.Select(x => x.BatchName), Is.All.Not.Empty);
            Assert.That(batchReports.Select(x => x.CompanyId), Is.All.EqualTo(CompanyId));
            Assert.That(batchReports.Select(x => x.DestinationFolder), Is.All.Not.Empty);
            Assert.That(batchReports.Select(x => x.Id), Is.All.GreaterThan(0));
        }

        [Category(TestCategory.Smoke)]
        [Test]
        public void Api_ReportController_GetAllReports()
        {
            var reports = ApiClient.GetAllReports();
            Assert.That(reports.Select(x => x.Category), Is.All.Not.Empty);
            Assert.That(reports.Select(x => x.Name), Is.All.Not.Empty);
            Assert.That(reports.Select(x => x.ReportCode), Is.All.Not.Empty);
            Assert.That(reports.Select(x => x.SubCategory), Is.All.Not.Empty);
        }

        [Category(TestCategory.Smoke)]
        [Test]
        public void Api_ReportController_GetBatchQueue()
        {
            var queue = ApiClient.GetBatchQueue();
            Assert.That(queue, Is.TypeOf<List<BatchReportQueueEntry>>());
        }
    }
}
