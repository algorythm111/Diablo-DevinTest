using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Misc
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class Help : BaseDiabloTest
    {
        [Test]
        public void HelpPageTest()
        {
            GrantsList.Load();
            using (var helpPage = NavBar.Help())
            {
                Assert.That(helpPage.Title, Is.EqualTo("Grants"));
            }

            CompanyGeneral.Load();
            using (var helpPage = NavBar.Help())
            {
                Assert.That(helpPage.Title, Is.EqualTo("General"));
            }
        }
    }
}
