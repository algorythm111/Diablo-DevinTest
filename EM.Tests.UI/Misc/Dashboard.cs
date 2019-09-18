using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc
{
    public class Dashboard : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void DashboardDiabloAnnouncements_TC24530()
        {
            DashboardPage.Load();

            Assert.True(DashboardPage.AnnouncementsWidgetDisplayed, "AnnouncementsDisplayed");
            Assert.True(DashboardPage.AnnouncementsBoxLoaded, "AnnouncementsBoxLoaded");
            Assert.That(DashboardPage.WidgetAnnouncementMessages, Is.Not.Empty);

            // 15 Apr 2019: The Equity Management Experience link is not in Announcements anymore
            /*using (var page = DashboardPage.OpenExperienceResource())
            {
                page.Load();
                Assert.That(page.Title, Does.Contain("Resource Center"));
            }*/
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void DashboardDiabloSharesAllocated_TC24530()
        {
            DashboardPage.Load();
            Assert.True(DashboardPage.ShareBalanceWidgetDisplayed, "Shares Allocated widget is not displayed");

            var page = DashboardPage.OpenPlan(0);
            Assert.That(page.PlanId, Is.Not.Empty);
        }

        [Test] // may fail when there are no news
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void DashboardDiabloNews_TC24530()
        {
            DashboardPage.Load();
            Assume.That(DashboardPage.NewsWidgetDisplayed, "News widget is not displayed");

            // The bootcamp link is not in the widget anymore
            /*using (var page = DashboardPage.OpenBootCampPage())
            {
                page.Load();
                Assert.AreEqual("Equity Management Bootcamp", page.Title);
            }*/
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void DashboardDiabloAlerts_TC24530()
        {
            DashboardPage.Load();
            Assert.True(DashboardPage.AlertsWidgetDisplayed, "Alerts widget is not displayed");
            //Assert.True(DashboardPage.NewsWidgetDisplayed, "News widget is not displayed");

            using (var page = DashboardPage.OpenSOC1())
            {
                page.Load();
                Assert.That(page.Title, Is.EqualTo("Certent EM Platform SOC and Security Documentation"));
            }
        }

        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.CPSUB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.PNQ)]
        public void SearchBox_TC31562(AwardType awardType)
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var expectedAwardType = awardType.GetDescription();
            if (awardType == AwardType.RSU || awardType == AwardType.RSA)
            {
                expectedAwardType = expectedAwardType.Substring(expectedAwardType.Length - 1, 1);
            }

            DashboardPage.Load();
            var results = NavBar.SearchBox.EnterText(award.AwardNumber).Select(x => x.Text);
            Assert.That(results, Is.All.Contain(award.AwardNumber));
            Assert.That(results, Is.All.Contain(expectedAwardType));
            Assert.That(results, Is.All.Contain(equityHolder.FirstName));
            Assert.That(results, Is.All.Contain(equityHolder.LastName));
            Assert.That(results, Is.All.Contain(equityHolder.EquityHolderCode));
        }
    }
}