using EM.BusinessLogic.Analytics.CapTableAnalyticsCalc;
using EM.BusinessLogic.CapControls.ClientData;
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
        public void CapTableAnalyticsCalcEngineTest()
        {
            int companyId = 1;
            int scenarioId = 2;
            var actual = new CapTableAnalyticsCalcEngine(companyId, scenarioId);

            Assert.NotNull(actual);
        }


        [Fact]
        [Trait("TestCategory", "RunCalcTest")]
        public void RunCalcTest()
        {
            int companyid = 1;
            int scenarioid = 2;
            var wiCalc = new CapTableAnalyticsCalcEngine(companyid, scenarioid);
            AllClientData clientData = new AllClientData(CapControlsRepository);
            wiCalc.RunCalc(scenarioid, clientData);
            Assert.True(true);
        }
    }
}
