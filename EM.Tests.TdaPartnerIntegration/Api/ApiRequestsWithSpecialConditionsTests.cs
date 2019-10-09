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

    class ApiRequestsWithSpecialConditionsTests : BaseTdaPartnerIntegrationApi
    {
        private EquityHolder equityHolder;
        private EquityHolderIdentifier equityHolderIdentifier;
        private EquityHolderIdentifier equityHolderIdentifierForRequest;
        private EquityHolderIdentifier equityHolderIdentifierForAuth;
        private TwoFactorAuthAssertion twoFactorAuthBody;
        private AuthAssertion participantAuthBody;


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
            var tickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);

            equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolderIdentifier = new EquityHolderIdentifier();
            equityHolderIdentifierForRequest = new EquityHolderIdentifier();
            equityHolderIdentifierForRequest.TickerSymbol = tickerSymbol;
            twoFactorAuthBody = new TwoFactorAuthAssertion();

            equityHolderIdentifierForAuth = new EquityHolderIdentifier();
            equityHolderIdentifierForAuth.TickerSymbol = tickerSymbol;
            twoFactorAuthBody.EquityHolderIdentifier = equityHolderIdentifierForAuth;
            twoFactorAuthBody.EquityHolderIdentifier.TickerSymbol = tickerSymbol;

            participantAuthBody = new AuthAssertion();
            participantAuthBody.EquityHolderIdentifier = equityHolderIdentifierForAuth;
            participantAuthBody.EquityHolderIdentifier.TickerSymbol = tickerSymbol;
        }

        [TearDown]
        public void TearDown()
        {
            Db.DeleteOnboardingTokens(equityHolder.EquityHolderCode);
        }

        /// <summary>
        /// Find or create a participant, who has more than 5 digits zip code.
        /// Enter first 5 digits of the ZIP to the API body.
        /// Run RequestTwoFactor API. Make sure that request was successful.
        /// </summary>
        [Test]
        public void TwoFactorTokenRequestFor9DigitsZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetDigits(9);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifier.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);
            equityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifier.EquityHolderCode = null;
            equityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.Substring(0, 5);
            equityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var twoFactorShortToken = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);
            Assert.That(twoFactorShortToken.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Enter first 5 digits of the ZIP and add 1-4 more random digits to the API body.
        /// Run RequestTwoFactor API. Make sure that request was successful.
        /// </summary>
        [Test]
        public void TwoFactorTokenRequestModifiedZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetDigits(9);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifier.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);
            equityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifier.EquityHolderCode = null;
            equityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.Substring(0, 5) + StaticRandom.GetDigits(4);
            equityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var twoFactorShortToken = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);
            Assert.That(twoFactorShortToken.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Find or create a participant, who has a zip code with upper case letters  and digits in it.
        /// Enter ZIP code as it is to the API body.  Run RequestTwoFactor API.
        /// Change the ZIP code to have all lower case letters. Run the API.
        /// Change the ZIP code to have partially lower and upper case letters. Run the API/
        /// Make sure all requests were successful.
        /// </summary>
        [Test]
        public void TwoFactorTokenRequestUpperCaseLettersInZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetAlphanumericString(5).ToUpper();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifier.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);
            equityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifier.EquityHolderCode = null;
            equityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode;
            equityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var twoFactorShortTokenUpper = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);
            Assert.That(twoFactorShortTokenUpper.ParticipantAuthResult, Is.EqualTo(200));

            equityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.ToLower();
            var twoFactorShortTokenLower = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);
            Assert.That(twoFactorShortTokenLower.ParticipantAuthResult, Is.EqualTo(200));

            equityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.Substring(0, 3).ToUpper() + equityHolder.ResidentialAddress.PostalCode.Substring(equityHolder.ResidentialAddress.PostalCode.Length - 2).ToLower();
            var twoFactorShortTokenMixed = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);
            Assert.That(twoFactorShortTokenMixed.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Find or create a participant, who has a zip code with lower case letters  and digits in it.
        /// Enter ZIP code as it is to the API body.  Run RequestTwoFactor API.
        /// Change the ZIP code to have all upper case letters. Run the API.
        /// Change the ZIP code to have partially lower and upper case letters. Run the API.
        /// Make sure all requests were successful.
        /// </summary>
        [Test]
        public void TwoFactorTokenRequestLowerCaseLettersInZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetAlphanumericString(5).ToLower();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifier.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);
            equityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifier.EquityHolderCode = null;
            equityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode;
            equityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var twoFactorShortToken = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);
            Assert.That(twoFactorShortToken.ParticipantAuthResult, Is.EqualTo(200));

            equityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.ToUpper();
            var twoFactorShortTokenUpper = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);
            Assert.That(twoFactorShortTokenUpper.ParticipantAuthResult, Is.EqualTo(200));

            equityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.Substring(0, 3).ToUpper() + equityHolder.ResidentialAddress.PostalCode.Substring(equityHolder.ResidentialAddress.PostalCode.Length - 2).ToLower();
            var twoFactorShortTokenMixed = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);
            Assert.That(twoFactorShortTokenMixed.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Find or create a participant, who has a zip code with letters,
        /// digits and a space in it.  Enter ZIP code as it is to the API body.
        /// Run RequestTwoFactor API.  Make sure all requests were successful.
        /// </summary>
        [Test]
        public void TwoFactorTokenRequestWithSpaceInZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetAlphanumericString(4).ToLower() + " " + StaticRandom.GetAlphanumericString(3).ToUpper();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifier.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);
            equityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifier.EquityHolderCode = null;
            equityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode;
            equityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var twoFactorShortToken1 = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);
            Assert.That(twoFactorShortToken1.ParticipantAuthResult, Is.EqualTo(200));

            equityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.Substring(0, 5);
            var twoFactorShortToken2 = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);
            Assert.That(twoFactorShortToken2.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Find or create a participant, who has a zip code with letters,
        /// digits and a space in it.  Enter ZIP code as it is to the API body.
        /// Run RequestTwoFactor API.  Make sure all requests were successful.
        /// </summary>
        [Test]
        public void TwoFactorTokenRequestWithDashInZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetAlphanumericString(3).ToLower() + "-" + StaticRandom.GetAlphanumericString(4).ToUpper();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifier.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);
            equityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifier.EquityHolderCode = null;
            equityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode;
            equityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var twoFactorShortTokenUpper = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);
            Assert.That(twoFactorShortTokenUpper.ParticipantAuthResult, Is.EqualTo(200));

        }

        /// <summary>
        /// Find or create a participant, who has more than 5 digits zip code.
        /// Enter first 5 digits of the ZIP to the API body.
        /// Run TwoFactorParticipantAuth API. Make sure that request was successful.
        /// </summary>
        [Test]
        public void TwoFactorParticipantAuthFor9DigitsZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetDigits(9);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifierForRequest.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifierForRequest.EquityHolderCode = equityHolder.EquityHolderCode;
            var twoFactorShortTokenValue =
                Db.RequestAndGetShortTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                    () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            twoFactorAuthBody.Token = twoFactorShortTokenValue;

            twoFactorAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            twoFactorAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.Substring(0, 5);
            twoFactorAuthBody.EquityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var twoFactorAuth = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Enter first 5 digits of the ZIP and add 1-4 more random digits to the API body.
        /// Run TwoFactorParticipantAuth API. Make sure that request was successful.
        /// </summary>
        [Test]
        public void TwoFactorParticipantAuthModifiedZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetDigits(9);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifierForRequest.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifierForRequest.EquityHolderCode = equityHolder.EquityHolderCode;
            var twoFactorShortTokenValue =
                Db.RequestAndGetShortTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                    () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            twoFactorAuthBody.Token = twoFactorShortTokenValue;

            twoFactorAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            twoFactorAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.Substring(0, 5) + StaticRandom.GetDigits(4);
            twoFactorAuthBody.EquityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var twoFactorAuth = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Find or create a participant, who has a zip code with upper case letters  and digits in it.
        /// Enter ZIP code as it is to the API body.  Run TwoFactorParticipantAuth API.
        /// Change the ZIP code to have all lower case letters. Run the API.
        /// Change the ZIP code to have partially lower and upper case letters. Run the API/
        /// Make sure all requests were successful.
        /// </summary>
        [Test]
        public void TwoFactorParticipantAuthWithUpperCaseLettersInZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetAlphanumericString(5).ToUpper();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifierForRequest.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifierForRequest.EquityHolderCode = equityHolder.EquityHolderCode;
            var twoFactorShortTokenValue1 =
                Db.RequestAndGetShortTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                    () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            twoFactorAuthBody.Token = twoFactorShortTokenValue1;

            twoFactorAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            twoFactorAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode;
            twoFactorAuthBody.EquityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var twoFactorAuthUpperZip = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuthUpperZip.ParticipantAuthResult, Is.EqualTo(200));

            var twoFactorShortTokenValue2 =
                Db.RequestAndGetShortTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                    () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            twoFactorAuthBody.Token = twoFactorShortTokenValue2;
            twoFactorAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.ToLower();
            var twoFactorAuthLowerZip = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuthLowerZip.ParticipantAuthResult, Is.EqualTo(200));

            var twoFactorShortTokenValue3 =
                Db.RequestAndGetShortTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                    () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            twoFactorAuthBody.Token = twoFactorShortTokenValue3;
            twoFactorAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.Substring(0, 3).ToUpper() + equityHolder.ResidentialAddress.PostalCode.Substring(equityHolder.ResidentialAddress.PostalCode.Length - 2).ToLower();
            var twoFactorAuthMixed = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuthMixed.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Find or create a participant, who has a zip code with lower case letters  and digits in it.
        /// Enter ZIP code as it is to the API body.  Run TwoFactorParticipantAuth API.
        /// Change the ZIP code to have all upper case letters. Run the API.
        /// Change the ZIP code to have partially lower and upper case letters. Run the API.
        /// Make sure all requests were successful.
        /// </summary>
        [Test]
        public void TwoFactorParticipantAuthWithLowerCaseLettersInZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetAlphanumericString(5).ToLower();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifierForRequest.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifierForRequest.EquityHolderCode = equityHolder.EquityHolderCode;
            var twoFactorShortTokenValue1 =
                Db.RequestAndGetShortTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                    () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            twoFactorAuthBody.Token = twoFactorShortTokenValue1;

            twoFactorAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            twoFactorAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode;
            twoFactorAuthBody.EquityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var twoFactorAuth = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth.ParticipantAuthResult, Is.EqualTo(200));

            var twoFactorShortTokenValue2 =
                Db.RequestAndGetShortTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                    () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            twoFactorAuthBody.Token = twoFactorShortTokenValue2;
            twoFactorAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.ToUpper();
            var twoFactorAuthUpperZip = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuthUpperZip.ParticipantAuthResult, Is.EqualTo(200));

            var twoFactorShortTokenValue3 =
                Db.RequestAndGetShortTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                    () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            twoFactorAuthBody.Token = twoFactorShortTokenValue3;
            twoFactorAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.Substring(0, 3).ToUpper() + equityHolder.ResidentialAddress.PostalCode.Substring(equityHolder.ResidentialAddress.PostalCode.Length - 2).ToLower();
            var twoFactorAuthMixed = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuthMixed.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Find or create a participant, who has a zip code with letters,
        /// digits and a space in it.  Enter ZIP code as it is to the API body.
        /// Run TwoFactorParticipantAuth API.  Make sure all requests were successful.
        /// </summary>
        [Test]
        public void TwoFactorParticipantAuthWithSpaceInZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetAlphanumericString(4).ToLower() + " " + StaticRandom.GetAlphanumericString(3).ToUpper();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifierForRequest.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifierForRequest.EquityHolderCode = equityHolder.EquityHolderCode;
            var twoFactorShortTokenValue1 =
                Db.RequestAndGetShortTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                    () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            twoFactorAuthBody.Token = twoFactorShortTokenValue1;

            twoFactorAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            twoFactorAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode;
            twoFactorAuthBody.EquityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var twoFactorAuth1 = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth1.ParticipantAuthResult, Is.EqualTo(200));

            var twoFactorShortTokenValue2 =
                Db.RequestAndGetShortTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                    () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            twoFactorAuthBody.Token = twoFactorShortTokenValue2;
            twoFactorAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.Substring(0, 5);
            var twoFactorAuth2 = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth2.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Find or create a participant, who has a zip code with letters,
        /// digits and a space in it.  Enter ZIP code as it is to the API body.
        /// Run TwoFactorParticipantAuth API.  Make sure all requests were successful.
        /// </summary>
        [Test]
        public void TwoFactorParticipantAuthWithDashInZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetAlphanumericString(3).ToLower() + "-" + StaticRandom.GetAlphanumericString(4).ToUpper();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifierForRequest.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifierForRequest.EquityHolderCode = equityHolder.EquityHolderCode;
            var twoFactorShortTokenValue =
                Db.RequestAndGetShortTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                    () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            twoFactorAuthBody.Token = twoFactorShortTokenValue;

            twoFactorAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            twoFactorAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode;
            twoFactorAuthBody.EquityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var twoFactorAuth = TdaApiClient.TwoFactorParticipantAuth(twoFactorAuthBody);
            Assert.That(twoFactorAuth.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Find or create a participant, who has more than 5 digits zip code.
        /// Enter first 5 digits of the ZIP to the API body.
        /// Run ParticipantAuth API. Make sure that request was successful.
        /// </summary>
        [Test]
        public void ParticipantAuthFor9DigitsZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetDigits(9);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifierForRequest.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifierForRequest.EquityHolderCode = equityHolder.EquityHolderCode;
            var longTokenValue = Db.RequestAndGetLongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            participantAuthBody.Token = longTokenValue;

            participantAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            participantAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.Substring(0, 5);
            participantAuthBody.EquityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(200));

        }

        /// <summary>
        /// Enter first 5 digits of the ZIP and add 1-4 more random digits to the API body.
        /// Run ParticipantAuth API. Make sure that request was successful.
        /// </summary>
        [Test]
        public void ParticipantAuthModifiedZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetDigits(9);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifierForRequest.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifierForRequest.EquityHolderCode = equityHolder.EquityHolderCode;
            var longTokenValue = Db.RequestAndGetLongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            participantAuthBody.Token = longTokenValue;

            participantAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            participantAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.Substring(0, 5) + StaticRandom.GetDigits(4);
            participantAuthBody.EquityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Find or create a participant, who has a zip code with upper case letters  and digits in it.
        /// Enter ZIP code as it is to the API body.  Run ParticipantAuth API.
        /// Change the ZIP code to have all lower case letters. Run the API.
        /// Change the ZIP code to have partially lower and upper case letters. Run the API/
        /// Make sure all requests were successful.
        /// </summary>
        [Test]
        public void ParticipantAuthWithUpperCaseLettersInZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetAlphanumericString(5).ToUpper();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifierForRequest.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifierForRequest.EquityHolderCode = equityHolder.EquityHolderCode;
            var longTokenValue1 = Db.RequestAndGetLongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            participantAuthBody.Token = longTokenValue1;


            participantAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            participantAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode;
            participantAuthBody.EquityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(200));

            var longTokenValue2 = Db.RequestAndGetLongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            participantAuthBody.Token = longTokenValue2;

            participantAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.ToLower();
            var participantAuthLowerZip = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuthLowerZip.ParticipantAuthResult, Is.EqualTo(200));

            var longTokenValue3 = Db.RequestAndGetLongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            participantAuthBody.Token = longTokenValue3;

            participantAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.Substring(0, 3).ToUpper() + equityHolder.ResidentialAddress.PostalCode.Substring(equityHolder.ResidentialAddress.PostalCode.Length - 2).ToLower();
            var participantAuthMixed = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuthMixed.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Find or create a participant, who has a zip code with lower case letters  and digits in it.
        /// Enter ZIP code as it is to the API body.  Run ParticipantAuth API.
        /// Change the ZIP code to have all upper case letters. Run the API.
        /// Change the ZIP code to have partially lower and upper case letters. Run the API.
        /// Make sure all requests were successful.
        /// </summary>
        [Test]
        public void ParticipantAuthWithLowerCaseLettersInZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetAlphanumericString(5).ToLower();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifierForRequest.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifierForRequest.EquityHolderCode = equityHolder.EquityHolderCode;
            var longTokenValue1 = Db.RequestAndGetLongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            participantAuthBody.Token = longTokenValue1;

            participantAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            participantAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode;
            participantAuthBody.EquityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(200));


            var longTokenValue2 = Db.RequestAndGetLongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            participantAuthBody.Token = longTokenValue2;
            participantAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.ToUpper();
            var participantAuthUpperZip = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuthUpperZip.ParticipantAuthResult, Is.EqualTo(200));

            var longTokenValue3 = Db.RequestAndGetLongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            participantAuthBody.Token = longTokenValue3;
            participantAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.Substring(0, 3).ToUpper() + equityHolder.ResidentialAddress.PostalCode.Substring(equityHolder.ResidentialAddress.PostalCode.Length - 2).ToLower();
            var participantAuthMixedZip = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuthMixedZip.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Find or create a participant, who has a zip code with letters,
        /// digits and a space in it.  Enter ZIP code as it is to the API body.
        /// Run ParticipantAuth API.  Make sure all requests were successful.
        /// </summary>
        [Test]
        public void ParticipantAuthWithSpaceInZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetAlphanumericString(4).ToLower() + " " + StaticRandom.GetAlphanumericString(3).ToUpper();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifierForRequest.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifierForRequest.EquityHolderCode = equityHolder.EquityHolderCode;
            var longTokenValue1 = Db.RequestAndGetLongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            participantAuthBody.Token = longTokenValue1;

            participantAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            participantAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode;
            participantAuthBody.EquityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var participantAuth1 = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuth1.ParticipantAuthResult, Is.EqualTo(200));

            var longTokenValue2 = Db.RequestAndGetLongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            participantAuthBody.Token = longTokenValue2;
            participantAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode.Substring(0, 5);
            var participantAuth2 = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuth2.ParticipantAuthResult, Is.EqualTo(200));
        }

        /// <summary>
        /// Find or create a participant, who has a zip code with letters,
        /// digits and a space in it.  Enter ZIP code as it is to the API body.
        /// Run ParticipantAuth API.  Make sure all requests were successful.
        /// </summary>
        [Test]
        public void ParticipantAuthWithDashInZipTest_TC44542()
        {
            equityHolder.ResidentialAddress.PostalCode = StaticRandom.GetAlphanumericString(3).ToLower() + "-" + StaticRandom.GetAlphanumericString(4).ToUpper();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            equityHolderIdentifierForRequest.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifierForRequest.EquityHolderCode = equityHolder.EquityHolderCode;
            var longTokenValue = Db.RequestAndGetLongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode,
                () => ApiClient.ActivationNotificationsRequest(1001, equityHolder.Id));
            participantAuthBody.Token = longTokenValue;

            participantAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            participantAuthBody.EquityHolderIdentifier.PostalCode =
                equityHolder.ResidentialAddress.PostalCode;
            participantAuthBody.EquityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);

            var participantAuth = TdaApiClient.ParticipantAuth(participantAuthBody);
            Assert.That(participantAuth.ParticipantAuthResult, Is.EqualTo(200));

        }


    }
}
