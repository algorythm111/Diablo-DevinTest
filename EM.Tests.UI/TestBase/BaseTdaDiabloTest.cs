using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Enums;

namespace EM.Tests.UI.TestBase
{
    public class BaseTdaDiabloTest : BaseDiabloTest
    {
        protected static string TdaClientCompanyName = EnvironmentManager.Instance.TestingDataSource.CompanyTda;
        protected static int TdaClientCompanyId => EnvironmentManager.Instance.TestingDataSource.CompanyTdaId;

        public BaseTdaDiabloTest() : base(LoginRole.StockOptionAdmin, true, TdaClientCompanyName, TdaClientCompanyId)
        {
        }

        public void OutstandingShare(AwardType awardType, int equityHolderId)
        {
            var threeYearsVestingScheduleId = 121095;
            var awardDate = DateTime.Today.AddDays(-10);

            //Prepare the Plan
            var tempPlan = FixtureEntityBin.Plan.BusinessObject;
            ////Prepare the Vesting Schedule
            //var tempVestingSchedule = VestingTemplateFactory.CreateOneMonth(GetNextName());
            //tempVestingSchedule.Id = TestTemporaryEntities.CreateVestingTemplate(threeYearsVestingScheduleId);
            //Prepare Performance Cycle
            var tempPerformanceCycle = PerformanceCycleFactory.CreatePerformanceCycleOneMonth(tempPlan, GetNextName());
            tempPerformanceCycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(tempPerformanceCycle);
            //Prepare an award
            var award = AwardFactory.CreateAward(awardType, equityHolderId, tempPlan.Id, threeYearsVestingScheduleId, tempPerformanceCycle.Id, awardDate);
            award.AwardNumber = GetNextName();
            TestTemporaryEntities.CreateAndGetAward(award, true); //1) Creates an award 2) Changes it's name 3) Activates the award
        }
    }
}
