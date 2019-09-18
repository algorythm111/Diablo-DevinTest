using EM.Tests.Core;
using EM.Tests.Core.Db;
using EM.Tests.Core.Factory;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using PartnerApi.DTO;
using System;
using EM.BusinessLogic.Awards.Enums;
using EquityHolder = EM.BusinessLogic.Equityholders.EquityHolder;

namespace EM.Tests.TdaPartnerIntegration.Api
{
    [Category(TestCategory.TdaOnly)]
    class RequestTwoFactorTokenTests : BaseTdaPartnerIntegrationApi
    {
        //private int threeYearsVestingScheduleId = 121095;
        ////Decided to use an existed "TDA Test Plan" for "QA-TDA BOOMI QA TEST" company
        //private int planId = 73268;
        //DateTime awardDate = DateTime.Today.AddDays(-10);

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
        public void SetUpEquityHolderPreparation()
        {
            //Create an equity holder
            equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
            CreateAwardWithOutstandingShares(equityHolder.Id);

            //Create an API body request object
            equityHolderIdentifier = new EquityHolderIdentifier();
            equityHolderIdentifier.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId);
            equityHolderIdentifier.DateOfBirth = equityHolder.DateOfBirth;
            equityHolderIdentifier.EquityHolderCode = equityHolder.EquityHolderCode;

        }

        [TearDown]
        public void TearDown()
        {
            Db.DeleteOnboardingTokens(equityHolder.EquityHolderCode);
        }

        [Category(TestCategory.Smoke)]
        [Test]
        [Priority(2)]
        public void TwoFactorTokenRequestWithEquityHolderCodeTest_TC41972()
        {
            var twoFactorShortToken = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);

            Assert.That(twoFactorShortToken.ParticipantAuthResult, Is.EqualTo(200));
        }

        [Category(TestCategory.Smoke)]
        [Test]
        [Priority(2)]
        public void TwoFactorTokenRequestWithZipTaxIdTest_TC41972()
        {
            equityHolderIdentifier.EquityHolderCode = null;
            equityHolderIdentifier.SsnLastFour = equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);
            equityHolderIdentifier.PostalCode = equityHolder.ResidentialAddress.PostalCode;
            var twoFactorShortToken = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);

            Assert.That(twoFactorShortToken.ParticipantAuthResult, Is.EqualTo(200));
        }

        [Test]
        [Priority(2)]
        public void TwoFactorTokenRequestWithWrongEquityHolderCodeTest_TC41972()
        {
            equityHolderIdentifier.EquityHolderCode =
                equityHolder.EquityHolderCode + StaticRandom.GetAlphanumericString(11);
            var twoFactorShortToken = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);

            Assert.That(twoFactorShortToken.ParticipantAuthResult, Is.EqualTo(401));
        }


        [Test]
        [Priority(2)]
        public void TwoFactorTokenRequestWithWrongDobTest_TC41972()
        {
            equityHolderIdentifier.DateOfBirth = DateTime.Today.AddDays(-7000);
            var twoFactorShortToken = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);

            Assert.That(twoFactorShortToken.ParticipantAuthResult, Is.EqualTo(401));
        }

        [Test]
        [Priority(2)]
        public void TwoFactorTokenRequestWithWrongZipTest_TC41972()
        {
            equityHolderIdentifier.EquityHolderCode = null;
            equityHolderIdentifier.SsnLastFour = equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 4);
            equityHolderIdentifier.PostalCode = equityHolder.ResidentialAddress.PostalCode.Substring(equityHolder.ResidentialAddress.PostalCode.Length - 4) + StaticRandom.GetDigits(1);
            var twoFactorShortToken = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);

            Assert.That(twoFactorShortToken.ParticipantAuthResult, Is.EqualTo(401));
        }

        [Test]
        [Priority(2)]
        public void TwoFactorTokenRequestWithWrongTaxIdTest_TC41972()
        {
            equityHolderIdentifier.EquityHolderCode = null;
            equityHolderIdentifier.SsnLastFour =
                equityHolder.TaxID.Substring(equityHolder.TaxID.Length - 3) + StaticRandom.GetDigits(1);
            equityHolderIdentifier.PostalCode = equityHolder.ResidentialAddress.PostalCode;
            var twoFactorShortToken = TdaApiClient.RequestTwoFactorShortToken(equityHolderIdentifier);

            Assert.That(twoFactorShortToken.ParticipantAuthResult, Is.EqualTo(401));
        }

        [Test]
        [Priority(2)]
        public void TwoFactorTokenRequestWithEmptyTickerSymbolTest_TC43107()
        {
            equityHolderIdentifier.TickerSymbol = null;
            var twoFactorShortToken =
                TdaApiClient.RequestTwoFactorShortTokenWithDifferentStatusCodes(equityHolderIdentifier);

            Assert.That(twoFactorShortToken.StatusCode, Is.EqualTo(400));
            Assert.That(twoFactorShortToken.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(twoFactorShortToken.Errors, Does.ContainKey("TickerSymbol"));
            Assert.That(twoFactorShortToken.Errors["TickerSymbol"],
                Is.EqualTo(new[] { "The TickerSymbol field is required." }));
        }

        [Test]
        [Priority(2)]
        public void TwoFactorTokenRequestWithIncorrectTickerSymbolTest_TC43107()
        {
            //This was rolled back WI#45942 - New WI #45671 "Change Participant Auth status code to 200 (Nested 403) for incorrect/Non existent ticker symbol" covers this scenario now
            equityHolderIdentifier.TickerSymbol = Db.FixTickerSymbolFromDatabase(TdaClientCompanyId) + StaticRandom.GetAlphanumericString(3);
            var twoFactorShortToken =
                TdaApiClient.RequestTwoFactorShortTokenWithDifferentStatusCodes(equityHolderIdentifier);

            Assert.That(twoFactorShortToken.StatusCode, Is.EqualTo(403));
            Assert.That(twoFactorShortToken.ReasonPhrase, Is.EqualTo("Forbidden"));
        }

        [Test]
        [Priority(2)]
        public void TwoFactorTokenRequestWithEmptyEquityHolderCodeTest_TC43107()
        {
            equityHolderIdentifier.EquityHolderCode = null;
            var twoFactorShortToken =
                TdaApiClient.RequestTwoFactorShortTokenWithDifferentStatusCodes(equityHolderIdentifier);

            Assert.That(twoFactorShortToken.StatusCode, Is.EqualTo(400));
            Assert.That(twoFactorShortToken.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(twoFactorShortToken.Errors["PostalCode"],
                Is.EqualTo(new[] { "PostalCode is required if EquityHolderCode is null or white space." }));
            Assert.That(twoFactorShortToken.Errors["SsnLastFour"],
                Is.EqualTo(new[] { "SsnLastFour is required if EquityHolderCode is null or white space." }));
        }

        [Test]
        [Priority(2)]
        public void TwoFactorTokenRequestWithEmptyDobWithEquityHolderCodeTest_TC43107()
        {
            equityHolderIdentifier.DateOfBirth = null;
            var twoFactorShortToken =
                TdaApiClient.RequestTwoFactorShortTokenWithDifferentStatusCodes(equityHolderIdentifier);

            Assert.That(twoFactorShortToken.StatusCode, Is.EqualTo(400));
            Assert.That(twoFactorShortToken.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(twoFactorShortToken.Errors["DateOfBirth"],
                Is.EqualTo(new[] { "The DateOfBirth field is required." }));
        }


        [Test]
        [Priority(2)]
        public void TwoFactorTokenRequestWithEmptyTaxIdTest_TC43107()
        {
            equityHolderIdentifier.EquityHolderCode = null;
            equityHolderIdentifier.SsnLastFour = null;
            var twoFactorShortToken =
                TdaApiClient.RequestTwoFactorShortTokenWithDifferentStatusCodes(equityHolderIdentifier);

            Assert.That(twoFactorShortToken.StatusCode, Is.EqualTo(400));
            Assert.That(twoFactorShortToken.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(twoFactorShortToken.Errors["SsnLastFour"],
                Is.EqualTo(new[] { "SsnLastFour is required if EquityHolderCode is null or white space." }));
        }

        [Test]
        [Priority(2)]
        public void TwoFactorTokenRequestWithEmptyZipTest_TC43107()
        {
            equityHolderIdentifier.EquityHolderCode = null;
            equityHolderIdentifier.PostalCode = null;
            var twoFactorShortToken =
                TdaApiClient.RequestTwoFactorShortTokenWithDifferentStatusCodes(equityHolderIdentifier);

            Assert.That(twoFactorShortToken.StatusCode, Is.EqualTo(400));
            Assert.That(twoFactorShortToken.ReasonPhrase, Is.EqualTo("Bad Request"));
            Assert.That(twoFactorShortToken.Errors["PostalCode"],
                Is.EqualTo(new[] { "PostalCode is required if EquityHolderCode is null or white space." }));
        }
    }
}
