using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Enums;
using NUnit.Framework;

namespace EM.Tests.UI.TestBase
{
    public class BaseTdaDiabloTest : BaseDiabloTest
    {
        protected static string TdaClientCompanyName = EnvironmentManager.Instance.TestingDataSource.CompanyTda;
        protected static int TdaClientCompanyId => EnvironmentManager.Instance.TestingDataSource.CompanyTdaId;

        public BaseTdaDiabloTest() : base(LoginRole.StockOptionAdmin, true, TdaClientCompanyName, TdaClientCompanyId)
        {
        }

        [SetUp]
        public void SetUp()
        {
            Db.CreateTdaIssuerAssociation(CompanyId);
            Db.AddFeatureRecord(CompanyId, TestData.Feature.OnBoarding);
            Db.AddFeatureRecord(CompanyId, TestData.Feature.LongShares);
        }

        public void OutstandingShare(AwardType awardType, int equityHolderId)
        {
            var awardDate = DateTime.Today.AddDays(-10);
            var vestingScheduleId = 121095;

            //Prepare the Plan
            var tempPlan = FixtureEntityBin.Plan.BusinessObject;
            ////Prepare the Vesting Schedule
            //// Do NOT use temp vesting schedule for now, because of the issue, where you cannot delete a vesting schedule with PSUM award
            //var tempVestingSchedule = VestingTemplateFactory.CreateYears(33, 33, 34);
            //tempVestingSchedule.Id = TestTemporaryEntities.CreateVestingTemplate(tempVestingSchedule);
            //Prepare Performance Cycle
            var tempPerformanceCycle = PerformanceCycleFactory.CreatePerformanceCycleOneMonth(tempPlan, GetNextName());
            tempPerformanceCycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(tempPerformanceCycle);
            //Prepare an award
            var award = AwardFactory.CreateAward(awardType, equityHolderId, tempPlan.Id, vestingScheduleId, tempPerformanceCycle.Id, awardDate);
            award.AwardNumber = GetNextName();
            TestTemporaryEntities.CreateAndGetAward(award, true); //1) Creates an award 2) Changes it's name 3) Activates the award
        }

        public void AddTdaAccountNumber(int equityHolderId)
        {
            string brokerId = "101845";
            string lastModUserId = "3821265";
            string accountNumber = "AccountNum" + equityHolderId;
            Db.AddAccountNumber(brokerId, equityHolderId, "Y", lastModUserId, accountNumber);
        }

    }
}
