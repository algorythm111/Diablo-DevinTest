using EM.Tests.UI.Model.Diablo.Reports;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.IE;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Linq;

namespace EM.Tests.UI.Reports.Batch
{
    [IgnoreDriver(typeof(FirefoxDriver))]
    [IgnoreDriver(typeof(EdgeDriver))]
    [IgnoreDriver(typeof(InternetExplorerDriver))]
    public class Download : BaseDiabloTest
    {
        string name;

        [SetUp]
        public void SetUp()
        {
            name = StaticRandom.GetString();
        }

        [TearDown]
        public void TearDown()
        {
            var reports = ApiClient.GetBatchReports().Where(x => x.BatchName == name);
            if (reports.Any())
            {
                var report = reports.Single();
                ApiClient.DeleteBatchReport(report.Id);
            }
        }

        [Test]
        [Priority(1)]
        [Category(TestCategory.Bvt)]
        [Description("http://wiki.easiadmin.local/pages/viewpage.action?pageId=32997838")]
        public void SubmitBatchJob_TC33528()
        {
            var reportName = "Market Prices";
            var email = "TODO@example.com"; // TODO actual email

            var details = NewBatchReport.Load();
            details.EnterBatchName(name);
            details.AppendJobInName.Select();
            details.Save();
            details.Grid.FilterBy(BatchDetails.Column.ReportName, reportName);
            details.Grid.SelectWhere(reportName, BatchDetails.Column.ReportName);
            BatchDetailsActions.AddSelected();

            BatchReportsTabBar.BatchAdministration().FilterByBatchName(name).Grid.SelectAll();
            var modal = BatchListActions.SubmitBatch();
            modal.SelectAnyFiscalPeriod();
            modal.SelectNotifyOnCompletionYes();
            modal.EnterEmail(email);
            modal.Submit();

            //TODO get and check email

            var queue = BatchReportsTabBar.BatchQueue();
            queue.Grid.FilterBy(BatchQueue.Column.ReportName, reportName);

            var wait = new WebDriverWait(Driver, TimeSpan.FromMinutes(5));
            wait.Message = "Batch job status";
            wait.Until(d =>
            {
                if (queue.Grid.Count > 0 &&
                    queue.Grid.GetColumn(BatchQueue.Column.Status).All(v => v.Equals("C")))
                {
                    return true;
                }

                BatchQueueActions.Refresh();
                return false;
            });

            var file = queue.DownloadFile(0);
            Assert.AreEqual("marketPrices.pdf", Path.GetFileName(file));

            //TODO check batch job and file
        }
    }
}