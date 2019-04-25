using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Entities.Results;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;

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
        public void Api_SecuritiesController_CreateAndDeleteSecurity()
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

            // Delete the security.
            var securityId = creationResult.CreatedIds.First();
            SaveResult deletionResult = ApiClient.DeleteSecurity(securityId);
            Assert.True(deletionResult.Successful);

            // Retrieve the list of securities again and verify that the deleted security is not in it.
            securityNames = ApiClient.GetSecuritiesList().Select(s => s.SecurityName);
            Assert.That(securityNames, Does.Not.Contain(security.SecurityName));
        }
    }
}
