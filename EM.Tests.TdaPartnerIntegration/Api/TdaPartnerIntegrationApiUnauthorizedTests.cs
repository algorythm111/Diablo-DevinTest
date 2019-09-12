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
    class TdaPartnerIntegrationApiUnauthorizedTests : BaseTdaPartnerIntegrationApi
    {
        private EquityHolderIdentifier equityHolderIdentifier;
        private EquityHolder equityHolder;
        private EquityHolder equityHolderTwo;
        private EquityHolderIdentifier equityHolderIdentifierForRequest;
        private EquityHolderIdentifier equityHolderIdentifierForAuth;
        private AuthAssertion participantAuthBody;
        private TwoFactorAuthAssertion twoFactorAuthBody;


        [OneTimeSetUp]
        public void PrepareEquityHolder()
        {
            //Check if the Identity Server is running 
            TdaApiClient.IsIdentityServerRunning();

        }


        [SetUp]
        public void SetUp()
        {
            //Get a ticker symbol from the database
            var tickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);

            //Create an equity holder
            equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);


            //Create a second equity holder
            equityHolderTwo = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolderTwo.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolderTwo);
            CreateAwardWithOutstandingShares(equityHolderTwo.Id);


            //Create an API body request object
            equityHolderIdentifier = new EquityHolderIdentifier();
            equityHolderIdentifier.TickerSymbol = tickerSymbol;
            equityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifier.EquityHolderCode = equityHolder.EquityHolderCode;

            //Create a request two factor short token API body object
            equityHolderIdentifierForRequest = new EquityHolderIdentifier
            {
                TickerSymbol = tickerSymbol,
                DateOfBirth = equityHolder.DateOfBirth,
                EquityHolderCode = equityHolder.EquityHolderCode
            };

            equityHolderIdentifierForAuth = new EquityHolderIdentifier();

            //Create an API body request object
            participantAuthBody = new AuthAssertion();
            participantAuthBody.EquityHolderIdentifier = equityHolderIdentifierForAuth;
            participantAuthBody.EquityHolderIdentifier.TickerSymbol = tickerSymbol;
            participantAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolder.EquityHolderCode;

            //Create an API body request object
            twoFactorAuthBody = new TwoFactorAuthAssertion();
            twoFactorAuthBody.EquityHolderIdentifier = equityHolderIdentifierForAuth;
            twoFactorAuthBody.EquityHolderIdentifier.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);
            twoFactorAuthBody.EquityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = equityHolder.EquityHolderCode;
        }

        [TearDown]
        public void TearDown()
        {
            Db.DeleteOnboardingTokens(equityHolder.EquityHolderCode);
            Db.DeleteOnboardingTokens(equityHolderTwo.EquityHolderCode);
        }

        private int RequestTwoFactorShortToken()
        {
            TdaApiClient.Authorize();
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            var twoFactorShortToken = Db.ShortTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            return twoFactorShortToken;
        }

        private string RequestLongToken()
        {
            TdaApiClient.Authorize();
            Db.InvokeAndWaitForNewToken(equityHolder.EquityHolderCode, () => TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifierForRequest));
            var longToken = Db.LongTokenValueFromDatabase("Indeterminate", equityHolder.EquityHolderCode);
            return longToken;
        }


        [Test]
        [Priority(2)]
        public void UnauthorizedRequestTwoFactorShortTokenWithEquityHolderCodeTest_TC43107()
        {
            var twoFactorShortToken =
                TdaApiClient.RequestTwoFactorShortTokenWithDifferentStatusCodes(equityHolderIdentifier);

            Assert.That(twoFactorShortToken.StatusCode, Is.EqualTo(401));
            Assert.That(twoFactorShortToken.ReasonPhrase, Is.EqualTo("Unauthorized"));
        }

        [Test]
        [Priority(2)]
        public void UnauthorizedRequestTwoFactorShortTokenWithZip5TaxIdTest_TC43107()
        {
            equityHolderIdentifier.EquityHolderCode = null;
            equityHolderIdentifier.SsnLastFour = equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);
            equityHolderIdentifier.PostalCode = equityHolder.ResidentialAddress.PostalCode;
            var twoFactorShortToken =
                TdaApiClient.RequestTwoFactorShortTokenWithDifferentStatusCodes(equityHolderIdentifier);

            Assert.That(twoFactorShortToken.StatusCode, Is.EqualTo(401));
            Assert.That(twoFactorShortToken.ReasonPhrase, Is.EqualTo("Unauthorized"));
        }

        [Test]
        [Priority(2)]
        public void UnauthorizedParticipantAuthWithEquityHolderCodeTest()
        {
            participantAuthBody.Token = RequestLongToken();
            TdaApiClient.ClearAuthorization();
            var participantAuth = TdaApiClient.ParticipantAuthWithDifferentStatusCodes(participantAuthBody);

            Assert.That(participantAuth.StatusCode, Is.EqualTo(401));
            Assert.That(participantAuth.ReasonPhrase, Is.EqualTo("Unauthorized"));
        }

        [Test]
        [Priority(2)]
        public void UnauthorizedParticipantAuthWithZipTaxIdTest()
        {
            participantAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            participantAuthBody.EquityHolderIdentifier.PostalCode = equityHolder.ResidentialAddress.PostalCode;
            participantAuthBody.EquityHolderIdentifier.SsnLastFour = equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);
            participantAuthBody.Token = RequestLongToken();
            TdaApiClient.ClearAuthorization();

            var participantAuth = TdaApiClient.ParticipantAuthWithDifferentStatusCodes(participantAuthBody);

            Assert.That(participantAuth.StatusCode, Is.EqualTo(401));
            Assert.That(participantAuth.ReasonPhrase, Is.EqualTo("Unauthorized"));
        }

        [Test]
        [Priority(2)]
        public void UnauthorizedTwoFactorAuthWithEquityHolderCodeTest()
        {
            twoFactorAuthBody.Token = RequestTwoFactorShortToken();
            TdaApiClient.ClearAuthorization();
            var twoFactorAuth = TdaApiClient.TwoFactorParticipantAuthWithDifferentStatusCodes(twoFactorAuthBody);

            Assert.That(twoFactorAuth.StatusCode, Is.EqualTo(401));
            Assert.That(twoFactorAuth.ReasonPhrase, Is.EqualTo("Unauthorized"));
        }


        [Test]
        [Priority(2)]
        public void UnauthorizedTwoFactorAuthWithZipTaxIdTest()
        {
            twoFactorAuthBody.EquityHolderIdentifier.EquityHolderCode = null;
            twoFactorAuthBody.EquityHolderIdentifier.PostalCode = equityHolder.ResidentialAddress.PostalCode;
            twoFactorAuthBody.EquityHolderIdentifier.SsnLastFour = equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);
            twoFactorAuthBody.Token = RequestTwoFactorShortToken();
            TdaApiClient.ClearAuthorization();
            var twoFactorAuth = TdaApiClient.TwoFactorParticipantAuthWithDifferentStatusCodes(twoFactorAuthBody);

            Assert.That(twoFactorAuth.StatusCode, Is.EqualTo(401));
            Assert.That(twoFactorAuth.ReasonPhrase, Is.EqualTo("Unauthorized"));
        }


    }
}