using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;

namespace EM.Tests.UI.Portal2.Dashboard
{
    public class NewsTests : BasePortal2Test
    {
        // Execute these tests on a temporary company
        public NewsTests() : base(nameof(NewsTests)) { }

        [Test]
        public void News()
        {
            var message = StaticRandom.GetString();
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.DashboardSettings.ShowNewsAndUpdatesWidget = true;
            company.ParticipantPortalConfiguration.ParticipantPortalMessage = message;
            ApiClient.UpdateCompany(company);

            Page.Dashboard.Reload();

            Assert.That(Page.Dashboard.News, Has.Exactly(1).Items);
            Assert.That(Page.Dashboard.News.Single().Date, Is.EqualTo(DateTime.Today));
            Assert.That(Page.Dashboard.News.Single().Message, Is.EqualTo(message));
            Assert.That(Page.Dashboard.News.Single().MessageName, Is.EqualTo("Messages"));
        }
    }
}
