using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Roles
{
    public class ReportBuilder : RolesBaseTest
    {
        public ReportBuilder()
            : base(LoginRole.ReportBuilder)
        {
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.Unstable)] // role is missing on qawebman even when it's selected in admin, Why?
        public void ReportBuilderCanRunReport_TC32988()
        {
            var reportInfo = ReportsManager.GetAttribute(ReportsEnum.MarketPrices);
            var title = reportInfo.Title;
            var name = reportInfo.Name;

            ReportsList.Load();
            ReportsList.Open(title);
            using (var r = ReportLaunchActions.RunStandard())
            {
                Assert.That(r.ReportName, Is.EqualTo(name));
            }
        }
    }
}