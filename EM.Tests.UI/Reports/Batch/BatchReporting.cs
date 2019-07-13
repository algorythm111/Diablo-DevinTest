using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Diablo.Reports;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System.Linq;

namespace EM.Tests.UI.Reports.Batch
{
    [Priority(2)]
    public class BatchReporting : BaseDiabloTest
    {
        private string batchName;

        [SetUp]
        public void SetUp()
        {
            batchName = GetNextName();
        }

        [TearDown]
        public void TearDown()
        {
            var batchReports = ApiClient.GetBatchReports();
            foreach (var batchReport in batchReports.Where(x => x.BatchName == batchName))
            {
                ApiClient.DeleteBatchReport(batchReport.Id).CheckSuccess();
            }
        }

        [Test]
        public void BatchReportControlShouldNotBeAMultiSelect_TC28144()
        {
            const string reportName = "Options Granted";

            var details = NewBatchReport.Load().EnterBatchName(batchName).Save();
            details.Grid.FilterBy(BatchDetails.Column.ReportName, reportName);
            details.Grid.SelectAll();
            BatchDetailsActions.AddSelected();

            Assert.That(details.Reports, Has.Exactly(1).Items);
            Assert.AreEqual(reportName, details.Reports.First());
            Assert.AreEqual(1, details.Grid.Count);
            Assert.AreEqual(reportName, details.Grid.GetRow(0)[BatchDetails.Column.ReportName]);
        }

        [Test]
        // Bug 28062: UX - IS4091 Batch report parameter changes will not save (critical)
        public void BatchReportParameterChangesShouldSave_TC28356()
        {
            const string reportName = "Options Granted";
            var grantType = AwardType.ISO;

            var details = NewBatchReport.Load().EnterBatchName(batchName).Save();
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
        public void BatchReportSubmit_TC28361()
        {
            const string reportName = "Options Granted";

            var details = NewBatchReport.Load().EnterBatchName(batchName).Save();
            details.Grid.FilterBy(BatchDetails.Column.ReportName, reportName);
            details.Grid.SelectWhere(reportName, BatchDetails.Column.ReportName);
            BatchDetailsActions.AddSelected();

            details.SelectReport(reportName);
            details.SelectCreateCsv();
            details.DeselectCreatePdf();
            details.SaveSelectedReportEntry();

            BatchList.Load();
            BatchList.Grid.FilterBy(BatchList.Column.BatchName, new[] { batchName }, true);
            var selected = BatchList.Grid.SelectAllWhereEquals(BatchList.Column.BatchName, batchName);
            Assert.AreEqual(1, selected);
            var modal = BatchListActions.SubmitBatch();
            modal.SelectAnyFiscalPeriod().Submit();
        }

        [Test]
        public void BatchReportDestinationFolder_TC16970()
        {
            const string reportName = "User Login, Role and Access Summary";

            var details = NewBatchReport.Load().EnterBatchName(batchName);
            details.AppendJobInName.Select();
            details.PrefixClientCoIdInName.Select();
            details.IncludeFiscalPeriodInName.Select();
            details.IncludePlanFasParameterInReport.Select();
            details.IncludeDateInName.Select();
            details.FtpTheReports.Deselect();
            details.Save();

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
    }
}