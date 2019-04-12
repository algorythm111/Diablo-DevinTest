using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class MetricsRepositoryTests : BaseTest
    {
        //[Fact]
        public void GetCacheLoadTests(int pageNum)
        {
            var cacheLoads = MetricsRepository.getCacheLoads(pageNum, null, null);
            Assert.True(cacheLoads.Count > 0);
        }
        //[Fact]
        public void GetDailyDetailTests(int pageNum)
        {
            var dailyDetail = MetricsRepository.getDailyDetail(pageNum, null, null);
            Assert.True(dailyDetail.Count > 0);
        }
        //[Fact]
        public void GetDailySummaryTests(int pageNum)
        {
            var dailySummary = MetricsRepository.getDailySummary(pageNum);
            Assert.True(dailySummary.Count > 0);
        }
        //[Fact]
        public void GetFileTransferTests(int pageNum)
        {
            var fileTransfers = MetricsRepository.getFileTransfers(pageNum);
            Assert.True(fileTransfers.Count > 0);
        }
    }
}
