using EM.Tests.Core;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Portal2.Contact
{
    public class ContactTests : BasePortal2Test
    {
        public ContactTests() : base(nameof(ContactTests)) { }

        [Test]
        public void CompanyInformation()
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.DisplayLine1 = StaticRandom.GetString();
            company.ParticipantPortalConfiguration.DisplayLine2 = StaticRandom.GetString();
            company.ParticipantPortalConfiguration.DisplayLine3 = StaticRandom.GetString();
            ApiClient.UpdateCompany(company).CheckSuccess();

            Page.Contact.Reload();
            Assert.That(Page.Contact.CompanyDisplayedLine1, Is.EqualTo(company.ParticipantPortalConfiguration.DisplayLine1));
            Assert.That(Page.Contact.CompanyDisplayedLine2, Is.EqualTo(company.ParticipantPortalConfiguration.DisplayLine2));
            Assert.That(Page.Contact.CompanyDisplayedLine3, Is.EqualTo(company.ParticipantPortalConfiguration.DisplayLine3));
        }

        [Test]
        public void BrokerInformation()
        {
            // TODO
        }
    }
}
