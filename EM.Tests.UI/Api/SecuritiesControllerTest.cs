using System;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Entities.Results;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.Smoke)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class SecuritiesControllerTest : BaseWebDriverTest
    {
        public SecuritiesControllerTest()
            : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        [Test]
        public void Api_SecuritiesController_GetSecuritiesList()
        {
            var securities = ApiClient.GetSecuritiesList();
            Assert.That(securities.Select(x => x.Id), Is.All.GreaterThan(0));
        }

        [Test]
        public void Api_SecuritiesController_CreateUpdateAndDeleteSecurity()
        {
            Security security = new Security()
            {
                SecurityName = "TestApiClient_" + StaticRandom.GetString(),
                GeneralBasis = GeneralBasis.Close,
                SecurityType = SecurityType.CommonStock,
                OriginalPrice = 15,
                PrinicipalSum = 10m,
                InterestRate = 2.2m,
                TermMonths = 12,
            };

            // Create a security.
            SaveResult creationResult = ApiClient.CreateSecurity(security);
            Assert.True(creationResult.Successful);
            Assert.That(creationResult.CreatedIds, Has.Exactly(1).Items);

            // Retrieve the list of securities and verify that the newly created security is in it.
            var securityNames = ApiClient.GetSecuritiesList().Select(s => s.SecurityName);
            Assert.That(securityNames, Does.Contain(security.SecurityName));

            // Update the security
            var newSecurityName = GetNextName();
            security.Id = creationResult.CreatedIds.First();
            security.SecurityName = newSecurityName;
            ApiClient.UpdateSecurity(security).CheckSuccess();

            // Check that the name has been updated
            security = ApiClient.GetSecurity(security.Id);
            Assert.That(security.SecurityName, Is.EqualTo(newSecurityName));

            // Delete the security.
            SaveResult deletionResult = ApiClient.DeleteSecurity(security.Id);
            Assert.True(deletionResult.Successful);

            // Retrieve the list of securities again and verify that the deleted security is not in it.
            securityNames = ApiClient.GetSecuritiesList().Select(s => s.SecurityName);
            Assert.That(securityNames, Does.Not.Contain(security.SecurityName));
        }

        [Test]
        public void Api_SecuritiesController_CreateAndDeleteMarketPrice()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.MarketPrices.Clear();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var receivedMarketPrices = ApiClient.GetMarketPrices(security.Id);
            Assert.That(receivedMarketPrices, Is.Empty);

            var price = new MarketPrice
            {
                HighPrice = 50,
                LowPrice = 37,
                ClosePrice = 44,
                PriceDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified)
            };

            ApiClient.CreateMarketPrice(security.Id, price);
            receivedMarketPrices = ApiClient.GetMarketPrices(security.Id);
            Assert.That(receivedMarketPrices, Has.One.Items);
            Assert.That(receivedMarketPrices.Single().PriceDate, Is.EqualTo(DateTime.Today));
            Assert.That(receivedMarketPrices.Single().HighPrice, Is.EqualTo(price.HighPrice));
            Assert.That(receivedMarketPrices.Single().LowPrice, Is.EqualTo(price.LowPrice));
            Assert.That(receivedMarketPrices.Single().ClosePrice, Is.EqualTo(price.ClosePrice));

            ApiClient.DeleteMarketPrice(security.Id, price.PriceDate);

            receivedMarketPrices = ApiClient.GetMarketPrices(security.Id);
            Assert.That(receivedMarketPrices, Is.Empty);
        }
    }
}
