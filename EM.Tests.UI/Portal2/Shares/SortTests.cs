using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Db;

namespace EM.Tests.UI.Portal2.Shares
{
    public class SortTests : BasePortal2Test
    {
        private Pages page;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            // TODO rework hardcoded user
            var loginId = "bblock4";
            var password = Db.GetPassword(loginId);
            page = new Pages(Driver, loginId, password, "9");
        }

        [TestCase("Shares", "shares")]
        [TestCase("Class", "class")]
        [TestCase("CertificateNo", "certificateno")]
        [TestCase("Status", "status")]
        [TestCase("IssuedOn", "issuedon")]
        // [TestCase("Source", "source")] // Bug 40943: [Shares] Sorting by source is incorrect
        public void SortBy(string propertyName, string sortHeader)
        {
            page.Shares.Load();
            var header = page.Shares.Table.Headers.Single(x => x.SortHeader == sortHeader);

            header.SortAscending();
            Assert.That(header.IsSortedAscending);
            Assert.That(page.Shares.Table.Records, Is.Ordered.By(propertyName).Ascending);

            header.SortDescending();
            Assert.That(header.IsSortedDescending);
            Assert.That(page.Shares.Table.Records, Is.Ordered.By(propertyName).Descending);
        }
    }
}
