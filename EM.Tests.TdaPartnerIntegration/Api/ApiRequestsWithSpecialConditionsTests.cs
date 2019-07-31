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
            equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolderIdentifier = new EquityHolderIdentifier();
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
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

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
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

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
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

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
                equityHolder.ResidentialAddress.PostalCode.Substring(0,3).ToUpper() + equityHolder.ResidentialAddress.PostalCode.Substring(equityHolder.ResidentialAddress.PostalCode.Length - 2).ToLower();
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
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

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
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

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
                equityHolder.ResidentialAddress.PostalCode.Substring(0,5);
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
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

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





    }
}
