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
using EM.Tests.UI.Model.Legacy;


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
        }

        [SetUp]
        public void SetUpEquityHolderPreparation()
        {

            //Get an access token
            TdaApiClient.Authorize();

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

            //Verify that the participant is not authorized yet
            SsoHelper.LogInUsingSamlResponse(Driver, EnvironmentManager.Instance.GetInputFile("SamlResponses\\" + samlFileName));
            new LegacyAuthorizationFailed(Driver).Load();
        }

        /// <summary>
        ///  Add all valid data with accountActive = true and run the API request
        /// </summary>
        [Test]
        [Priority(2)]
        public void EnableParticipantRequestAccountActiveTrue_TC43780()
        {
            TdaApiClient.ParticipantEnable(equityHolderEnableBody);
            //Verify that the participant can login through SSO now
            SsoHelper.LogInUsingSamlResponse(Driver, EnvironmentManager.Instance.GetInputFile("SamlResponses\\" + samlFileName));
            new PortalNextDashboard(Driver).Load();
            var accountExReady = Db.IsParticipantAccountExerciseReady(equityHolder.Id);

            Assert.That(accountExReady, Is.True);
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
            //Verify that the participant can login through SSO now
            SsoHelper.LogInUsingSamlResponse(Driver, EnvironmentManager.Instance.GetInputFile("SamlResponses\\" + samlFileName));
            new PortalNextDashboard(Driver).Load();
            var accountExReady = Db.IsParticipantAccountExerciseReady(equityHolder.Id);

            Assert.That(accountExReady, Is.False);
        }

        /// <summary>
        /// Add all valid data with accountActive = false, run the API request
        /// and verify that the account is not Exercise Ready
        /// Change accountActive = true, run the API request
        /// and verify that the account is Exercise Ready now
        /// </summary>
        [Test]
        [Priority(2)]
        public void EnableParticipantRequestAccountActiveFalseThenTrue_TC43780()
        {
            equityHolderEnableBody.AccountActive = false;
            TdaApiClient.ParticipantEnable(equityHolderEnableBody);
            var accountExReady1 = Db.IsParticipantAccountExerciseReady(equityHolder.Id);

            Assert.That(accountExReady1, Is.False);


            equityHolderEnableBody.AccountActive = true;
            TdaApiClient.ParticipantEnable(equityHolderEnableBody);
            //Verify that the participant can login through SSO now
            SsoHelper.LogInUsingSamlResponse(Driver, EnvironmentManager.Instance.GetInputFile("SamlResponses\\" + samlFileName));
            new PortalNextDashboard(Driver).Load();
            var accountExReady2 = Db.IsParticipantAccountExerciseReady(equityHolder.Id);

            Assert.That(accountExReady2, Is.True);
        }
    }
}