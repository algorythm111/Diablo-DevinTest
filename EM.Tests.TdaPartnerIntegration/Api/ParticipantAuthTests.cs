using System;
using System.Collections.Generic;
using EM.Tests.Core;
using EM.Tests.Core.Db;
using EM.Tests.Core.Factory;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using PartnerApi.DTO;
using System;
using EquityHolder = EM.BusinessLogic.Equityholders.EquityHolder;

namespace EM.Tests.TdaPartnerIntegration.Api
{
    [Category(TestCategory.TdaOnly)]
    class ParticipantAuthTests : BaseTdaPartnerIntegrationApi
    {
        private EquityHolder equityHolder;
        private EquityHolder equityHolderTwo;
        private EquityHolderIdentifier equityHolderIdentifierForRequest;
        private EquityHolderIdentifier equityHolderIdentifierForAuth;
        private AuthAssertion participantAuthBody;

        [OneTimeSetUp]
        public void PrepareEquityHolder()
        {
            //Check if the Identity Server is running 
            TdaApiClient.IsIdentityServerRunning();



            //Create an equity holder
            equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            //Create an equityHolderIdentifier object
            equityHolderIdentifierForAuth = new EquityHolderIdentifier();

            //Create an API body request object
            participantAuthBody = new AuthAssertion();
            participantAuthBody.EquityHolderIdentifier = equityHolderIdentifierForAuth;
        }

        [SetUp]
        public void SetUp()
        {
            //Get an access token
            TdaApiClient.Authorize();

            //Get a ticker symbol from the database
            var tickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);

            //Create an equity holder
            equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            //Create a second equity holder
            equityHolderTwo = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolderTwo.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolderTwo);

            //Create a request two factor short token API body object
            equityHolderIdentifierForRequest = new EquityHolderIdentifier
            {
                TickerSymbol = tickerSymbol,
                DateOfBirth = equityHolder.DateOfBirth,
                EquityHolderCode = equityHolder.EquityHolderCode
            };

            //Create an API body request object
            participantAuthBody = new AuthAssertion();
            equityHolderIdentifierForAuth = new EquityHolderIdentifier();
            participantAuthBody.EquityHolderIdentifier = equityHolderIdentifierForAuth;
            participantAuthBody.EquityHolderIdentifier.TickerSymbol = tickerSymbol;
            participantAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolder.EquityHolderCode;
        }

        [TearDown]
        public void TearDown()
        {
            Db.DeleteOnboardingTokens(equityHolder.EquityHolderCode);
            Db.DeleteOnboardingTokens(equityHolderTwo.EquityHolderCode);
        }

        /// <summary>
        /// Enter a correct token with a correct participant for the data set #1.
        /// The token  belongs to the participant. 
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuth1WithEquityHolderCodeTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            participantAuthBody.Token = longTokenValue;

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);

            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Enter a correct token with a correct participant for the data set #2.
        /// The token  belongs to the participant. 
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuth2WithZipTaxIdTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            participantAuthBody.EquityHolderIdentifier.PostalCode = equityHolder.ResidentialAddress.PostalCode;
            participantAuthBody.EquityHolderIdentifier.SsnLastFour = equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);
            participantAuthBody.Token = longTokenValue;

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);

            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Enter an incorrect token (which doesn't exist, for example, 000000qwertyuiop)
        /// with a correct participant, who doesn't have a valid token.
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuthWithNonexistentTokenValidParticipantWithoutTokenTest_TC43116()
        {
            participantAuthBody.Token = "000000qwertyuiop";
            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);

            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an incorrect token (which doesn't exist)
        /// with a correct participant, who has a valid token. 
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuthWithNonexistentTokenValidParticipantHasValidTokenTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            participantAuthBody.Token = "000000qwertyuiop000000qwertyuiop000000qwertyuiop000000qwertyuiop";
            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);

            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing but invalid token, for example Used,
        /// with a nonexistent participant, who doesn't have a valid token.
        /// The token doesn't belong to the participant.  
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuthInvalidUsedTokenNonexistentParticipantTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            Db.ChangeTokenStatusToUsed(equityHolder.EquityHolderCode);
            participantAuthBody.Token = longTokenValue;
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolder.EquityHolderCode + StaticRandom.GetAlphanumericString(10); 

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);

            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing but invalid token, for example ManuallyRevoked,
        /// with a valid participant, who doesn't have a token.
        /// The token doesn't belong to the participant.  
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuthInvalidTokenAnotherParticipantWithoutTokenTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            Db.ChangeTokenStatusToManuallyRevoked(equityHolder.EquityHolderCode);
            participantAuthBody.Token = longTokenValue;
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolderTwo.EquityHolderCode;
            participantAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolderTwo.DateOfBirth;

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);

            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing but invalid token, for example SystemRevoked,
        /// with a valid participant, who has a valid token. 
        /// The token doesn't belong to the participant.  
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuthInvalidTokenAnotherParticipantTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            Db.ChangeTokenStatusToSystemRevoked(equityHolder.EquityHolderCode);
            participantAuthBody.Token = longTokenValue;
            Db.InvokeAndWaitForNewToken(equityHolderTwo.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolderTwo.Id));
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolderTwo.EquityHolderCode;
            participantAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolderTwo.DateOfBirth;

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);

            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing but invalid token, for example Used,
        /// with a valid participant, who has an invalid long token.
        /// The token belongs to the participant.
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuthInvalidTokenParticipantHasAnotherInvalidLongTokenTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            participantAuthBody.Token = longTokenValue;
            //Request for a new long token
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            Db.ChangeTokenStatusToNotValidBeforeTomorrow(equityHolder.EquityHolderCode);

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);

            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing but invalid token, for example Used,
        /// with a valid participant, who has an invalid short token.
        /// The token belongs to the participant.
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuthInvalidTokenParticipantHasAnotherInvalidShortTokenTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            participantAuthBody.Token = longTokenValue;
            //Request for a new short token
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            Db.ChangeTokenStatusToExpired(equityHolder.EquityHolderCode);

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);

            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing but invalid token, for example Used,
        /// with a valid participant, who has another valid long token.
        /// The token belongs to the participant.
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuthInvalidTokenParticipantHasValidLongTokenTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            participantAuthBody.Token = longTokenValue;
            //Request for a new long token
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            
            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);

            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing but invalid token, for example Used,
        /// with a valid participant, who has another valid short token.
        /// The token belongs to the participant.
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuthInvalidTokenParticipantHasValidShortTokenTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            participantAuthBody.Token = longTokenValue;
            //Request for a new short token
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            
            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);

            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing, valid token, with a nonexistent participant (Incorrect EquityHolderCode),
        /// who doesn't have a valid token.
        /// The token doesn't belong to the participant.  
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuthWithIncorrectEquityHolderCodeTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            participantAuthBody.Token = longTokenValue;
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolder.EquityHolderCode + StaticRandom.GetAlphanumericString(10);

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(401));

            //Verify that the result is changed after three tries
            var participantAuth2 = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuth2.ParticipantAuthResult, Is.EqualTo(401));
            //var participantAuth3 = TdaApiClient.ParticipantAuth(participantAuthBody);
            //Assert.That(participantAuth3.ParticipantAuthResult, Is.EqualTo(401));
            var participantAuthAfterThreeRuns = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuthAfterThreeRuns.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing, valid token, with a nonexistent participant (Incorrect DOB),
        /// who doesn't have a valid token.
        /// The token doesn't belong to the participant.  
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuthWithIncorrectDobTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            participantAuthBody.Token = longTokenValue;
            participantAuthBody.EquityHolderIdentifier.DateOfBirth = DateTime.Today.AddDays(-7000);

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(401));

            //Verify that the result is changed after three tries
            var participantAuth2 = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuth2.ParticipantAuthResult, Is.EqualTo(401));
            //var participantAuth3 = TdaApiClient.ParticipantAuth(participantAuthBody);
            //Assert.That(participantAuth3.ParticipantAuthResult, Is.EqualTo(401));
            var participantAuthAfterThreeRuns = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuthAfterThreeRuns.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing, valid token, with a nonexistent participant (Incorrect last four digits of SSN),
        /// who doesn't have a valid token.
        /// The token doesn't belong to the participant.  
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuthWithIncorrectTaxIdTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            participantAuthBody.Token = longTokenValue;
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            participantAuthBody.EquityHolderIdentifier.SsnLastFour = "0000";
            participantAuthBody.EquityHolderIdentifier.PostalCode = equityHolder.ResidentialAddress.PostalCode;

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(401));

            //Verify that the result is changed after three tries
            var participantAuth2 = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuth2.ParticipantAuthResult, Is.EqualTo(401));
            //var participantAuth3 = TdaApiClient.ParticipantAuth(participantAuthBody);
            //Assert.That(participantAuth3.ParticipantAuthResult, Is.EqualTo(401));
            var participantAuthAfterThreeRuns = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuthAfterThreeRuns.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing, valid token, with a nonexistent participant (Incorrect ZIP),
        /// who doesn't have a valid token.
        /// The token doesn't belong to the participant.  
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuthWithIncorrectZipTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            participantAuthBody.Token = longTokenValue;
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            participantAuthBody.EquityHolderIdentifier.PostalCode = "00000";
            participantAuthBody.EquityHolderIdentifier.SsnLastFour = equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(401));

            //Verify that the result is changed after three tries
            var participantAuth2 = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuth2.ParticipantAuthResult, Is.EqualTo(401));
            //var participantAuth3 = TdaApiClient.ParticipantAuth(participantAuthBody);
            //Assert.That(participantAuth3.ParticipantAuthResult, Is.EqualTo(401));
            var participantAuthAfterThreeRuns = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuthAfterThreeRuns.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing, valid token,
        /// with a participant, who doesn't have a valid token.
        /// The token doesn't belong to the participant.  
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuthValidTokenAnotherParticipantWithoutTokenTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            participantAuthBody.Token = longTokenValue;
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolderTwo.EquityHolderCode;
            participantAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolderTwo.DateOfBirth;

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);

            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing, valid token,
        /// with a participant, who has a valid token.
        /// The token doesn't belong to the participant.    
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantAuthValidTokenAnotherParticipantHasValidTokenTest_TC43116()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            participantAuthBody.Token = longTokenValue;
            Db.InvokeAndWaitForNewToken(equityHolderTwo.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolderTwo.Id));
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolderTwo.EquityHolderCode;
            participantAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolderTwo.DateOfBirth;

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);

            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(403));
        }


        [Test]
        [Priority(2)]
        public void ParticipantAuthBadEquityHolderIdentifierTests_TC43777()
        {
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            var longTokenValue = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            participantAuthBody.Token = longTokenValue;

            //Incorrect ticker symbol
            participantAuthBody.EquityHolderIdentifier.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId) + StaticRandom.GetAlphanumericString(3);
            var participantAuth = TdaApiClient.ParticipantAuthWithDifferentStatusCodes(participantAuthBody);

           Assert.That(participantAuth.StatusCode, Is.EqualTo(403));
           Assert.That(participantAuth.ReasonPhrase, Is.EqualTo("Forbidden"));

           //Empty ticker symbol
           participantAuthBody.EquityHolderIdentifier.TickerSymbol = null;
           var participantAuthEmptyTicker = TdaApiClient.ParticipantAuthWithDifferentStatusCodes(participantAuthBody);

           Assert.That(participantAuthEmptyTicker.StatusCode, Is.EqualTo(400));
           Assert.That(participantAuthEmptyTicker.ReasonPhrase, Is.EqualTo("Bad Request"));
           Assert.That(participantAuthEmptyTicker.Errors, Does.ContainKey("EquityHolderIdentifier.TickerSymbol"));
           Assert.That(participantAuthEmptyTicker.Errors["EquityHolderIdentifier.TickerSymbol"],
               Is.EqualTo(new[] { "The TickerSymbol field is required." }));

           //Empty Date of birth
           participantAuthBody.EquityHolderIdentifier.DateOfBirth = null;
           var participantAuthEmptyDob = TdaApiClient.ParticipantAuthWithDifferentStatusCodes(participantAuthBody);

           Assert.That(participantAuthEmptyDob.StatusCode, Is.EqualTo(400));
           Assert.That(participantAuthEmptyDob.ReasonPhrase, Is.EqualTo("Bad Request"));
           Assert.That(participantAuthEmptyDob.Errors, Does.ContainKey("EquityHolderIdentifier.DateOfBirth"));
           Assert.That(participantAuthEmptyDob.Errors["EquityHolderIdentifier.DateOfBirth"],
               Is.EqualTo(new[] { "The DateOfBirth field is required." }));

            //Empty Equity Holder Code
            participantAuthBody.EquityHolderIdentifier.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
           var participantAuthEmptyEquityHolder = TdaApiClient.ParticipantAuthWithDifferentStatusCodes(participantAuthBody);

           Assert.That(participantAuthEmptyEquityHolder.StatusCode, Is.EqualTo(400));
           Assert.That(participantAuthEmptyEquityHolder.ReasonPhrase, Is.EqualTo("Bad Request"));
           Assert.That(participantAuthEmptyEquityHolder.Errors, Does.ContainKey("EquityHolderIdentifier.PostalCode"));
           Assert.That(participantAuthEmptyEquityHolder.Errors, Does.ContainKey("EquityHolderIdentifier.SsnLastFour"));
           Assert.That(participantAuthEmptyEquityHolder.Errors["EquityHolderIdentifier.PostalCode"],
               Is.EqualTo(new[] { "PostalCode is required if EquityHolderCode is null or white space." }));
           Assert.That(participantAuthEmptyEquityHolder.Errors["EquityHolderIdentifier.SsnLastFour"],
               Is.EqualTo(new[] { "SsnLastFour is required if EquityHolderCode is null or white space." }));


            //Empty ssnLastFour
            participantAuthBody.EquityHolderIdentifier.SsnLastFour = null;
            var participantAuthEmptySsn = TdaApiClient.ParticipantAuthWithDifferentStatusCodes(participantAuthBody);

            Assert.That(participantAuthEmptySsn.StatusCode, Is.EqualTo(400));
            Assert.That(participantAuthEmptySsn.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(participantAuthEmptySsn.Errors, Does.ContainKey("EquityHolderIdentifier.SsnLastFour"));
            Assert.That(participantAuthEmptySsn.Errors["EquityHolderIdentifier.SsnLastFour"],
                Is.EqualTo(new[] { "SsnLastFour is required if EquityHolderCode is null or white space." }));

            //Empty ZIP code
            participantAuthBody.EquityHolderIdentifier.SsnLastFour = equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);
            participantAuthBody.EquityHolderIdentifier.PostalCode = null;
            var participantAuthEmptyZip = TdaApiClient.ParticipantAuthWithDifferentStatusCodes(participantAuthBody);

            Assert.That(participantAuthEmptyZip.StatusCode, Is.EqualTo(400));
            Assert.That(participantAuthEmptyZip.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(participantAuthEmptyZip.Errors, Does.ContainKey("EquityHolderIdentifier.PostalCode"));
            Assert.That(participantAuthEmptyZip.Errors["EquityHolderIdentifier.PostalCode"],
                Is.EqualTo(new[] { "PostalCode is required if EquityHolderCode is null or white space." }));
        }

        [Test]
        [Priority(2)]
        public void ParticipantAuthEmptyTokenTest_TC43777()
        {
            participantAuthBody.Token = null;
            var participantAuth = TdaApiClient.ParticipantAuthWithDifferentStatusCodes(participantAuthBody);

            Assert.That(participantAuth.StatusCode, Is.EqualTo(400));
            Assert.That(participantAuth.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(participantAuth.Errors, Does.ContainKey("Token"));
            Assert.That(participantAuth.Errors["Token"],
                Is.EqualTo(new[] { "The Token field is required." }));
        }
    }
}
