using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Legacy;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    public class SystemAdministrator : BaseDiabloTest
    {
        private LegacySecured LegacySecured;
        private LegacyCompanyList LegacyCompanyList;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            LegacySecured = new LegacySecured(Driver, Username, Password, (int)LoginRole.SystemAdministrator);
            LegacyCompanyList = new LegacyCompanyList(Driver, LegacySecured);
        }

        [Test]
        [Priority(2)]
        public void RoleSystemAdministratorLogin_TC31053()
        {
            LegacyCompanyList.Load();
        }

        [Test]
        [Priority(2)]
        public void RoleSystemAdministratorCompanyCreate_TC19029()
        {
            string clientCompanyId = GetNextName();
            string companyName = $"~{clientCompanyId}";
            string fiscalYearEnd = "12/31";
            decimal effectiveTaxRate = 35m;
            string primaryContactFirstName = StaticRandom.GetLowercaseLatinLetters(8).ToTitleCase();
            string primaryContactLastName = StaticRandom.GetLowercaseLatinLetters(8).ToTitleCase();

            LegacyCompanyList.Load();
            var newCompany = LegacyCompanyList.AddNew();
            newCompany.EnterCompanyName(companyName);
            newCompany.EnterClientCompanyId(clientCompanyId);
            newCompany.EntertFiscalYearEnd(fiscalYearEnd);
            newCompany.EnterEffectiveTaxRate(effectiveTaxRate);
            newCompany.EntertPrimaryContactFirstName(primaryContactFirstName);
            newCompany.EntertPrimaryContactLastName(primaryContactLastName);
            newCompany.SaveAndExit();

            TestTemporaryEntities.QueueDisposal(c =>
            {
                var id = c.GetCompanyNames().Single(x => x.Value == companyName).Key;
                c.DeleteCompany(id).CheckSuccess();
            });

            LegacyCompanyList.EnterSearch(companyName).View();
            var details = LegacyCompanyList.Companies.Single(c => c.CompanyName == companyName).ClickCompanyName();

            Assert.That(details.CompanyName, Is.EqualTo(companyName));
            Assert.That(details.ClientCompanyId, Is.EqualTo(clientCompanyId));
            Assert.That(details.FiscalYearEnd, Is.EqualTo(fiscalYearEnd));
            Assert.That(details.EffectiveTaxRate, Is.EqualTo(effectiveTaxRate));
            Assert.That(details.PCFirstName, Is.EqualTo(primaryContactFirstName));
            Assert.That(details.PCLastName, Is.EqualTo(primaryContactLastName));
        }

        [Test]
        [Priority(100)]
        public void RoleSystemAdministratorCompanyDelete()
        {
            var company = CompanyFactory.CreateCompany(GetNextName());
            company.Id = ApiClient.CreateCompany(company).CreatedId();
            var companyDetail = new LegacyCompanyDetail(Driver, company.Id, LegacySecured);

            companyDetail.Load();
            var list = companyDetail.Delete();
            list.EnterSearch(company.CompanyName).View();
            Assert.That(list.Companies, Is.Empty);
        }

        [Test]
        [Priority(1)]
        public void RoleSystemAdministratorCustomerServiceAndSystemToolsNavBarNonClickable_TC32072()
        {
            var navBar = LegacyCompanyList.Load().NavBar;
            navBar.ClickCustomerService<LegacyCompanyList>();
            navBar.ClickSystemTools<LegacyCompanyList>();
        }

        [Test]
        [Priority(2)]
        public void RoleSystemAdministratorSessionTimeoutGreaterThanZero_TC32986()
        {
            var companyDetail = new LegacyCompanyDetail(Driver, CompanyId, LegacySecured);
            companyDetail.Load();
            companyDetail.EnterSessionTimeout("0");
            companyDetail.ApplySessionTimeout();
            Assert.That(companyDetail.ErrorMessage, Is.EqualTo("Session time out should be between 1 minute and 999 minutes"));
        }

        [TestCase("SC00000", true, false)]
        [TestCase("SC000000", true, true)]
        [TestCase("SC0000000", true, false)]
        [TestCase("SSSSSSSS", true, false)]
        [TestCase("", true, false)]
        [TestCase("", false, true)]
        [TestCase("AAAAA", false, true)]
        [Priority(2)]
        public void RoleSystemAdministratorOverrideFtpPasswordNetSuiteNumberValidation_TC39007(string netsuiteNumber, bool overridePassword, bool isValid)
        {
            var companyDetail = new LegacyCompanyDetail(Driver, EnvironmentManager.Instance.Company2Id, LegacySecured).Reload();
            companyDetail.SelectOverrideFtpPasswordExpiration(overridePassword);
            companyDetail.EnterNetsuiteCaseNumber(netsuiteNumber);
            companyDetail.EnterFtpPassword(GetNextName());
            if (isValid)
                companyDetail.SaveAndExit();
            else
                companyDetail.SaveAndExitExpectingError();
        }
    }
}
