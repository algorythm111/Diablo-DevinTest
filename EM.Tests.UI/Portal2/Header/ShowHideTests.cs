using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Users;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.Portal2.Header
{
    public class ShowHideTests : BasePortal2Test
    {
        // Execute these tests on a temporary company
        public ShowHideTests() : base(nameof(ShowHideTests)) { }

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

        [TestCase("ShowDashboardTab", "DashboardDisplayed", true)]
        [TestCase("ShowDashboardTab", "DashboardDisplayed", false)]

        [TestCase("ShowPortfolioTab", "PortfolioDisplayed", true)]
        [TestCase("ShowPortfolioTab", "PortfolioDisplayed", false)]

        [TestCase("ShowTransactionsTab", "TransactionsDisplayed", true)]
        [TestCase("ShowTransactionsTab", "TransactionsDisplayed", false)]

        [TestCase("ShowSharesIssuedTab", "SharesDisplayed", true)]
        [TestCase("ShowSharesIssuedTab", "SharesDisplayed", false)]

        [TestCase("ShowESPPTab", "EsppDisplayed", true)]
        [TestCase("ShowESPPTab", "EsppDisplayed", false)]

        [TestCase("ShowDocumentsTab", "DocumentsDisplayed", true)]
        [TestCase("ShowDocumentsTab", "DocumentsDisplayed", false)]
        public void ShowHideTest(string tabSettingPropertyName, string dashboardPageObjectPropertyName, bool showHide)
        {
            var company = ApiClient.GetCompany(CompanyId);
            var tabSettings = company.ParticipantPortalConfiguration.TabsSettings;
            tabSettings.GetType().GetProperty(tabSettingPropertyName).SetValue(tabSettings, showHide);
            ApiClient.UpdateCompany(company);

            var navBar = Page.Dashboard.Reload().NavBar;
            var isDisplayed = navBar.GetType().GetProperty(dashboardPageObjectPropertyName).GetValue(navBar);
            Assert.That(isDisplayed, Is.EqualTo(showHide));
        }


        [Test]
        public void ShowHideContact([Values]bool showHide)
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowDashboardTab = true;
            company.ParticipantPortalConfiguration.DisplayLine1 = showHide ? GetNextName() : "";
            ApiClient.UpdateCompany(company);

            Page.Dashboard.Reload();
            Assert.That(Page.Dashboard.NavBar.ContactDisplayed, Is.EqualTo(showHide));
        }
    }
}
