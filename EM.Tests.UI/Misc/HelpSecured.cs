using EM.Tests.Core;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Misc
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class HelpSecured : BaseDiabloTest
    {
        [Priority(2)]
        [TestCase("/em/help/Content/Home.htm")]
        [TestCase("/em/help/Default.htm")]
        public void HelpSystemShouldBeSecured_TC28808(string path)
        {
            new LoginPage(Driver, true, path).Load();
        }
    }
}
