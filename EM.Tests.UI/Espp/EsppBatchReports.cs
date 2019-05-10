using EM.BusinessLogic.Reports;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Components;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppBatchReports : BaseDiabloTest
    {
        public EsppBatchReports()
            : base(LoginRole.ESPPPlanAdmin, true)
        {
        }

        [Test]
        [Priority(2)]
        public void EsppBatchReportSubmittedFromSoaNotVisible_TC37118()
        {
            if (EnvironmentManager.Instance.IsBaml)
                Assume.That(Db.GetActiveServices(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema), Does.Contain("BRS1").Or.Contain("BRS2").Or.Contain("BRS3").Or.Contain("BRS4"), "Batch Reporting Service is not running");
            else
                Assert.That(Db.GetActiveServices(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema), Does.Contain("BRS1").Or.Contain("BRS2").Or.Contain("BRS3").Or.Contain("BRS4"), "Batch Reporting Service is not running");

            var reportsEnum = ReportsEnum.AllAwardsExpenseAccrualbySubsidiary;

            // Save new batch report
            BatchReport batchReport = ReportFactory.CreateBatchReport(CompanyId, CompanyName, GetNextName());
            batchReport.Id = TestTemporaryEntities.CreateBatchReport(batchReport);

            // Add report to batch
            ApiClient.AddReportToBatch(batchReport.Id, reportsEnum.Code());

            // Submit batch
            SubmitBatch submitBatch = ReportFactory.CreateSubmitBatch(batchReport, DateTime.MinValue, DateTime.MaxValue, DateRange.Monthly);
            BatchReportQueueEntry job = TestTemporaryEntities.SubmitBatch(batchReport.Id, submitBatch);

            // Run UI test
            BatchQueue.Reload();
            BatchQueue.Grid.FilterReset(BatchQueue.Column.JobNumber, job.JobBRSID);
            Assume.That(BatchQueue.Grid.Count, Is.Zero, "Bug 36427: IS4992 ESPP New UI - Batch Reporting differences from Classic to New UI");
        }
    }
}
