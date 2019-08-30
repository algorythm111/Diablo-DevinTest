using System;
using EM.BusinessLogic.Awards.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.TdaPartnerIntegration.Api
{
    public class BaseTdaPartnerIntegrationApi : BaseWebDriverTest
    {
        protected static int TdaClientCompanyId => EnvironmentManager.Instance.TestingDataSource.CompanyTdaId;

        /// <summary>
        /// TDA Partner Integration API client
        /// </summary>
        protected TdaApiClient TdaApiClient => lazyTdaApiClient.Value;

        private Lazy<TdaApiClient> lazyTdaApiClient;

        protected BaseTdaPartnerIntegrationApi() : base(TdaClientCompanyId)
        {
        }


        [OneTimeSetUp]
        public void __baseTestTda_OneTimeSetUp()
        {
            lazyTdaApiClient = new Lazy<TdaApiClient>();
        }

        [OneTimeTearDown]
        public void __baseTestTda_OneTimeTearDown()
        {
            if (lazyTdaApiClient.IsValueCreated) lazyTdaApiClient.Value.Dispose();

            temporaryCompany?.Dispose();
        }

        protected void CreateAwardWithOutstandingShares(int equityHolderId)
        {
            var threeYearsVestingScheduleId = 121095;
            //Decided to use an existed "TDA Test Plan" for "QA-TDA BOOMI QA TEST" company
            var planId = 73268;
            var awardDate = DateTime.Today.AddDays(-10);


            //var tempPlan = FixtureEntityBin.Plan.BusinessObject;
            var award = AwardFactory.CreateAward(AwardType.NQSO, equityHolderId, planId, threeYearsVestingScheduleId, null, awardDate);
            award.AwardNumber = GetNextName();
            TestTemporaryEntities.CreateAndGetAward(award, true);
        }
    }
}