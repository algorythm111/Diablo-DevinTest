using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;

namespace EM.Tests.UI.Reports
{
    public class RunHandsFreeReport : BaseDiabloTest
    {
        [Priority(2)]
        [TestCase(ReportsEnum.OptionOverrideParametersbyGrant)]
        public void ReportRunHandsFree_TC31281(ReportsEnum reportsEnum)
        {
            var reportInfo = reportsEnum.Name();
            var job = ApiClient.GetBatchJob(() => ReportsManager.RunHandsFree(reportsEnum, false, false, ""), TimeSpan.FromSeconds(10), reportInfo, Username);
            TestTemporaryEntities.QueueDisposal(c => c.DeleteBatchReportJob(job.JobId));
            job = ApiClient.WaitBatchJobStatus(job, "C", TimeSpan.FromMinutes(10));
        }
    }
}
