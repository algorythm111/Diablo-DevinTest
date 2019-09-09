using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.Model.Legacy;
using EM.Tests.UI.Model.OldPortal;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using Assert = NUnit.Framework.Assert;
using EM.Tests.UI.Model.Portal;

namespace EM.Tests.UI.Misc
{
    public class SsoLogin : BaseDiabloTest
    {
        [TestCase(35378, false, true)]
        [TestCase(35381, true, false)]
        [Priority(1)]
        public void SsoLoginEmployeeOnly(int tc, bool signAssertion, bool signResponse)
        {
            SsoHelper.LogInThroughSso(Driver, "QASSOISSUERFEDID", "MURPHY_SSO1", signAssertion, signResponse);

            new PortalNextDashboard(Driver).Load();
        }

        [TestCase(35380, false, true)]
        [TestCase(35383, true, false)]
        [Priority(1)]
        public void SsoLoginSingleRole(int tc, bool signAssertion, bool signResponse)
        {
            SsoHelper.LogInThroughSso(Driver, "QASSOISSUERFEDID", "Stesterson", signAssertion, signResponse);

            var dashboard = new DashboardPage(Driver).Load();
            // Assert.That(dashboard.NavBar.ExpandUser().ChangePasswordDisplayed, Is.False);
        }

        [TestCase(35379, false, true)]
        [TestCase(35382, true, false)]
        [Priority(1)]
        public void SsoLoginMultipleRole(int tc, bool signAssertion, bool signResponse)
        {
            SsoHelper.LogInThroughSso(Driver, "QASSOISSUERFEDID", "Seinfeld_SSO1", signAssertion, signResponse);

            var signInPage = new SignInProfile(Driver).Load();
            var dashboard = signInPage.SelectRoleExpectingDashboard(LoginRole.StockOptionAdmin);
            // Assert.That(dashboard.NavBar.ExpandUser().ChangePasswordDisplayed, Is.False);
        }

        [Test]
        [Priority(2)]
        public void LogInToPortalThroughBlowfishSso_TC35526()
        {
            SsoHelper.LogInThroughBlowfishSso(Driver, "STOCKCRO$$", "78106756", "D59");

            new PortalNextDashboard(Driver).Load();
        }

        //[TestCase("RAYMOND_JAMES-29075580.xml", LoginTargetKind.NewPortal)] // Expired
        [TestCase("idp.sungardas.com-14032.xml", LoginTargetKind.NewPortal)]
        //[TestCase("erich.schulze@imperva.com.xml", LoginTargetKind.SignIn)]
        //[TestCase("vincenzo.iozzo@crowdstrike.com.xml", LoginTargetKind.NewPortal)]
        [TestCase("Caryn.Clements@CrossFirstbank.com.xml", LoginTargetKind.NewPortal)]
        //[TestCase("ssundara@nerdwallet.com.xml", LoginTargetKind.NewPortal)]
        [TestCase("alex.campbell@xero.com.xml", LoginTargetKind.NewPortal)]
        [TestCase("OLDNATIONAL.COM-Kqhp3Xt7eRoB.xml", LoginTargetKind.NewPortal)]
        [TestCase("okta.com-ell22033-100030000.xml", LoginTargetKind.NewPortal)]
        [TestCase("ashetty@apttus.com.xml", LoginTargetKind.NewPortal)]
        [TestCase("tdameritrade-glkvW8pp.xml", LoginTargetKind.NewPortal)]
        [TestCase("okta.com-Kin10018-210338.xml", LoginTargetKind.NewPortal)]
        [TestCase("fs.usacs.com-USA44718-15871.xml", LoginTargetKind.NewPortal)]
        [TestCase("QASSOISSUERFEDID-FEY_SSO1.xml", LoginTargetKind.NewPortal)]
        [TestCase("QASSOLEGACY-ORAIDERS.xml", LoginTargetKind.NewPortal)]
        //[TestCase("PERSHING_MAXIM-NXMDWC-NXZ020169.xml", LoginTargetKind.NewPortal)]
        //[TestCase("PERSHING_MAXIM-NXMDWC-NXZ020169-xmldecl.xml", LoginTargetKind.NewPortal)]
        [TestCase("TCF16196-168158.xml", LoginTargetKind.NewPortal)]
        [TestCase("American_Equity-AEL152184-AEL1065.xml", LoginTargetKind.NewPortal)]
        //[TestCase("Brittany.Degroot@us.mcd.com.xml", LoginTargetKind.Legacy)]
        //[TestCase("okta.com-Cro92618-F4F19285N.xml", LoginTargetKind.NewPortal)]
        [TestCase("onelogin.com-RAYJAM_AHS-861710.xml", LoginTargetKind.NewPortal)]
        [TestCase("emma.baumstarck@airbnb.com.xml", LoginTargetKind.NewPortal)]
        [TestCase("rick.smith@datastax.com.xml", LoginTargetKind.NewPortal)]
        [TestCase("Bethany.Krzywiecki@us.mcd.com.xml", LoginTargetKind.SignIn)]
        //[TestCase("willy.campbell@imperva.com.xml", LoginTargetKind.SignIn)]
        [TestCase("david.wilbur@imperva.com.xml", LoginTargetKind.SignIn)]
        //[TestCase("gerry.blunt@imperva.com.xml", LoginTargetKind.SignIn)]
        //[TestCase("NationalVisionInc-KKUMARI1.xml", LoginTargetKind.NewPortal)]
        [TestCase("AirbnbInc-JESSE@AIRBNB.COM.xml", LoginTargetKind.NewPortal)]
        [TestCase("TCFFinancialCorporation-NJONES98.xml", LoginTargetKind.NewPortal)]
        [TestCase("SungardAvailabilityServices-KGRAFJE1.xml", LoginTargetKind.NewPortal)]
        [TestCase("CrossFirstBanksharesInc-Caryn.Clements@CrossFirstbank.com.xml", LoginTargetKind.NewPortal)]
        [TestCase("UnitedParcelServicesOasisSupplyCorporation-AFAJARDO1.xml", LoginTargetKind.SignIn)]
        [TestCase("FirstBusinessFinancialServicesInc-dovokaitys@firstbusiness.com.xml", LoginTargetKind.NewPortal)]
        [TestCase("SemtechCorporation-JWHALEN27.xml", LoginTargetKind.SignIn)]
        [TestCase("AirbnbInc-emma.baumstarck@airbnb.com.xml", LoginTargetKind.NewPortal)]
        [TestCase("AMNHealthcareServicesInc-AGARCIA341.xml", LoginTargetKind.NewPortal)]
        [TestCase("DataStaxInc-rick.smith@datastax.com.xml", LoginTargetKind.NewPortal)]
        [TestCase("McDonaldsCorporation-BKRZYWIECKI.xml", LoginTargetKind.SignIn)]
        [TestCase("USACSManagementGroupLtd-AKNAUT.xml", LoginTargetKind.NewPortal)]
        [TestCase("PhillipsEdisonCompanyLTD-RADDY1.xml", LoginTargetKind.NewPortal)]
        [TestCase("TDAmeritrade-LFRAZIER32.xml", LoginTargetKind.NewPortal)]
        [TestCase("OldNationalBancorp-JCLAYBON.xml", LoginTargetKind.NewPortal)]
        [TestCase("CareDxInc-MDIXON86.xml", LoginTargetKind.NewPortal)]
        [TestCase("QASSOClientLegacy-ORAIDERS.xml", LoginTargetKind.NewPortal)]
        [TestCase("QASSOIssuerFederationID-TFEY_SSO1.xml", LoginTargetKind.NewPortal)]
        [TestCase("MiMedxGroupInc-DJONES658.xml", LoginTargetKind.NewPortal)]
        [TestCase("ImpervaInc-DWILBUR11.xml", LoginTargetKind.SignIn)]
        [TestCase("IdahoPowerCompany-JED1888.xml", LoginTargetKind.NewPortal)]
        [TestCase("ApttusCorporation-ashetty@apttus.com.xml", LoginTargetKind.NewPortal)]
        [TestCase("AmericanEquityInvestmentLifeHoldingCompany-JTOLMEN.xml", LoginTargetKind.NewPortal)]
        [TestCase("BAMLBrokerCompany-WLAURA1.xml", LoginTargetKind.Diablo, Category = TestCategory.BamlOnly)]
        [TestCase("BAMLBrokerCompany-SSUTTON12.xml", LoginTargetKind.Diablo, Category = TestCategory.BamlOnly)]
        [TestCase("BAMLBrokerCompany-BIMRAN.xml", LoginTargetKind.Diablo, Category = TestCategory.BamlOnly)]
        [TestCase("BAMLBrokerCompany-BLARE.xml", LoginTargetKind.Diablo, Category = TestCategory.BamlOnly)]
        [Priority(2)]
        public void LogInUsingSamlResponse_TC36077(string fileName, LoginTargetKind loginTargetKind)
        {
            Assert.That(SsoHelper.IsTimestampCheckSkipped(Db), "SKIP_TOKEN_AND_TIMESTAMP_CHECK");
            SsoHelper.LogInUsingSamlResponse(Driver, EnvironmentManager.Instance.GetInputFile("SamlResponses\\" + fileName));

            if (loginTargetKind == LoginTargetKind.NewPortal)
                new PortalNextPage(Driver).Load();
            else if (loginTargetKind == LoginTargetKind.Diablo)
                new DashboardPage(Driver).Load();
            else if (loginTargetKind == LoginTargetKind.Legacy)
                new LegacyHome(Driver).Load();
            else if (loginTargetKind == LoginTargetKind.SignIn)
                new SignInProfile(Driver).Load();
            else
                throw new NotImplementedException($"loginTargetKind = {loginTargetKind}");
        }

        [TestCase(36576, "https://www.google.com/")]
        [TestCase(36577, null)]
        public void LogOutToSessionEndUrl(int tc, string sessionEndUrl)
        {
            var samlResponseFileName = EnvironmentManager.Instance.GetInputFile("SamlResponses\\QASSOLEGACY-ORAIDERS.xml");
            var ssoProviderName = "QASSOLEGACY";

            // Set the session end URL
            var ssoProvider = Db.Database.EMS_SSO_PROVIDERS.Single(p => p.UNIQUENAMEIDENTIFIER == ssoProviderName);
            ssoProvider.SESSIONENDURL = sessionEndUrl;
            Db.Database.SaveChanges();

            // Log in
            Assert.That(SsoHelper.IsTimestampCheckSkipped(Db), "SKIP_TOKEN_AND_TIMESTAMP_CHECK");
            SsoHelper.LogInUsingSamlResponse(Driver, samlResponseFileName);
            new PortalNextDashboard(Driver).Load().OldPortal();

            // Log out
            new PortalNavBar(Driver).ClickLogout();
            if (sessionEndUrl == null)
            {
                new LegacySsoSessionEnd(Driver).Load();
            }
            else
            {
                new WebDriverWait(Driver, TimeSpan.FromSeconds(30)).Until(d => new Uri(d.Url) == new Uri(sessionEndUrl));
            }
        }

        [Test]
        [Priority(2)]
        public void LogOutByTimeoutToSessionEndUrl_TC36751()
        {
            var samlResponseFileName = EnvironmentManager.Instance.GetInputFile("SamlResponses\\QASSOLEGACY-ORAIDERS.xml");
            var ssoProviderName = "QASSOLEGACY";
            var companyName = "QA-SSO Issuer Legacy";
            var sessionEndUrl = "https://google.com";

            // Set the session end URL
            var ssoProvider = Db.Database.EMS_SSO_PROVIDERS.Single(p => p.UNIQUENAMEIDENTIFIER == ssoProviderName);
            ssoProvider.SESSIONENDURL = sessionEndUrl;
            Db.Database.SaveChanges();

            // Set the session timeout to 1 minute
            var companyId = ApiClient.GetCompanyNames().Single(kv => kv.Value == companyName).Key;
            Db.SetWebSiteTimeout(companyId, 1);

            // Log in
            Assert.That(SsoHelper.IsTimestampCheckSkipped(Db), "SKIP_TOKEN_AND_TIMESTAMP_CHECK");
            SsoHelper.LogInUsingSamlResponse(Driver, samlResponseFileName);
            new PortalNextDashboard(Driver).Load();

            // Wait until the session expires
            Thread.Sleep(90000);

            // Refresh and wait until the page is redirected to google.com
            Driver.Navigate().Refresh();
            try
            {
                new WebDriverWait(Driver, TimeSpan.FromSeconds(30)).Until(d => d.Url == sessionEndUrl);
            }
            catch (WebDriverTimeoutException)
            {
                Assert.Inconclusive("User Story 35637: SSO - logout returns to Diablo login page");
            }
        }

        [Test]
        [Priority(2)]
        public void NoChangePasswordLinkForSsoUsers_TC37261()
        {
            SsoHelper.LogInThroughSso(Driver, "QASSOISSUERFEDID", "Seinfeld_SSO1", true, false);

            var signInPage = new SignInProfile(Driver).Load();
            var dashboard = signInPage.SelectRoleExpectingDashboard(LoginRole.StockOptionAdmin);

            Assert.That(dashboard.NavBar.ExpandUser().ChangePasswordDisplayed, Is.False);
        }

        [TestCase(LoginTargetKind.SignIn)]
        [TestCase(LoginTargetKind.Diablo)]
        [Category(TestCategory.BamlAndNonBaml)]
        [Priority(2)]
        public void SsoLoginTemporaryUser(LoginTargetKind loginTargetKind)
        {
            var provider = EnvironmentManager.Instance.IsBaml ? "http://bol.ml.com/certent" : "QASSOISSUERFEDID";
            var loginId = GetNextName();
            var federationId = GetNextName();

            var userId = Db.CreateUser(loginId, "Password11@");
            Db.Database.BS__EMS_USERS.Single(u => u.USERID == userId).SSOENABLED = "Y";
            Db.Database.SaveChanges();
            TestTemporaryEntities.QueueDisposal(() => Db.UserManagementRepository.DeleteUser(userId));

            var providerId = (int)Db.Database.EMS_SSO_PROVIDERS.Single(p => p.UNIQUENAMEIDENTIFIER == provider).COMPANYID;
            Db.AddSsoCompanyRelation(providerId, CompanyId);
            Db.AddUserFederationMap(providerId, federationId, loginId);
            Db.AddCompanyRoleUser(CompanyId, (int)LoginRole.ESPPPlanAdmin, userId);
            if (loginTargetKind == LoginTargetKind.SignIn)
                Db.AddCompanyRoleUser(CompanyId, (int)LoginRole.StockOptionAdmin, userId);

            SsoHelper.LogInThroughSso(Driver, provider, federationId, true, false);

            if (loginTargetKind == LoginTargetKind.SignIn)
                new SignInProfile(Driver).Load().SelectRoleExpectingDashboard(LoginRole.StockOptionAdmin);
            else
                new DashboardPage(Driver).Load();

            new NavBar(Driver).ExpandUser().ClickLogout();
        }

        [Test]
        [Priority(2)]
        public void SsoLoginSingleRoleNoFlashingRoleSelectionPage_TC36748()
        {
            SsoHelper.LogInThroughSso(Driver, "QASSOISSUERFEDID", "Stesterson", false, true);

            DateTime start = DateTime.Now;
            while (DateTime.Now < start.AddSeconds(15))
            {
                var roleSelectionElement = Driver.FindElements(By.Id("roles")).FirstOrDefault();
                Assert.That(roleSelectionElement, Is.Null, "There must be no role selection combo box on the page");
                Thread.Sleep(20);
            }

            new DashboardPage(Driver).Load();
        }

        public enum LoginTargetKind
        {
            Diablo,
            Legacy,
            LegacyPortal,
            NewPortal,
            SignIn
        }
    }
}
