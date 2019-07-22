using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using PartnerApi.DTO;
using EquityHolder = EM.BusinessLogic.Equityholders.EquityHolder;
using EM.Tests.UI.Model.Portal;


namespace EM.Tests.TdaPartnerIntegration.Api
{
    [Category(TestCategory.TdaOnly)]
    class ParticipantEnableTests : BaseTdaPartnerIntegrationApi
    {
        private EquityHolder equityHolder;
        private EquityHolderEnable equityHolderEnableBody;
        private string samlFileName = "TdaSamlsmgEA7NVijG62rexROw80fWTz1reJunR8jHwCTKNpXM=.xml";
        private string federationId = "smgEA7NVijG62rexROw80fWTz1reJunR8jHwCTKNpXM=";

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
            //Delete federationId records from the database 
            Db.DeleteFederationIdFromFederationIdMap(federationId);

            var accountNumber = StaticRandom.GetDigits(9);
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

        /// <summary>
        ///  Add all valid data with accountActive = true and run the API request
        /// </summary>
        [Test]
        [Priority(2)]
        public void EnableParticipantRequestAccountActiveTrue_TC43780()
        {
            TdaApiClient.ParticipantEnable(equityHolderEnableBody);

            SsoHelper.LogInUsingSamlResponse(Driver, EnvironmentManager.Instance.GetInputFile("SamlResponses\\" + samlFileName));


            new PortalNextDashboard(Driver).Load();
        }

        /// <summary>
        /// Add all valid data with accountActive = false and run the API request 
        /// </summary>
        [Test]
        [Priority(2)]
        public void EnableParticipantRequestAccountActiveFalse_TC43780()
        {
            equityHolderEnableBody.AccountActive = false;
            TdaApiClient.ParticipantEnable(equityHolderEnableBody);

            SsoHelper.LogInUsingSamlResponse(Driver, EnvironmentManager.Instance.GetInputFile("SamlResponses\\" + samlFileName));


            new PortalNextDashboard(Driver).Load();
        }
    }
}