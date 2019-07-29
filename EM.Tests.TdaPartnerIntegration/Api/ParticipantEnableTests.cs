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
        private EquityHolder equityHolder2;
        private EquityHolderEnable equityHolderEnableBody;
        private EquityHolderEnable equityHolderEnableBody2;
        private string samlFileName = "TdaSamlsmgEA7NVijG62rexROw80fWTz1reJunR8jHwCTKNpXM=.xml";
        private string federationId = "smgEA7NVijG62rexROw80fWTz1reJunR8jHwCTKNpXM=";
        private string federationId2 = "Hpgkj5xt5rIJ4NI1t+Pri6WViqhdTHoiyUheZPfJAQA=";
        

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
            Db.DeleteFederationIdFromFederationIdMap(federationId2);


            var accountNumber = StaticRandom.GetDigits(9);
            //Create an equity holder
            equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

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

        /// <summary>
        ///  Add all valid data with the incorrect ticker symbol  and run the API request
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantEnableWithIncorrectTickerSymbol_TC43781()
        {
            equityHolderEnableBody.TickerSymbol = StaticRandom.GetAlphanumericString(2) + Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);
            var enableParticipant = TdaApiClient.ParticipantEnableWithDifferentStatusCodes(equityHolderEnableBody);

            Assert.That(enableParticipant.StatusCode, Is.EqualTo(403));
            Assert.That(enableParticipant.ReasonPhrase, Is.EqualTo("Forbidden"));

            //Verify that the participant is not authorized 
            SsoHelper.LogInUsingSamlResponse(Driver, EnvironmentManager.Instance.GetInputFile("SamlResponses\\" + samlFileName));
            new LegacyAuthorizationFailed(Driver).Load();

            var accountExReady = Db.IsParticipantAccountExerciseReady(equityHolder.Id);
            Assert.That(accountExReady, Is.False);
        }

        /// <summary>
        ///  Add all valid data with the incorrect (non-existent) equity holder code  and run the API request
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantEnableWithIncorrectEquityHolderCode_TC43781()
        {
            equityHolderEnableBody.EquityHolderCode = StaticRandom.GetAlphanumericString(5) + equityHolder.EquityHolderCode;
            var enableParticipant = TdaApiClient.ParticipantEnableWithDifferentStatusCodes(equityHolderEnableBody);

            Assert.That(enableParticipant.StatusCode, Is.EqualTo(404));
            Assert.That(enableParticipant.ReasonPhrase, Is.EqualTo("Not Found"));

            //Verify that the participant is not authorized 
            SsoHelper.LogInUsingSamlResponse(Driver, EnvironmentManager.Instance.GetInputFile("SamlResponses\\" + samlFileName));
            new LegacyAuthorizationFailed(Driver).Load();

            var accountExReady = Db.IsParticipantAccountExerciseReady(equityHolder.Id);
            Assert.That(accountExReady, Is.False);
        }

        /// <summary>
        ///  Add all valid data with the empty ticker symbol field and run the API request
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantEnableWithEmptyTickerSymbol_TC43781()
        {
            equityHolderEnableBody.TickerSymbol = null;
            var enableParticipant = TdaApiClient.ParticipantEnableWithDifferentStatusCodes(equityHolderEnableBody);

            Assert.That(enableParticipant.StatusCode, Is.EqualTo(400));
            Assert.That(enableParticipant.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(enableParticipant.Errors["TickerSymbol"],
                Is.EqualTo(new[] { "The TickerSymbol field is required." }));


            //Verify that the participant is not authorized 
            SsoHelper.LogInUsingSamlResponse(Driver, EnvironmentManager.Instance.GetInputFile("SamlResponses\\" + samlFileName));
            new LegacyAuthorizationFailed(Driver).Load();

            var accountExReady = Db.IsParticipantAccountExerciseReady(equityHolder.Id);
            Assert.That(accountExReady, Is.False);
        }

        /// <summary>
        ///  Add all valid data with the empty equity holder field and run the API request
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantEnableWithEmptyEquityHolderCode_TC43781()
        {
            equityHolderEnableBody.EquityHolderCode = null;
            var enableParticipant = TdaApiClient.ParticipantEnableWithDifferentStatusCodes(equityHolderEnableBody);

            Assert.That(enableParticipant.StatusCode, Is.EqualTo(400));
            Assert.That(enableParticipant.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(enableParticipant.Errors["EquityHolderCode"],
                Is.EqualTo(new[] { "The EquityHolderCode field is required." }));


            //Verify that the participant is not authorized 
            SsoHelper.LogInUsingSamlResponse(Driver, EnvironmentManager.Instance.GetInputFile("SamlResponses\\" + samlFileName));
            new LegacyAuthorizationFailed(Driver).Load();

            var accountExReady = Db.IsParticipantAccountExerciseReady(equityHolder.Id);
            Assert.That(accountExReady, Is.False);
        }

        /// <summary>
        ///  Add all valid data with the empty account number field and run the API request
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantEnableWithEmptyAccountNumber_TC43781()
        {
            equityHolderEnableBody.AccountNumber = null;
            var enableParticipant = TdaApiClient.ParticipantEnableWithDifferentStatusCodes(equityHolderEnableBody);

            Assert.That(enableParticipant.StatusCode, Is.EqualTo(400));
            Assert.That(enableParticipant.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(enableParticipant.Errors["AccountNumber"],
                Is.EqualTo(new[] { "The AccountNumber field is required." }));


            //Verify that the participant is not authorized 
            SsoHelper.LogInUsingSamlResponse(Driver, EnvironmentManager.Instance.GetInputFile("SamlResponses\\" + samlFileName));
            new LegacyAuthorizationFailed(Driver).Load();

            var accountExReady = Db.IsParticipantAccountExerciseReady(equityHolder.Id);
            Assert.That(accountExReady, Is.False);
        }

        /// <summary>
        ///  Add all valid data with the empty federation Id field and run the API request
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantEnableWithEmptyFederationId_TC43781()
        {
            equityHolderEnableBody.FederationId = null;
            var enableParticipant = TdaApiClient.ParticipantEnableWithDifferentStatusCodes(equityHolderEnableBody);

            Assert.That(enableParticipant.StatusCode, Is.EqualTo(400));
            Assert.That(enableParticipant.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(enableParticipant.Errors["FederationId"],
                Is.EqualTo(new[] { "The FederationId field is required." }));


            //Verify that the participant is not authorized 
            SsoHelper.LogInUsingSamlResponse(Driver, EnvironmentManager.Instance.GetInputFile("SamlResponses\\" + samlFileName));
            new LegacyAuthorizationFailed(Driver).Load();

            var accountExReady = Db.IsParticipantAccountExerciseReady(equityHolder.Id);
            Assert.That(accountExReady, Is.False);
        }

        /// <summary>
        ///  Add all valid data with the empty accountActive field and run the API request
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantEnableWithEmptyAccountActive_TC43781()
        {
            equityHolderEnableBody.AccountActive = null;
            var enableParticipant = TdaApiClient.ParticipantEnableWithDifferentStatusCodes(equityHolderEnableBody);

            Assert.That(enableParticipant.StatusCode, Is.EqualTo(400));
            Assert.That(enableParticipant.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(enableParticipant.Errors["AccountActive"],
                Is.EqualTo(new[] { "The AccountActive field is required." }));


            //Verify that the participant is not authorized 
            SsoHelper.LogInUsingSamlResponse(Driver, EnvironmentManager.Instance.GetInputFile("SamlResponses\\" + samlFileName));
            new LegacyAuthorizationFailed(Driver).Load();

            var accountExReady = Db.IsParticipantAccountExerciseReady(equityHolder.Id);
            Assert.That(accountExReady, Is.False);
        }

        /// <summary>
        /// Create multiple equity holders,
        /// add all valid data and run the API requests in parallel
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantEnableMultipleRequestsInParallel_TC43780()
        {
            //Create an additional equity holder
            equityHolder2 = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder2.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder2);

            //Create an API body request object for the second equityholder
            var accountNumber2 = StaticRandom.GetDigits(9);

            equityHolderEnableBody2 = new EquityHolderEnable();
            equityHolderEnableBody2.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);
            equityHolderEnableBody2.EquityHolderCode = equityHolder2.EquityHolderCode;
            equityHolderEnableBody2.AccountActive = false;
            equityHolderEnableBody2.AccountNumber = accountNumber2;
            equityHolderEnableBody2.FederationId = federationId2;

            Parallel.ForEach(new[] { equityHolderEnableBody, equityHolderEnableBody2 },
                enableBody => 
                TdaApiClient.ParticipantEnableWithDifferentStatusCodes(enableBody));

            var accountNumberFromDatabase1 = Db.GetAccountNumberFromDatabase(CompanyId, equityHolderEnableBody.EquityHolderCode);
            var accountNumberFromDatabase2 = Db.GetAccountNumberFromDatabase(CompanyId, equityHolderEnableBody2.EquityHolderCode);
            Assert.That(equityHolderEnableBody.AccountNumber, Is.EqualTo(accountNumberFromDatabase1));
            Assert.That(equityHolderEnableBody2.AccountNumber, Is.EqualTo(accountNumberFromDatabase2));

            var accountActiveFlag1 = Db.IsParticipantAccountExerciseReady(equityHolder.Id);
            var accountActiveFlag2 = Db.IsParticipantAccountExerciseReady(equityHolder2.Id);
            Assert.That(accountActiveFlag1, Is.EqualTo(equityHolderEnableBody.AccountActive));
            Assert.That(accountActiveFlag2, Is.EqualTo(equityHolderEnableBody2.AccountActive));

            //TDA is being used as the provider for all tests fo now
            var providerId = 101845;
            var federationIdFromDatabase1 = Db.FederationIdFromDatabase(CompanyId, equityHolderEnableBody.EquityHolderCode, providerId);
            var federationIdFromDatabase2 = Db.FederationIdFromDatabase(CompanyId, equityHolderEnableBody2.EquityHolderCode, providerId);
            Assert.That(federationIdFromDatabase1, Is.EqualTo(equityHolderEnableBody.FederationId));
            Assert.That(federationIdFromDatabase2, Is.EqualTo(equityHolderEnableBody2.FederationId));
        }




    }
}