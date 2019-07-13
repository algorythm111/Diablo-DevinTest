using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Reports.Interactive
{
    public class Run : BaseDiabloTest
    {
        [Priority(1)]
        [Category(TestCategory.Bvt)]
        [Category(TestCategory.ActiveBug)] // Bug 30866:UX - Interactive report not loading on QAWEBMAN and QAINTMAN
        [TestCase(ReportsEnum.ParticipantHoldingsAll)]
        // http://wiki.easiadmin.local/display/EL/Post-Release+Validation+of+Interactive+Reporting
        public void SubmitInteractiveReport(ReportsEnum report)
        {
            const string title = "Test";

            using (var loader = ReportsManager.RunInteractive(report))
            {
                loader.Menu().EnableInteractivity();
                loader.AddColumn(0, title, "Advanced...", "[AWARDTYPE]");
                loader.DeleteColumn(title);
            }
        }
    }
}
