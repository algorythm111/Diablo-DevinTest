using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Reports;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.IO;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Reports
{
    [Priority(2)]
    public class BatchReports : BaseDiabloTest
    {
        [Test]
        public void BatchReportControlShouldNotBeAMultiSelect_TC28144()
        {
            string reportName = ReportsEnum.OptionsGranted.Title();
            var batchName = GetNextName();

            var details = NewBatchReport.Load().EnterBatchName(batchName).Save();
            TestTemporaryEntities.QueueDisposal(c => c.DeleteBatchReport(batchName));
            details.Grid.FilterBy(BatchDetails.Column.ReportName, reportName);
            details.Grid.FilterBy(BatchDetails.Column.Category, "Activity");
            details.Grid.SelectAll();
            BatchDetailsActions.AddSelected();

            Assert.That(details.Reports, Has.Exactly(1).Items);
            Assert.That(details.Reports.First(), Is.EqualTo(reportName));
            Assert.That(details.Grid.Count, Is.EqualTo(1));
            Assert.That(details.Grid.GetRow(0)[BatchDetails.Column.ReportName], Is.EqualTo(reportName));
        }

        [Test]
        // Bug 28062:UX - IS4091 Batch report parameter changes will not save (critical)
        public void BatchReportParameterChangesShouldSave_TC28356()
        {
            const string reportName = "Options Granted";
            var grantType = AwardType.ISO;
            var batchName = GetNextName();

            var details = NewBatchReport.Load().EnterBatchName(batchName).Save();
            TestTemporaryEntities.QueueDisposal(c => c.DeleteBatchReport(batchName));
            details.Grid.FilterBy(BatchDetails.Column.ReportName, reportName);
            details.Grid.SelectWhere(reportName, BatchDetails.Column.ReportName);
            BatchDetailsActions.AddSelected();

            details.SelectReport(reportName);
            details.SelectGrantType(grantType);
            details.SaveSelectedReportEntry();
            details.AddReports();
            details.SelectReport(reportName);

            var grantTypes = details.SelectedGrantTypes();
            Assert.That(grantTypes, Does.Contain(grantType.GetDescription()));
            Assert.That(grantTypes, Has.Exactly(1).Items);
        }

        [Test]
        // Bug 34188:UX - Batch Queue page not opening
        // User Story 33364:Diablo UX Batch Reporting PDF File Name error handling
        public void BatchReportSubmit_TC28361()
        {
            const string reportName = "Options Granted";
            var batchName = GetNextName();

            var details = NewBatchReport.Load().EnterBatchName(batchName).Save();
            TestTemporaryEntities.QueueDisposal(c => c.DeleteBatchReport(batchName));
            details.Grid.FilterBy(BatchDetails.Column.ReportName, reportName);
            details.Grid.SelectWhere(reportName, BatchDetails.Column.ReportName);
            BatchDetailsActions.AddSelected();

            details.SelectReport(reportName);
            //details.CreatePdf.Deselect(); // TODO uncomment when 34188, 33364 gets fixed
            //details.CreateCsv.Select();
            details.SaveSelectedReportEntry();

            BatchList.Load();
            BatchList.Grid.FilterReset(BatchList.Column.BatchName, batchName);
            var selected = BatchList.Grid.SelectAllWhereEquals(BatchList.Column.BatchName, batchName);
            Assert.That(selected, Is.EqualTo(1));
            var modal = BatchListActions.SubmitBatch();
            modal.SelectAnyFiscalPeriod();

            var job = ApiClient.GetBatchJob(() => modal.Submit(), TimeSpan.FromSeconds(5), reportName, Username);
            TestTemporaryEntities.QueueDisposal(c => c.DeleteBatchReportJob(job.JobId));
        }

        [Test]
        public void BatchReportDestinationFolder_TC16970()
        {
            const string reportName = "User Login, Role and Access Summary";
            var batchName = GetNextName();

            var details = NewBatchReport.Load().EnterBatchName(batchName);
            details.AppendJobInName.Select();
            details.PrefixClientCoIdInName.Select();
            details.IncludeFiscalPeriodInName.Select();
            details.IncludePlanFasParameterInReport.Select();
            details.IncludeDateInName.Select();
            details.FtpTheReports.Deselect();
            details.Save();
            TestTemporaryEntities.QueueDisposal(c => c.DeleteBatchReport(batchName));

            Assert.That(details.AppendJobInName.Selected);
            Assert.That(details.PrefixClientCoIdInName.Selected);
            Assert.That(details.IncludeFiscalPeriodInName.Selected);

            Assume.That(details.IncludePlanFasParameterInReport.Selected,
                "Bug 30707:UX - Batch Reporting INCLUDE PLAN FAS PARAMETER IN REPORT checkbox does not persist");

            Assert.That(details.IncludeDateInName.Selected);
            Assert.That(details.FtpTheReports.Selected, Is.False);

            details.Grid.FilterBy(BatchDetails.Column.ReportName, reportName);
            details.Grid.SelectWhere(reportName, BatchDetails.Column.ReportName);
            BatchDetailsActions.AddSelected();
            BatchList.Load().FilterByBatchName(batchName);
            Assert.That(BatchList.Grid.GetRow(0)["DESTINATION FOLDER"], Does.Not.Contain("undefined"));
        }

        [IncludeBrowser(Browser.Chrome)]
        [Test]
        [Priority(1)]
        [Category(TestCategory.Bvt)]
        // http://wiki.easiadmin.local/pages/viewpage.action?pageId=32997838
        public void ReportBatchSubmitJob_TC33528()
        {
            var email = "todo@example.com"; // TODO actual email
            var reportName = ReportsEnum.MarketPrices.Name();
            var batchName = GetNextName();

            Assert.That(Db.GetActiveServices(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema), Does.Contain("BRS1").Or.Contain("BRS2").Or.Contain("BRS3").Or.Contain("BRS4"), "Batch Reporting Service is not running");

            NewBatchReport.Load();
            NewBatchReport.EnterBatchName(batchName);
            NewBatchReport.AppendJobInName.Select();
            NewBatchReport.Save();

            TestTemporaryEntities.QueueDisposal(c => c.DeleteBatchReport(batchName));

            NewBatchReport.Grid.FilterBy(BatchDetails.Column.ReportName, reportName);
            NewBatchReport.Grid.SelectWhere(reportName, BatchDetails.Column.ReportName);
            BatchDetailsActions.AddSelected();

            BatchReportsTabBar.BatchAdministration().FilterByBatchName(batchName).Grid.SelectAll();
            var modal = BatchListActions.SubmitBatch();
            modal.SelectAnyFiscalPeriod();
            modal.SelectNotifyOnCompletionYes();
            modal.EnterEmail(email);

            var job = ApiClient.GetBatchJob(() => modal.Submit(), TimeSpan.FromSeconds(5), reportName, Username);
            TestTemporaryEntities.QueueDisposal(c => c.DeleteBatchReport(job.JobId).CheckSuccess());
            job = ApiClient.WaitBatchJobStatus(job, "C", TimeSpan.FromMinutes(10));
            var queue = BatchReportsTabBar.BatchQueue();
            queue.Grid.FilterReset(BatchQueue.Column.JobNumber, job.JobBRSID);
            Assert.That(queue.Grid.Count, Is.EqualTo(1));
            var file = queue.DownloadFile(0);
            var fileName = Path.GetFileName(file);
            Assert.That(fileName, Does.Contain("marketPrices").IgnoreCase.And.EndsWith(".pdf").IgnoreCase);

            //TODO check batch job and file
        }

        [Test]
        [Priority(2)]
        public void BatchReportDeleteFile_TC36258()
        {
            var reportsEnum = ReportsEnum.MarketPrices;

            Assert.That(Db.GetActiveServices(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema), Does.Contain("BRS1").Or.Contain("BRS2").Or.Contain("BRS3").Or.Contain("BRS4"), "Batch Reporting Service is not running");

            // Save new batch report
            BatchReport batchReport = ReportFactory.CreateBatchReport(CompanyId, CompanyName, GetNextName());
            batchReport.Id = TestTemporaryEntities.CreateBatchReport(batchReport);

            // Add report to batch
            ApiClient.AddReportToBatch(batchReport.Id, reportsEnum.Code());

            // Submit batch
            SubmitBatch submitBatch = ReportFactory.CreateSubmitBatch(batchReport, DateTime.MinValue, DateTime.MaxValue, DateRange.Monthly);
            BatchReportQueueEntry job = TestTemporaryEntities.SubmitBatch(batchReport.Id, submitBatch);
            job = ApiClient.WaitBatchJobStatus(job, "C", TimeSpan.FromMinutes(10));

            // Run UI test
            BatchQueue.Reload();
            BatchQueue.Grid.FilterReset(BatchQueue.Column.JobNumber, job.JobBRSID);
            Assert.That(BatchQueue.Grid.Count, Is.EqualTo(1));
            Assert.That(BatchQueue.Grid.GetRow(0)[BatchQueue.Column.JobNumber], Is.EqualTo(job.JobBRSID));
            Assert.That(BatchQueue.Grid.GetRow(0)[BatchQueue.Column.Status], Is.EqualTo("C"));
            BatchQueue.DeleteFile(0);
            BatchQueue.Grid.FilterReset(BatchQueue.Column.JobNumber, job.JobBRSID);
            Assert.That(BatchQueue.Grid.Count, Is.EqualTo(1));
            Assert.That(BatchQueue.Grid.GetRow(0)[BatchQueue.Column.JobNumber], Is.EqualTo(job.JobBRSID));
            Assert.That(BatchQueue.Grid.GetRow(0)[BatchQueue.Column.Status], Is.EqualTo("D"));
        }

        [Test]
        [Priority(2)]
        public void BatchReportSubmittedFromEsppVisible_TC37118()
        {
            var reportsEnum = ReportsEnum.AllAwardsExpenseAccrualbySubsidiary;

            // Save new batch report
            BatchReport batchReport = ReportFactory.CreateBatchReport(CompanyId, CompanyName, GetNextName());
            batchReport.Id = EsppTestTemporaryEntities.CreateBatchReport(batchReport);

            // Add report to batch
            EsppApiClient.AddReportToBatch(batchReport.Id, reportsEnum.Code());

            // Submit batch
            SubmitBatch submitBatch = ReportFactory.CreateSubmitBatch(batchReport, DateTime.MinValue, DateTime.MaxValue, DateRange.Monthly);
            BatchReportQueueEntry job = EsppTestTemporaryEntities.SubmitBatch(batchReport.Id, submitBatch);

            // Run UI test
            BatchQueue.Reload();
            BatchQueue.Grid.FilterReset(BatchQueue.Column.JobNumber, job.JobId.ToString());
            Assert.That(BatchQueue.Grid.Count, Is.EqualTo(1));
        }
    }
}