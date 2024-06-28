using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class BatchJobStatusRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetBatchStatusLogsTest()
        {
            var companyId = 153774; // QA-Diablo Unit Test Only

            int count;
            var batchLogs = BatchJobStatusRepository.GetBatchStatusLogs(companyId, 100, 1, out count);
            Assert.NotEmpty(batchLogs);
            Assert.True(count > 0);

        }

    }
}