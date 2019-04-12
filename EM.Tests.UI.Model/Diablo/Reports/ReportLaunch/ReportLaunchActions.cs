using EM.BusinessLogic.Reports.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    public class ReportLaunchActions : ActionsMenu<ReportLaunchActions>
    {
        public ReportLaunchActions(IWebDriver driver)
            : base(driver)
        {
        }

        public ReportsLauncher RunStandard()
        {
            return ReportsLauncher.Launch(driver,
                () => ClickOnAction(ActionOptions.RunStandart));
        }

        public DsvReport RunStandard(ReportResponseFormat reportResponseFormat)
        {
            return new DsvReport(RunStandardExpectingDownload(), reportResponseFormat);
        }

        public string RunStandardExpectingDownload()
        {
            return WebDriverDownloader.GetInstance(driver).InvokeDownload(() => ClickOnAction(ActionOptions.RunStandart));
        }

        public ReportsLoader RunInteractive()
        {
            return ReportsLoader.Launch(driver,
                () => ClickOnAction(ActionOptions.RunInteractive));
        }

        public ReportRunHandsFreeModal RunHandsFree()
        {
            ClickOnAction(ActionOptions.RunHandsFree);
            return new ReportRunHandsFreeModal(driver).Load();
        }

        [Obsolete]
        public void RunStandartWithoutPopupInvocation()
        {
            ClickOnAction(ActionOptions.RunStandart);
        }
    }
}
