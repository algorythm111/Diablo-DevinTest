using EM.Tests.Core;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Misc
{
    [Priority(2)]
    [Category(TestCategory.Bvt)]
    [Category(TestCategory.Smoke)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class NavigationReports : BaseDiabloTest
    {
        [SetUp]
        public void OneTimeSetUp()
        {
            SecuredPage.Load();
        }

        [Test]
        public void NavBarReports()
        {
            NavBar.RunReports();
        }

        [Test]
        public void NavBarReportsBatchReporting()
        {
            NavBar.BatchReporting();
        }

        [Test]
        public void NavBarReportsBatchReportingBatchAdministration()
        {
            NavBar.BatchReporting();
            BatchReportsTabBar.BatchAdministration();
        }

        [Test]
        // Bug 28693:UX - Batch Queue page is not loading
        public void NavBarReportsBatchReportingBatchQueue()
        {
            NavBar.BatchReporting();
            BatchReportsTabBar.BatchQueue();
        }

        [Test]
        public void NavBarHelp()
        {
            NavBar.Help();
        }
    }
}
