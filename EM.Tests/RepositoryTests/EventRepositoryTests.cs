using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using Xunit;
using System.Collections.Generic;

namespace EM.Tests.RepositoryTests
{
    public class EventRepositoryTests : BaseTest
    {
        private ProcessInterimAward GetProcessAwards(int userId, int companyId, string rsTaxEventTypeCode, string processingType)
        {
            //filter graph parameter
            //var filterGraph = GetReportFilterGraph(restrictedStockTypeCode, fromDate, toDate, equityholderName);


            var processEventsFilters = new ProcessEventsFilters
            {
                TaxEventTypeCode = rsTaxEventTypeCode,
                IsUnsuspended = processingType == "Unsuspended"
            };

            var proccessAward = EventRepository.GetRestrictedAwards(userId, companyId, 100, 1, processEventsFilters);

            return proccessAward;

        }

        private ProcessInterimAward GetProcessAwards(int companyId, int pageSize, int page, ProcessEventsFilters processEventsFilters)
        {
            var userId = 139135;
            var processAward = EventRepository.GetRestrictedAwards(userId, companyId, pageSize, page, processEventsFilters);
            return processAward;
        }

        //[Fact]
        //public void GetRestrictedAwardsDeferredReleaseTest()
        //{
        //    var companyId = 106371; //ABCC Sample Compnay
        //    //var companyId = 104131; //10ADtestCompany  
        //    var rsTaxEventTypeCode = "DR";
        //    var processingType = "Standard";
        //    //var fromDate = new DateTime(1900, 01, 01);
        //    //var toDate = DateTime.Now;
        //    //var restrictedStockTypeCode = string.Empty;
        //    //var equityholderName = string.Empty;
        //    var processAward = GetProcessAwards(companyId, rsTaxEventTypeCode, processingType);
        //    Assert.NotNull(processAward);
        //    Assert.NotNull(processAward.AwardTempData);

        //}

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetRestrictedAwardsDeferredRelease001Test()
        {
            var companyId = 106371; //ABCC Sample Compnay
            var userId = 139135;
            //var companyId = 104131; //10ADtestCompany  
            var rsTaxEventTypeCode = "DR";
            var processingType = "Standard";
            //var fromDate = new DateTime(1900, 01, 01);
            //var toDate = DateTime.Now;
            //var restrictedStockTypeCode = string.Empty;
            //var equityholderName = string.Empty;
            var processAward = GetProcessAwards(userId, companyId, rsTaxEventTypeCode, processingType);
            Assert.NotNull(processAward);

        }

        //[Fact]
        //public void GetRestrictedAwardsVestWithDeferralTest()
        //{
        //    //var companyId = 106371; //ABCC Sample Compnay
        //    var companyId = 104131; //10ADtestCompany  
        //    var rsTaxEventTypeCode = "DV";
        //    var processingType = "Standard";
        //    //var fromDate = new DateTime(1900, 01, 01);
        //    //var toDate = DateTime.Now;
        //    //var restrictedStockTypeCode = string.Empty;
        //    //var equityholderName = string.Empty;
        //    var processAward = GetProcessAwards(companyId, rsTaxEventTypeCode, processingType);
        //    Assert.NotNull(processAward);
        //    Assert.NotNull(processAward.AwardTempData);

        //}

        //[Fact]
        //public void GetRestrictedAwardsVestWithReleaseTest()
        //{
        //    var companyId = 106371; //ABCC Sample Compnay
        //    //var companyId = 104131; //10ADtestCompany  
        //    var rsTaxEventTypeCode = "NV";
        //    var processingType = "Standard";
        //    var processAward = GetProcessAwards(companyId, rsTaxEventTypeCode, processingType);
        //    Assert.NotNull(processAward);
        //    Assert.NotNull(processAward.AwardTempData);

        //}

        //[Fact]
        //public void GetRestrictedAwardsVestWithReleaseWithAwardNumberFilterTest()
        //{
        //    var companyId = 139537; //work day inc
        //    var processEventsFilters = new ProcessEventsFilters
        //    {
        //        TaxEventTypeCode = "NV",
        //        IsUnsuspended = false,
        //        GrantNumber = "3989"
        //    };
        //    var processAward = GetProcessAwards(companyId, 100, 1, processEventsFilters);
        //    Assert.NotNull(processAward);
        //    Assert.NotNull(processAward.AwardTempData);
        //}

        //[Fact]
        //public void GetRestrictedAwardsVestWithReleaseWithVestDateRangeFilterTest()
        //{
        //    var companyId = 139537; //work day inc
        //    var processEventsFilters = new ProcessEventsFilters
        //    {
        //        TaxEventTypeCode = "NV",
        //        IsUnsuspended = false,
        //        VestDateStart = new DateTime(2017, 4, 15),
        //        VestDateEnd = new DateTime(2017, 4, 15),
        //    };
        //    var processAward = GetProcessAwards(companyId, 100, 1, processEventsFilters);
        //    Assert.NotNull(processAward);
        //    Assert.NotNull(processAward.AwardTempData);

        //}

        //[Fact]
        //public void GetRestrictedAwardsVestWithReleaseWithVestDateRangeFilterAndPageSizeTestTest()
        //{
        //    var companyId = 139537; //work day inc
        //    var processEventsFilters = new ProcessEventsFilters
        //    {
        //        TaxEventTypeCode = "NV",
        //        IsUnsuspended = false,
        //        VestDateStart = new DateTime(2017, 4, 15),
        //        VestDateEnd = new DateTime(2017, 4, 15),
        //    };
        //    var processAward = GetProcessAwards(companyId, 5, 3, processEventsFilters);
        //    Assert.NotNull(processAward);
        //    Assert.NotNull(processAward.AwardTempData);

        //}

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPerformanceAwardsOptionsTest()
        {
            var companyId = 153535; //diablo demo company
            var options = EventRepository.GetPerformanceAwardOptions(companyId);
            Assert.NotNull(options);
            Assert.NotNull(options.EventTypes);
            Assert.True(options.EventTypes.Any());
            Assert.NotNull(options.PerformanceModel);
            Assert.Equal(2, options.PerformanceModel.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPerformanceAwardsOrOptionsForBankingTest()
        {
            var companyId = 153535; //diablo demo company
            var userId = 139135;

            var perfAwardFilters = new ProcessPerfAwardFilters
            {
                PerformanceEventType = PerformanceEventType.PerformanceBanking,
                PerformanceModel = PerformanceAwardType.Banking,
                PerformanceFactor = 120
            };
            var processPerformanceAwards = EventRepository.GetPerformanceAwards(companyId, userId, perfAwardFilters);
            Assert.NotNull(processPerformanceAwards);
            Assert.NotNull(processPerformanceAwards.Awards);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPerformanceAwardsForMultiplierVestWithReleaseTest()
        {

            var companyId = 106371; //diablo demo company
            var userId = 139135;
            var perfAwardFilters = new ProcessPerfAwardFilters
            {
                PerformanceEventType = PerformanceEventType.VestWithRelease,
                PerformanceModel = PerformanceAwardType.Multiplier,
                PerformanceFactor = 120
            };
            var processPerformanceAwards = EventRepository.GetPerformanceAwards(companyId, userId, perfAwardFilters);
            Assert.NotNull(processPerformanceAwards);
            Assert.NotNull(processPerformanceAwards.Awards);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPerformanceAwardsForBankingVestWithReleaseTest()
        {

            var companyId = 106371; //diablo demo company
            var userId = 139135;
            var perfAwardFilters = new ProcessPerfAwardFilters
            {
                PerformanceEventType = PerformanceEventType.VestWithRelease,
                PerformanceModel = PerformanceAwardType.Banking,
                PerformanceFactor = 120
            };
            var processPerformanceAwards = EventRepository.GetPerformanceAwards(companyId, userId, perfAwardFilters);
            Assert.NotNull(processPerformanceAwards);
            Assert.NotNull(processPerformanceAwards.Awards);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPerformanceAwardsForMultiplierCpsuPayoutWithReleaseTest()
        {
            var companyId = 153535; //diablo demo company
            var userId = 139135;
            var perfAwardFilters = new ProcessPerfAwardFilters
            {
                PerformanceEventType = PerformanceEventType.CpsuPayoutWithRelease,
                PerformanceModel = PerformanceAwardType.Multiplier,
                PerformanceFactor = 120
            };
            var processPerformanceAwards = EventRepository.GetPerformanceAwards(companyId, userId, perfAwardFilters);
            Assert.NotNull(processPerformanceAwards);
            Assert.NotNull(processPerformanceAwards.Awards);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPerformanceAwardsForPerformanceNqVestOptionTest()
        {
            var companyId = 106371; //ABCC company
            var userId = 139135;
            var perfAwardFilters = new ProcessPerfAwardFilters
            {
                PerformanceEventType = PerformanceEventType.PerformanceNqVesting,
                PerformanceModel = PerformanceAwardType.Banking,
                PerformanceFactor = 120
            };
            var processPerformanceAwards = EventRepository.GetPerformanceAwards(companyId, userId, perfAwardFilters);
            Assert.NotNull(processPerformanceAwards);
            Assert.NotNull(processPerformanceAwards.Awards);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPerformanceBankingAwardsForPerformanceTrueUpPIUTest()
        {
            var companyId = 150878; //QA-Test 8
            var userId = 139135;
            List<AwardType> awardTypes = new List<AwardType>();
            awardTypes.Add(AwardType.PIU);
            var perfAwardFilters = new ProcessPerfAwardFilters
            {
                PerformanceEventType = PerformanceEventType.PIUPerfTrueUp,
                PerformanceModel = PerformanceAwardType.Banking
            };
            perfAwardFilters.GrantTypes = awardTypes;
            var processPerformanceAwards = EventRepository.GetPerformanceAwards(companyId, userId, perfAwardFilters);
            Assert.NotNull(processPerformanceAwards);
            Assert.NotNull(processPerformanceAwards.Awards);
        }

    }
}