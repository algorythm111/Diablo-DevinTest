using System;
using System.Collections.Generic;
using EM.BusinessLogic.CapControls;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class CapControlRepositoryTests : BaseTest
    {
        private int companyId = 106371;

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetInvestorObjects()
        {
            int companyId = 106371; // ABCC
            var items = CapControlsRepository.GetInvestorObjects(companyId);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCommonSeries()
        {
            int companyId = 106371; // ABCC
            var item = CapControlsRepository.GetCommonSeries(companyId);
            Assert.False(item == null);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        // 2 canceldate columns returned, need to find where used downstream and if SP can be changed to rename one of the columns
        public void GetCommonOwnership()
        {
            int companyId = 106371; // ABCC
            var items = CapControlsRepository.GetCommonOwnership(companyId);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetWarrantSeries()
        {
            int companyId = 106371; // ABCC
            var items = CapControlsRepository.GetWarrantSeries(companyId);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetWarrantOwnership()
        {
            int companyId = 106371; // ABCC
            var items = CapControlsRepository.GetWarrantOwnership(companyId);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetWarrantExercise()
        {
            int companyId = 106371; // ABCC
            var items = CapControlsRepository.GetWarrantExercise(companyId);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetOptionPlanSeries()
        {
            int companyId = 106371; // ABCC
            var items = CapControlsRepository.GetOptionPlanSeries(companyId);
            Assert.NotEmpty(items);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetOptionPlanOwnership()
        {
            int companyId = 106371; // ABCC
            var items = CapControlsRepository.GetOptionPlanOwnership(companyId);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetOptionPlanExercises()
        {
            int companyId = 106371; // ABCC
            var items = CapControlsRepository.GetOptionPlanExercises(companyId);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPreferredConvertibleSeries()
        {
            int companyId = 106371; // ABCC
            var items = CapControlsRepository.GetPreferredConvertibleSeries(companyId);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPreferredNonConvertibleSeries()
        {
            int companyId = 106371; // ABCC
            var items = CapControlsRepository.GetPreferredNonConvertibleSeries(companyId);
            Assert.NotEmpty(items);
        }

        //[Fact]
        //[Trait("TestCategory", "IntegrationTest")]
        //// 2 canceldate columns returned, need to find where used downstream and if SP can be changed to rename one of the columns
        //public void GetPreferredOwnership()
        //{
        //    int companyId = 106371; // ABCC
        //    var items = CapControlsRepository.GetPreferredOwnership(companyId);
        //    Assert.NotEmpty(items);
        //}

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetVestingScheduleObjects()
        {
            int companyId = 106371; // ABCC
            var items = CapControlsRepository.GetVestingScheduleObjects(companyId);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetLastUpdateInfo()
        {
            int companyId = 154526;

            List<CapTableInfo> result = new List<CapTableInfo>();
            result.Add(CapControlsRepository.GetLastUpdateInfo(companyId));

            Assert.True(result.Count > 0);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateCapAnalyticsRunDateTime()
        {
            int companyId = 154526; // CapCo- Test Company  154526,  1st Source Corporation  139979
            int userId = 3963998; //WIZARD  3963998

            var result = CapControlsRepository.UpdateCapAnalyticsRunDateTime(companyId, userId);

            Assert.False(!result.Successful);
        }

        [Fact/*(Skip = "CapTable Report Test")*/]
        public void OutcomeScenarioTest()
        {
            int companyid = 154314;
            int scenarioId = 1000063;
            var result = CapControlsRepository.GetOutcomeScenarioReport(companyid,scenarioId);

            Assert.True(result.CarveOutAdjustmentsToEVTable.Count > 0);
        }

        [Fact/*(Skip = "CapTable Report Test")*/]
        public void WaterfallAnalysisReportTest()
        {
            int companyid = 154314;
            int scenarioId = 1000063;

            var result = CapControlsRepository.GetWaterfallAnalysisReport(companyid, 0,55000000M , Convert.ToDateTime("12/25/2022"), scenarioId, null, null, true, 50);

            Assert.True(result.Count > 0);
        }

        [Fact(Skip = "CapTable Report Test")]
        public void OutcomeScenarioHardcodedReportTest()
        {

            var result = CapControlsRepository.GetOutcomeScenarioReport_HardcodedData();

            Assert.True(result.PositiveAdjustments.Count > 0);
        }
    }
}
