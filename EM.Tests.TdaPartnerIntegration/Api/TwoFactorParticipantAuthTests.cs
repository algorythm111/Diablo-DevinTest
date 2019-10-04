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
    class TwoFactorParticipantAuthTests : BaseTdaPartnerIntegrationApi
    {
        private EquityHolder equityHolder;
        private EquityHolder equityHolderTwo;
        private EquityHolderIdentifier equityHolderIdentifierForRequest;
        private EquityHolderIdentifier equityHolderTwoIdentifierForRequest;
        private EquityHolderIdentifier equityHolderIdentifierForAuth;
        private TwoFactorAuthAssertion twoFactorAuthBody;


        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            //Check if the Identity Server is running 
            TdaApiClient.IsIdentityServerRunning();

            //Get an access token
            TdaApiClient.Authorize();
        }

        [SetUp]
        public void SetUp()
        {
            //Create an equity holder
            equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);


            //Create a second equity holder
            equityHolderTwo = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolderTwo.Id = TestTemporaryEntities.CreateEquityHolder(equityHolderTwo);
            CreateAwardWithOutstandingShares(equityHolderTwo.Id);


            //Create a request two factor short token API body object
            equityHolderIdentifierForRequest = new EquityHolderIdentifier
            {
                TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId),
                DateOfBirth = equityHolder.DateOfBirth,
                EquityHolderCode = equityHolder.EquityHolderCode
            };

            //Create a request two factor short token API body object
            equityHolderTwoIdentifierForRequest = new EquityHolderIdentifier
            {
                TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId),
                DateOfBirth = equityHolderTwo.DateOfBirth,
                EquityHolderCode = equityHolderTwo.EquityHolderCode
            };

            //Create an API body request object
            twoFactorAuthBody = new TwoFactorAuthAssertion();
            equityHolderIdentifierForAuth = new EquityHolderIdentifier();
            twoFactorAuthBody.EquityHolderIdentifier = equityHolderIdentifierForAuth;
            twoFactorAuthBody.EquityHolderIdentifier.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);
            twoFactorAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolder.EquityHolderCode;

            //Request a new two factor short token and get its value from the database
            var twoFactorShortTokenValue = 
                Db.RequestAndGetShortTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode, () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            twoFactorAuthBody.Token = twoFactorShortTokenValue;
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
        public void TwoFactorAuth1WithEquityHolderCodeTest_TC43778()
        {
            var twoFactorAuth = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);

            Assert.That(twoFactorAuth.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Enter a correct token with a correct participant for the data set #2.
        /// The token  belongs to the participant.
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuth2WithZipTaxIdTest_TC43778()
        {
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            twoFactorAuthBody.EquityHolderIdentifier.PostalCode = equityHolder.ResidentialAddress.PostalCode;
            twoFactorAuthBody.EquityHolderIdentifier.SsnLastFour = equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);
            //twoFactorAuthBody.Token = twoFactorShortTokenValue;
            var twoFactorAuth = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);

            Assert.That(twoFactorAuth.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Enter an incorrect token (which doesn't exist, for example, 000000)
        /// with a correct participant, who doesn't have a valid token. 
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuthWithNonexistentTokenParticipantWithoutValidToken_TC43778()
        {
            twoFactorAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolderTwo.DateOfBirth;
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolderTwo.EquityHolderCode;
            twoFactorAuthBody.Token = 000000;
            var twoFactorAuth = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);

            Assert.That(twoFactorAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an incorrect token (which doesn't exist, for example, 000000)
        /// with a correct participant, who has a valid token.
        /// Verify that the response code is changed after three tries from 401 to 403
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuthWithNonexistentTokenParticipantHasValidToken_TC43778()
        {
            twoFactorAuthBody.Token = 000000;

            var twoFactorAuth1Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth1Run.ParticipantAuthResult, Is.EqualTo(401));

            //Verify that the result is changed after three tries
            var twoFactorAuth2Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth2Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuth3Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth3Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuthAfterThreeTries = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuthAfterThreeTries.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing but invalid token, for example MaxAttemptsReached, with a nonexistent participant,
        /// who doesn't have token.
        /// The token doesn't belong to the participant. 
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuthWithInvalidTokenNonexistentParticipant_TC43778()
        {
            Db.ChangeTokenStatusToMaxAttemptsReached(equityHolder.EquityHolderCode);
            //Change the data of the equity holder
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolder.EquityHolderCode + StaticRandom.GetAlphanumericString(10);

            var twoFactorAuth = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing but invalid token, for example Used,
        /// with another valid participant, who doesn't have a token.
        /// The token doesn't belong to the participant.
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuthWithInvalidTokenForAnotherParticipantWithoutToken_TC43778()
        {
            //Make an API call, which uses the token. The token will be "Used" after that.
            TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            //Change the equity holder data, which is going to be used in TwoFactorAuth API call
            twoFactorAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolderTwo.DateOfBirth;
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolderTwo.EquityHolderCode;

            var twoFactorAuth = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing but invalid token, for example SystemRevoked,
        /// with a valid participant, who has a valid token.
        /// The token doesn't belong to the participant. 
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuthWithInvalidTokenForAnotherParticipantHasValidToken_TC43778()
        {
            //Change the token validity to SystemRevoked.
            Db.ChangeTokenStatusToSystemRevoked(equityHolder.EquityHolderCode);
            //Apply the second participant data to TwoFactorAuth API request 
            twoFactorAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolderTwo.DateOfBirth;
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolderTwo.EquityHolderCode;
            //Request for a new token for the second participant
            Db.InvokeAndWaitForNewToken(equityHolderTwo.EquityHolderCode, () => TdaApiClient.RequestTwoFactorShortToken(equityHolderTwoIdentifierForRequest));

            var twoFactorAuth1Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth1Run.ParticipantAuthResult, Is.EqualTo(401));

            //Verify that the result is changed after three tries
            var twoFactorAuth2Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth2Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuth3Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth3Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuthAfterThreeTries = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuthAfterThreeTries.ParticipantAuthResult, Is.EqualTo(403));
        }


        /// <summary>
        /// Enter an existing but invalid token, for example Used,
        /// with a valid participant, who has an invalid token.
        /// The token belongs to the participant.
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuthWithInvalidTokenForSameParticipantInvalidToken_TC43778()
        {
            //Make an API call, which uses the token. The token will be "Used" after that.
            TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            var twoFactorShortTokenTwoValue = Db.ShortTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            twoFactorAuthBody.Token = twoFactorShortTokenTwoValue;
            //Make an API call, which uses the token. The token will be "Used" after that.
            TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);

            var twoFactorAuth = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing but invalid token,
        /// for example Used, with a valid participant, who has a valid token.
        /// The token belongs to the participant.
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuthWithInvalidUsedTokenForSameParticipantHasValidToken_TC43778()
        {
            //Make an API call, which uses the token. The token will be "Used" after that.
            TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            //Request a new, valid token
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));

            var twoFactorAuth1Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth1Run.ParticipantAuthResult, Is.EqualTo(401));

            //Verify that the result is changed after three tries
            var twoFactorAuth2Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth2Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuth3Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth3Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuthAfterThreeTries = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuthAfterThreeTries.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing but invalid token,
        /// for example Expired, with a valid participant, who has a valid token.
        /// The token belongs to the participant.
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuthWithInvalidExpiredTokenForSameParticipantHasValidToken_TC43778()
        {
            //Change the token Expiration date to yesterday's date
            Db.ChangeTokenStatusToExpired(equityHolder.EquityHolderCode);
            //Request a new, valid token
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));

            var twoFactorAuth1Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth1Run.ParticipantAuthResult, Is.EqualTo(401));

            //Verify that the result is changed after three tries
            var twoFactorAuth2Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth2Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuth3Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth3Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuthAfterThreeTries = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuthAfterThreeTries.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing but invalid token,
        /// for example NotValidBefore tomorrow , with a valid participant, who has a valid token.
        /// The token belongs to the participant.
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuthWithInvalidNotValidBeforeTomorrowTokenForSameParticipantWithValidToken_TC43778()
        {
            //Change the token Expiration date to yesterday's date
            Db.ChangeTokenStatusToNotValidBeforeTomorrow(equityHolder.EquityHolderCode);
            //Request a new, valid token
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));

            var twoFactorAuth1Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth1Run.ParticipantAuthResult, Is.EqualTo(401));

            //Verify that the result is changed after three tries
            var twoFactorAuth2Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth2Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuth3Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth3Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuthAfterThreeTries = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuthAfterThreeTries.ParticipantAuthResult, Is.EqualTo(403));
        }


        /// <summary>
        /// Enter an existing but invalid token,
        /// for example MaxAttemptsReached, with a valid participant, who has a valid token.
        /// The token belongs to the participant.
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuthWithInvalidMaxAttemptsReachedTokenForSameParticipantWithValidToken_TC43778()
        {
            var twoFactorShortTokenValue = Db.RequestAndGetShortTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode, () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            twoFactorAuthBody.Token = twoFactorShortTokenValue+1;
            //Use the token for three times to change it's status to MaxAttemptsReached
            TdaApiClient.ChangeTwoFactorTokenStatusToMaxAttemptsReached(twoFactorAuthBody);
            //Request a new, valid token
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));

            var twoFactorAuth1Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth1Run.ParticipantAuthResult, Is.EqualTo(401));

            //Verify that the result is changed after three tries
            var twoFactorAuth2Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth2Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuth3Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth3Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuthAfterThreeTries = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuthAfterThreeTries.ParticipantAuthResult, Is.EqualTo(403));
        }


        /// <summary>
        /// Enter an existing but invalid token,
        /// for example SystemRevoked, with a valid participant, who has a valid token.
        /// The token belongs to the participant.
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuthWithInvalidSystemRevokedTokenForSameParticipantWithValidToken_TC43778()
        {
            //Request a new, valid token
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));

            var twoFactorAuth1Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth1Run.ParticipantAuthResult, Is.EqualTo(401));

            //Verify that the result is changed after three tries
            var twoFactorAuth2Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth2Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuth3Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth3Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuthAfterThreeTries = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuthAfterThreeTries.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing but invalid token,
        /// for example ManuallyRevoked, with a valid participant, who has a valid token.
        /// The token belongs to the participant.
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuthWithInvalidManuallyRevokedTokenForSameParticipantWithValidToken_TC43778()
        {
            //Change the token validity to ManuallyRevoked
            Db.ChangeTokenStatusToManuallyRevoked(equityHolder.EquityHolderCode);
            //Request a new, valid token
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));

            var twoFactorAuth1Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth1Run.ParticipantAuthResult, Is.EqualTo(401));

            //Verify that the result is changed after three tries
            var twoFactorAuth2Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth2Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuth3Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth3Run.ParticipantAuthResult, Is.EqualTo(401));
            var twoFactorAuthAfterThreeTries = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuthAfterThreeTries.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing, valid token,
        /// with a nonexistent participant, who doesn't have a valid token.
        /// The token doesn't belong to the participant.
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuthWithValidTokenNonexistentParticipant_TC43778()
        {
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolder.EquityHolderCode+StaticRandom.GetAlphanumericString(6);
            
            var twoFactorAuth = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);

            Assert.That(twoFactorAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing, valid token, with a participant,
        /// who doesn't have a valid token.
        /// The token doesn't belong to the participant. 
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuthWithValidTokenAnotherParticipantWithoutToken_TC43778()
        {
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolderTwo.EquityHolderCode;
            twoFactorAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolderTwo.DateOfBirth;

            var twoFactorAuth = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);

            Assert.That(twoFactorAuth.ParticipantAuthResult, Is.EqualTo(403));
        }

        /// <summary>
        /// Enter an existing, valid token,
        /// with a participant, who has a valid token.
        /// The token doesn't belong to the participant.
        /// Verify the attempts are being count to the second (unused) token
        /// </summary>
        [Test]
        [Priority(2)]
        public void TwoFactorAuthWithValidTokenAnotherParticipantHasValidToken_TC43778()
        {
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolderTwo.EquityHolderCode;
            twoFactorAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolderTwo.DateOfBirth;
            Db.InvokeAndWaitForNewToken(equityHolderTwo.EquityHolderCode, () => TdaApiClient.RequestTwoFactorShortToken(equityHolderTwoIdentifierForRequest));
            var twoFactorShortTokenTwoValue = Db.ShortTokenValueFromDatabase("Indeterminate", equityHolderTwo.EquityHolderCode);
            
            //Get the base number of attempts for the second's participant token (which is not being used)
            var numberAttempts = Db.GetNumberOfAttemptsFromDatabase(equityHolderTwo.EquityHolderCode);

            var twoFactorAuth1Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            var numberAttemptsAfterOneRun = Db.GetNumberOfAttemptsFromDatabase(equityHolderTwo.EquityHolderCode);
            Assert.That(twoFactorAuth1Run.ParticipantAuthResult, Is.EqualTo(401));
            Assert.That(numberAttemptsAfterOneRun, Is.EqualTo(numberAttempts+1));

            //Verify that the result is changed after three tries
            var twoFactorAuth2Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            var numberAttemptsAfterTwoRuns = Db.GetNumberOfAttemptsFromDatabase(equityHolderTwo.EquityHolderCode);
            Assert.That(twoFactorAuth2Run.ParticipantAuthResult, Is.EqualTo(401));
            Assert.That(numberAttemptsAfterTwoRuns, Is.EqualTo(numberAttempts + 2));

            var twoFactorAuth3Run = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            var numberAttemptsAfterThreeRuns = Db.GetNumberOfAttemptsFromDatabase(equityHolderTwo.EquityHolderCode);
            Assert.That(twoFactorAuth3Run.ParticipantAuthResult, Is.EqualTo(401));
            Assert.That(numberAttemptsAfterThreeRuns, Is.EqualTo(numberAttempts + 3));
            var twoFactorAuthAfterThreeTries = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuthAfterThreeTries.ParticipantAuthResult, Is.EqualTo(403));
        }

        [Test]
        [Priority(2)]
        public void TwoFactorParticipantAuthBadEquityHolderIdentifierTests_TC43779()
        {
            //Incorrect ticker symbol
            //This was rolled back WI#45942 - New WI #45671 "Change Participant Auth status code to 200 (Nested 403) for incorrect/Non existent ticker symbol" covers this scenario now
            twoFactorAuthBody.EquityHolderIdentifier.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId) + StaticRandom.GetAlphanumericString(3);
            var participantAuthWithWrongTickerSymbol = TdaApiClient.TwoFactorParticipantAuthWithDifferentStatusCodes(twoFactorAuthBody);

            Assert.That(participantAuthWithWrongTickerSymbol.StatusCode, Is.EqualTo(403));
            Assert.That(participantAuthWithWrongTickerSymbol.ReasonPhrase, Is.EqualTo("Forbidden"));

            //Empty ticker symbol
            twoFactorAuthBody.EquityHolderIdentifier.TickerSymbol = null;
            var participantAuthEmptyTicker = TdaApiClient.TwoFactorParticipantAuthWithDifferentStatusCodes(twoFactorAuthBody);

            Assert.That(participantAuthEmptyTicker.StatusCode, Is.EqualTo(400));
            Assert.That(participantAuthEmptyTicker.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(participantAuthEmptyTicker.Errors, Does.ContainKey("EquityHolderIdentifier.TickerSymbol"));
            Assert.That(participantAuthEmptyTicker.Errors["EquityHolderIdentifier.TickerSymbol"],
                Is.EqualTo(new[] { "The TickerSymbol field is required." }));

            //Empty Date of birth
            twoFactorAuthBody.EquityHolderIdentifier.DateOfBirth = null;
            var participantAuthEmptyDob = TdaApiClient.TwoFactorParticipantAuthWithDifferentStatusCodes(twoFactorAuthBody);

            Assert.That(participantAuthEmptyDob.StatusCode, Is.EqualTo(400));
            Assert.That(participantAuthEmptyDob.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(participantAuthEmptyDob.Errors, Does.ContainKey("EquityHolderIdentifier.DateOfBirth"));
            Assert.That(participantAuthEmptyDob.Errors["EquityHolderIdentifier.DateOfBirth"],
                Is.EqualTo(new[] { "The DateOfBirth field is required." }));

            //Empty Equity Holder Code
            twoFactorAuthBody.EquityHolderIdentifier.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            var participantAuthEmptyEquityHolder = TdaApiClient.TwoFactorParticipantAuthWithDifferentStatusCodes(twoFactorAuthBody);

            Assert.That(participantAuthEmptyEquityHolder.StatusCode, Is.EqualTo(400));
            Assert.That(participantAuthEmptyEquityHolder.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(participantAuthEmptyEquityHolder.Errors, Does.ContainKey("EquityHolderIdentifier.PostalCode"));
            Assert.That(participantAuthEmptyEquityHolder.Errors, Does.ContainKey("EquityHolderIdentifier.SsnLastFour"));
            Assert.That(participantAuthEmptyEquityHolder.Errors["EquityHolderIdentifier.PostalCode"],
                Is.EqualTo(new[] { "PostalCode is required if EquityHolderCode is null or white space." }));
            Assert.That(participantAuthEmptyEquityHolder.Errors["EquityHolderIdentifier.SsnLastFour"],
                Is.EqualTo(new[] { "SsnLastFour is required if EquityHolderCode is null or white space." }));


            //Empty ssnLastFour
            twoFactorAuthBody.EquityHolderIdentifier.SsnLastFour = null;
            var participantAuthEmptySsn = TdaApiClient.TwoFactorParticipantAuthWithDifferentStatusCodes(twoFactorAuthBody);

            Assert.That(participantAuthEmptySsn.StatusCode, Is.EqualTo(400));
            Assert.That(participantAuthEmptySsn.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(participantAuthEmptySsn.Errors, Does.ContainKey("EquityHolderIdentifier.SsnLastFour"));
            Assert.That(participantAuthEmptySsn.Errors["EquityHolderIdentifier.SsnLastFour"],
                Is.EqualTo(new[] { "SsnLastFour is required if EquityHolderCode is null or white space." }));

            //Empty ZIP code
            twoFactorAuthBody.EquityHolderIdentifier.SsnLastFour = equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);
            twoFactorAuthBody.EquityHolderIdentifier.PostalCode = null;
            var participantAuthEmptyZip = TdaApiClient.TwoFactorParticipantAuthWithDifferentStatusCodes(twoFactorAuthBody);

            Assert.That(participantAuthEmptyZip.StatusCode, Is.EqualTo(400));
            Assert.That(participantAuthEmptyZip.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(participantAuthEmptyZip.Errors, Does.ContainKey("EquityHolderIdentifier.PostalCode"));
            Assert.That(participantAuthEmptyZip.Errors["EquityHolderIdentifier.PostalCode"],
                Is.EqualTo(new[] { "PostalCode is required if EquityHolderCode is null or white space." }));
        }


    }
}
