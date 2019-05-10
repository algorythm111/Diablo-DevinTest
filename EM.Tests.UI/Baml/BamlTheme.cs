using EM.BusinessLogic.Home.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Baml
{
    [Category(TestCategory.BamlOnly)]
    public class BamlTheme : BaseDiabloTest
    {
        public BamlTheme()
        {
            Assume.That(EnvironmentManager.Instance.TestingEnvironment.TestingDataSource, Is.EqualTo("baml"));
        }

        [Test]
        [Priority(2)]
        public void DashboardAnnouncementsImage_TC35536()
        {
            var dashboardMessage = SiteFactory.CreateDashboardMessage((int)Role, WidgetEnum.Amt, GetNextName());
            dashboardMessage.Id = Db.CreateDashboardMessage(dashboardMessage);
            TestTemporaryEntities.QueueDisposal(() => Db.DeleteDashboardMessage(dashboardMessage.Id));

            DashboardPage.Load();

            // Wait for the Announcements widget to load
            new WebDriverWait(Driver, TimeSpan.FromSeconds(30)).Until(d => DashboardPage.AnnouncementsWidgetDisplayed);

            // Check that the BAML announcement icon is visible
            var bamlImageElements = Driver.FindElements(By.Id("dashboardAnnouncementsImg-baml"));
            Assert.That(bamlImageElements, Has.Exactly(1).Items);
            Assert.That(bamlImageElements.Single().GetCssValue("display"), Is.EqualTo("block"));

            // Check that the regular announcement icon is not visible
            var nonBamlImageElements = Driver.FindElements(By.Id("dashboardAnnouncementsImg"));
            Assert.That(nonBamlImageElements.Single().GetCssValue("display"), Is.EqualTo("none"));
        }

        [Test]
        [Priority(2)]
        public void BamlColors_TC35531()
        {
            DashboardPage.Load();

            // Check the color of the navigation bar
            //Assert.That(NavBar.GetBackgroundColor(), Is.EqualTo("rgba(0, 82, 194, 1)").Or.EqualTo("rgb(0, 82, 194)"));
            Assert.That(NavBar.GetBackgroundColor(), Is.EqualTo("rgba(195, 20, 3, 1)").Or.EqualTo("rgb(195, 20, 3)"));

            // Check the BAML logo
            var logo = Driver.FindElements(By.CssSelector(".header-branding-logo img"));
            Assert.That(new Uri(logo.Single().GetAttribute("src")).AbsolutePath, Is.EqualTo("/em/content/assets/baml/logo.png").IgnoreCase);

            // Check the calendar's background color
            ParticipantsList.Load();
            var calendar = ParticipantsList.CurrentDateCalendar.Load();
            Assert.That(calendar.GetHeaderBackgroundColor(), Is.EqualTo("rgba(0, 82, 194, 1)").Or.EqualTo("rgb(0, 82, 194)"));
        }
    }
}
