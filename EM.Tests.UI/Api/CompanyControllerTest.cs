using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class CompanyControllerTest : BaseWebDriverTest
    {
        public CompanyControllerTest()
            : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        [Category(TestCategory.Smoke)]
        [Test]
        public void Api_CompanyController_GetCompany()
        {
            var company = ApiClient.GetCompany(CompanyId);
            Assert.That(company.Id, Is.EqualTo(CompanyId));
        }

        [Test]
        public void Api_CompanyController_GetCompanyOptions()
        {
            var companyOptions = ApiClient.GetCompanyOptions(CompanyId);
            Assert.That(companyOptions.States, Is.Not.Empty);
        }

        [Test]
        // Not a part of Smoke category on purpose: race condition
        public void Api_CompanyController_UpdateCompany()
        {
            string city = "TestApiClient" + StaticRandom.GetString();

            var company = ApiClient.GetCompany(CompanyId);
            Assert.That(company.CompanyName, Is.EqualTo(EnvironmentManager.Instance.Company));

            if (string.IsNullOrWhiteSpace(company.FtpProfile.Password))
            {
                company.FtpProfile.Password = "Password123@";
            }

            var oldCity = company.CompanyAddress.City;
            company.CompanyAddress.City = city;
            ApiClient.UpdateCompany(company).CheckSuccess();

            company = ApiClient.GetCompany(CompanyId);
            Assert.That(company.CompanyAddress.City, Is.EqualTo(city));

            company.CompanyAddress.City = oldCity;
            ApiClient.UpdateCompany(company).CheckSuccess();

            company = ApiClient.GetCompany(CompanyId);
            Assert.That(company.CompanyAddress.City, Is.EqualTo(oldCity));
        }
    }
}
