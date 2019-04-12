using EM.BusinessLogic.Reports.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Data;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    public class ReportsManager
    {
        private readonly IWebDriver driver;
        private readonly ILoadableComponent parentPage;

        public ReportsManager(IWebDriver driver, ILoadableComponent parentPage)
        {
            this.driver = driver;
            this.parentPage = parentPage;
        }

        public ReportLaunchPage Load(string reportCode)
        {
            return new ReportLaunchPage(driver, parentPage, reportCode).Reload();
        }

        public ReportLaunchPage Load(ReportsEnum reportEnum)
        {
            return Load(reportEnum.Code());
        }

        public ReportsLauncher RunStandard(ReportsEnum reportEnum)
        {
            Load(reportEnum);
            return new ReportLaunchActions(driver).RunStandard();
        }

        public DataTable RunCsv(ReportsEnum reportsEnum)
        {
            var launch = Load(reportsEnum);
            launch.SelectReportType(ReportResponseFormat.Csv);

            var file = new ReportLaunchActions(driver).RunStandardExpectingDownload();
            var report = DiabloHelper.CsvToDataTable(file);
            return report;
        }

        public DsvReport RunDsv(ReportsEnum reportsEnum, ReportResponseFormat reportResponseFormat)
        {
            var launch = Load(reportsEnum);
            launch.SelectReportType(reportResponseFormat);
            return new ReportLaunchActions(driver).RunStandard(reportResponseFormat);
        }

        public ReportsLoader RunInteractive(ReportsEnum reportEnum)
        {
            Load(reportEnum);
            return new ReportLaunchActions(driver).RunInteractive();
        }

        public ReportRunHandsFreeModal RunHandsFree(ReportsEnum reportEnum)
        {
            Load(reportEnum);
            return new ReportLaunchActions(driver).RunHandsFree();
        }

        public ReportLaunchPage RunHandsFree(ReportsEnum reportEnum, bool includeCsv, bool emailWhenComplete, string emailAddress)
        {
            var modal = RunHandsFree(reportEnum);
            return modal.Run(includeCsv, emailWhenComplete, emailAddress);
        }
    }
}
