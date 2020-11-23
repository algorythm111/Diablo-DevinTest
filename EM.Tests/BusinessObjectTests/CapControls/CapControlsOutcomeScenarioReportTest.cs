using EM.BusinessLogic.Analytics.CapTableAnalyticsCalc;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessObjectTests.CapControls
{
    public class CapControlsOutcomeScenarioReportTest : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "CapTableAnalyticsCalcEngineTest")]
        public void RunCalcTest()
        {
            int companyid = 154526;
            int scenarioid = 1000043;
            var wiCalc = new CapTableAnalyticsCalcEngine(companyid, scenarioid, AnalyticsReportRepository);
            //var wiCalc = new WICalc(companyid, scenarioid);
            //AllClientData clientData = new AllClientData(AnalyticsReportRepository);
            //wiCalc.RunCalc(scenarioid, clientData);
            Assert.True(wiCalc.AdjustmentsObj.TotalPositiveAdjustments >= 0);
        }
    }
}
