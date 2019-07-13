using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Db;
using EM.Tests.Core.Factory;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using PartnerApi.DTO;
using EquityHolder = EM.BusinessLogic.Equityholders.EquityHolder;

namespace EM.Tests.TdaPartnerIntegration.Api
{
    [Category(TestCategory.TdaOnly)]
    class ParticipantEnableTests : BaseTdaPartnerIntegrationApi
    {
        private EquityHolder equityHolder;
        private EquityHolderEnable equityHolderEnableBody;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            //Check if the Identity Server is running 
            TdaApiClient.IsIdentityServerRunning();

            //Get an access token
            TdaApiClient.Authorize();
        }

        [SetUp]
        public void SetUpEquityHolderPreparation()
        {
            var accountNumber = StaticRandom.GetDigits(9);
            var federationId = StaticRandom.GetAlphanumericString(24);
            //Create an equity holder
            equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            //Create an API body request object
            equityHolderEnableBody = new EquityHolderEnable();
            equityHolderEnableBody.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);
            equityHolderEnableBody.EquityHolderCode = equityHolder.EquityHolderCode;
            equityHolderEnableBody.AccountActive = true;
            equityHolderEnableBody.AccountNumber = accountNumber;
            equityHolderEnableBody.FederationId = federationId;

        }

        [Test]
        [Priority(2)]
        public void EnableParticipantRequest_TC43780()
        {
            var participantEnable = TdaApiClient.ParticipantEnable(equityHolderEnableBody);

        }


    }
}
