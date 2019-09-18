using EM.Tests.Core;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.Model.Legacy;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc
{
    public class Legacy : BaseDiabloTest
    {
        [Test]
        [Priority(100)]
        public void LegacyLoginRedirectsToDiabloLogin()
        {
            new LoginPage(Driver, true, "/sys/login.aspx").Load();
        }

        [Test]
        [Priority(2)]
        public void LegacyContactUsLink_TC28145()
        {
            DashboardPage.Load();
            var contactPage = NavBar.ClassicExperience().ContactUs();
            Assume.That(contactPage.FirstNameDisplayed, "EMAIL: Contact Us link opens broken page");
            Assume.That(contactPage.SubmitDisplayed, "EMAIL: Contact Us link opens broken page");
        }

        [Test]
        [Priority(1)]
        public void LoginSequenceShouldTakeIntoAccountTheDeleteSelectedInLegacy_TC28328()
        {
            DashboardPage.Load();
            var page = NavBar.ClassicExperience();

            var ppt = page.NavBar.OpenParticipants();
            Assert.True(ppt.DeleteSelectedDisplayed);

            var grants = page.NavBar.ExpandTransactions().OpenOptionsGrants();
            Assert.True(grants.DeleteSelectedDisplayed);
        }

        [Test]
        [Priority(1)]
        public void LegacyMenuDoesNotContainCommunityItem_TC32101()
        {
            DashboardPage.Load();
            var page = NavBar.ClassicExperience();
            var menuItems = page.NavBar.Items;
            Assert.That(menuItems, Is.All.Not.EqualTo("COMMUNITY").IgnoreCase);
            Assert.That(menuItems, Has.One.Items.EqualTo("MAINTENANCE").IgnoreCase);
        }

        [Test]
        [Priority(2)]
        public void LegacyReportBuilder_TC32528_TC32988()
        {
            DashboardPage.Load();
            var repotBuilder = NavBar.ReportsBuilder();
            repotBuilder.CreateFromStandardReport();
        }

        [Test]
        [Priority(2)]
        public void LegacyMenuDoesNotContainHelp_TC44091()
        {
            DashboardPage.Load();
            var page = NavBar.ClassicExperience();
            Assert.That(page.NavBar.Items, Does.Not.Contain("System Help").IgnoreCase);
        }
    }
}
