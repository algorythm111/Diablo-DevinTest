using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Users;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.Portal2.Header
{
    public class NavigationTests : BasePortal2Test
    {
        // Execute these tests on a temporary company
        public NavigationTests() : base(nameof(NavigationTests)) { }

        private EquityHolder equityHolder;
        private UserAccount account;
        private List<IAward> awards;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            // update company settings to show all tabs
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowDashboardTab = true;
            company.ParticipantPortalConfiguration.TabsSettings.ShowDocumentsTab = true;
            company.ParticipantPortalConfiguration.TabsSettings.ShowESPPTab = true;
            company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
            company.ParticipantPortalConfiguration.TabsSettings.ShowSharesIssuedTab = true;
            company.ParticipantPortalConfiguration.TabsSettings.ShowTransactionsTab = true;
            company.FtpProfile.Password = "Password1!"; // to avoid error: Error saving company
            ApiClient.UpdateCompany(company);

            // create user
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            account = FixtureTemporaryEntities.CreatePortalUser(equityHolder);

            // create awards
            awards = new List<IAward>()
            {
                AwardFactory.CreateISO(equityHolder.Id),
                AwardFactory.CreateRSA(equityHolder.Id),
                AwardFactory.CreatePSUM(equityHolder.Id),
            };

            awards = awards.Select(a => FixtureTemporaryEntities.CreateAndGetAward(a, true)).ToList();
        }

        [Test]
        public void NavBar_DashboardItemActiveAfterLogin()
        {
            new LoginPage(Driver).Load();
            Page.Dashboard.Load();
            Assume.That(Page.Dashboard.NavBar.DashboardActive, Is.True,
                "Bug 39476: Header navigation bar does not highlight Dashboard item unless it's clicked");
        }

        [Test]
        public void NavBar_DocumentsItemActive()
        {
            var navBar = Page.Dashboard.Load().NavBar;
            Assume.That(navBar.DocumentsDisplayed);

            navBar.Documents();
            Assert.That(navBar.DashboardActive, Is.False);
            Assert.That(navBar.PortfolioActive, Is.False);
            Assert.That(navBar.TransactionsActive, Is.False);
            Assert.That(navBar.SharesActive, Is.False);
            Assert.That(navBar.EsppActive, Is.False);
            Assert.That(navBar.DocumentsActive, Is.True);
        }

        [Test]
        public void NavBar_EsppItemActive()
        {
            var navBar = Page.Dashboard.Load().NavBar;
            Assume.That(navBar.EsppDisplayed);

            navBar.Espp();
            Assert.That(navBar.DashboardActive, Is.False);
            Assert.That(navBar.PortfolioActive, Is.False);
            Assert.That(navBar.TransactionsActive, Is.False);
            Assert.That(navBar.SharesActive, Is.False);
            Assert.That(navBar.EsppActive, Is.True);
            Assert.That(navBar.DocumentsActive, Is.False);
        }

        [Test]
        public void NavBar_SharesItemActive()
        {
            var navBar = Page.Dashboard.Load().NavBar;
            Assume.That(navBar.SharesDisplayed);

            navBar.Shares();
            Assert.That(navBar.DashboardActive, Is.False);
            Assert.That(navBar.PortfolioActive, Is.False);
            Assert.That(navBar.TransactionsActive, Is.False);
            Assert.That(navBar.SharesActive, Is.True);
            Assert.That(navBar.EsppActive, Is.False);
            Assert.That(navBar.DocumentsActive, Is.False);
        }

        [Test]
        public void NavBar_TransactionsItemActive()
        {
            var navBar = Page.Dashboard.Load().NavBar;
            Assume.That(navBar.TransactionsDisplayed);

            navBar.Transactions();
            Assert.That(navBar.DashboardActive, Is.False);
            Assert.That(navBar.PortfolioActive, Is.False);
            Assert.That(navBar.TransactionsActive, Is.True);
            Assert.That(navBar.SharesActive, Is.False);
            Assert.That(navBar.EsppActive, Is.False);
            Assert.That(navBar.DocumentsActive, Is.False);
        }

        [Test]
        public void NavBar_PortfolioItemActive()
        {
            var navBar = Page.Dashboard.Load().NavBar;
            Assume.That(navBar.PortfolioDisplayed);

            navBar.Portfolio();
            Assert.That(navBar.DashboardActive, Is.False);
            Assert.That(navBar.PortfolioActive, Is.True);
            Assert.That(navBar.TransactionsActive, Is.False);
            Assert.That(navBar.SharesActive, Is.False);
            Assert.That(navBar.EsppActive, Is.False);
            Assert.That(navBar.DocumentsActive, Is.False);
        }

        [Test]
        public void NavBar_Account()
        {
            var navBar = Page.Dashboard.Load().NavBar;
            navBar.Account();

            Assert.That(navBar.DashboardActive, Is.False);
            Assert.That(navBar.PortfolioActive, Is.False);
            Assert.That(navBar.TransactionsActive, Is.False);
            Assert.That(navBar.SharesActive, Is.False);
            Assert.That(navBar.EsppActive, Is.False);
            Assert.That(navBar.DocumentsActive, Is.False);
        }

        [Test]
        public void NavBar_Company()
        {
            var company = ApiClient.GetCompany(CompanyId);

            if (string.IsNullOrWhiteSpace(company.ParticipantPortalConfiguration.DisplayLine1))
            {
                company.ParticipantPortalConfiguration.DisplayLine1 = GetNextName();
                ApiClient.UpdateCompany(company);
            }

            var navBar = Page.Dashboard.Reload().NavBar;
            navBar.Company();

            Assert.That(navBar.DashboardActive, Is.False);
            Assert.That(navBar.PortfolioActive, Is.False);
            Assert.That(navBar.TransactionsActive, Is.False);
            Assert.That(navBar.SharesActive, Is.False);
            Assert.That(navBar.EsppActive, Is.False);
            Assert.That(navBar.DocumentsActive, Is.False);
        }
    }
}
