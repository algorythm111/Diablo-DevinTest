using EM.Tests.Core;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Reports
{
    public class LaunchReportPage : BaseDiabloTest
    {
        [Priority(2)]
        [TestCase(ReportsEnum.GrantActionStatus)]
        [TestCase(ReportsEnum.OptionGrantsFairValuebyAwardType)]
        [TestCase(ReportsEnum.FiscalPeriodsAssigned)]
        [TestCase(ReportsEnum.OptionForfeitures)]
        [TestCase(ReportsEnum.AwardDetail)]
        [TestCase(ReportsEnum.AwardVestingScheduleDetail)]
        public void DropDownFilterForFiscalPeriods_TC23714(ReportsEnum report)
        {
            var page = ReportsManager.Load(report);

            Assert.That(page.FiscalPeriodsFromOptions.Count, Is.GreaterThan(1));
            Assert.That(page.FiscalPeriodsToOptions.Count, Is.GreaterThan(1));
        }
    }
}
