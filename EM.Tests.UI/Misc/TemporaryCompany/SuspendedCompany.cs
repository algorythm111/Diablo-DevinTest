using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Users;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc.TemporaryCompany
{
    public class SuspendedCompany : BaseDiabloTempCompanyTest
    {
        EquityHolder equityHolder;
        UserAccount account;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            account = FixtureTemporaryEntities.CreatePortalUser(equityHolder);
        }

        [SetUp]
        public void SetUp()
        {
            var company = Db.Database.BS__EMS_COMPANIES.Single(c => c.COMPANYID == CompanyId);
            company.STATUS = "S";
            company.LASTMODDATETIME = Db.Database.Database.SqlQuery<DateTime>("select sysdate from dual").Single();
            Db.Database.SaveChanges();
        }

        [Test]
        [Priority(1)]
        public void DontAllowToLogInToSuspendedCompany_TC30516()
        {
            var signInPage = LoginPage.Load().Login(EnvironmentManager.Instance.MultipleRolesRW.Name, EnvironmentManager.Instance.MultipleRolesRW.Password);
            signInPage.SelectRole(LoginRole.StockOptionAdmin);
            signInPage.SelectCompany(CompanyName);
            new WebDriverWait(Driver, TimeSpan.FromSeconds(15)).Until(d => signInPage.LoginErrorDisplayed);

            Assert.That(signInPage.LoginErrorDisplayed, Is.True, "LoginErrorDisplayed");
            Assert.That(signInPage.LoginError, Is.EqualTo("Your company is currently suspended. Please contact Certent Customer Support."));
        }

        [Test]
        [Priority(1)]
        [Category(TestCategory.NonTdaPortal)]
        public void DontAllowToLogInToSuspendedCompanyPortal_TC30516()
        {
            var portal = new PortalTest(Driver2, account);
            portal.LoginPage.Load();
            portal.LoginPage.EnterUsername(account.LoginId);
            portal.LoginPage.EnterPassword(account.Password);
            portal.LoginPage.ClickLogin();
            new WebDriverWait(Driver, TimeSpan.FromSeconds(15)).Until(d => portal.LoginPage.LoginErrorDisplayed);

            Assert.That(portal.LoginPage.LoginErrorDisplayed, Is.True, "LoginErrorDisplayed");
            Assert.That(portal.LoginPage.LoginError, Is.EqualTo("Your company is currently suspended. Please contact Certent Customer Support."));
        }
    }
}
