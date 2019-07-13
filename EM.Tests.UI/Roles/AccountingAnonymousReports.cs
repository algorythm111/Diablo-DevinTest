using EM.BusinessLogic.Reports.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.IE;

namespace EM.Tests.UI.Roles
{
    public class AccountingAnonymousReports : RolesBaseTest
    {
        public AccountingAnonymousReports()
            : base(LoginRole.AccountingAnonymous)
        {
        }

        [IgnoreDriver(typeof(FirefoxDriver))]
        [IgnoreDriver(typeof(EdgeDriver))]
        [IgnoreDriver(typeof(InternetExplorerDriver))]
        [Priority(2)]
        [Test]
        public void ReportsShouldNotShowParticipantNames_TC29273()
        {
            // TODO change values in DB or change settings on prod

            // All Awards - Expense Accrual - By Susidiary
            var launch = ReportsManager.Load(ReportsEnum.AllAwardsExpenseAccrualbySubsidiary);
            launch.SelectReportType(ReportResponseFormat.Csv);
            var file = ReportLaunchActions.RunStandardExpectingDownload();
            var report = DiabloHelper.CsvToDataTable(file);

            for (int i = 0; i < report.Rows.Count; i++)
            {
                Assert.AreEqual("----------", report.Rows[i]["EQHNAME"]);
            }
        }
    }
}