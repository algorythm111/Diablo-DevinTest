using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Legacy
{
    public class LegacyReportBuilder : BaseEmPage<LegacyReportBuilder>
    {
        private const string PATH = "/sys/reports/ems_report_builder.aspx";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement btnCreateFromStdReport;

        [FindsBy(How = How.Id)]
        private IWebElement btnCreateFromExistingUserReport;

        [FindsBy(How = How.Id)]
        private IWebElement btnEditExistingUserReport;

        [FindsBy(How = How.Id)]
        private IWebElement btnCreateFromDataSource;

        [FindsBy(How = How.Id)]
        private IWebElement btnNextStep;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public LegacyReportBuilder(IWebDriver driver)
            : this(driver, null)
        { }


        public LegacyReportBuilder(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(btnCreateFromStdReport);
            this.ElementDisplayed(btnCreateFromExistingUserReport);
            this.ElementDisplayed(btnEditExistingUserReport);
            this.ElementDisplayed(btnCreateFromDataSource);
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
            }
        }

        public LegacyReportBuilder CreateFromStandardReport()
        {
            btnCreateFromStdReport.Click();
            return new LegacyReportBuilder(driver).Load();
        }

        public LegacyReportBuilder NextStep()
        {
            btnNextStep.Click();
            return new LegacyReportBuilder(driver).Load();
        }
    }
}
