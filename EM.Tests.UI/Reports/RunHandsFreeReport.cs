using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Reports
{
    public class RunHandsFreeReport : BaseDiabloTest
    {
        [Priority(2)]
        [TestCase(ReportsEnum.OptionOverrideParametersbyGrant)]
        public void ReportRunHandsFree_TC31281(ReportsEnum reportsEnum)
        {
            Assert.That(Db.GetActiveServices(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema), Does.Contain("BRS1").Or.Contain("BRS2").Or.Contain("BRS3").Or.Contain("BRS4"), "Batch Reporting Service is not running");

            var reportInfo = reportsEnum.Name();
            var job = ApiClient.GetBatchJob(() => ReportsManager.RunHandsFree(reportsEnum, false, false, ""), TimeSpan.FromSeconds(10), reportInfo, Username);
            TestTemporaryEntities.QueueDisposal(c => c.DeleteBatchReportJob(job.JobId));
            job = ApiClient.WaitBatchJobStatus(job, "C", TimeSpan.FromMinutes(10));
        }
    }
}
