using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    public class ReportsList : BaseEmPage<ReportsList>
    {
        private const string PATH = "/em/Reports/Index";

        public enum Column
        {
            [Description("AUDIENCE")]
            Audience,

            [Description("CATEGORY")]
            Category,

            [Description("FAVORITE")]
            Favorite,

            [Description("FREQUENCY")]
            Frequency,

            [Description("QUICK LOOK")]
            QuickLook,

            [Description("REPORT TITLE")]
            ReportTitle,

            [Description("SUBCATEGORY")]
            Subcategory
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public ReportsList(IWebDriver driver)
            : this(driver, null) { }

        public ReportsList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ReportsList] Spinner is displayed";
                return false;
            }

            /*
            if (Grid.Count < 1)
            {
                UnableToLoadMessage = "[ReportsList] Grid.Count < 1";
                return false;
            }*/

            // Dismiss the "Interactive Reporting Down" modal dialog.
            //driver.DismissPendoMessages();

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH);
            }
            Grid.Load();
        }

        protected IReadOnlyList<IWebElement> GetRowElements(int index) => driver.FindElements(By.CssSelector(".ui-grid-render-container-body .ui-grid-row .ui-grid-cell"));

        private void FilterAndClick(string title)
        {
            log.Debug($"ReportsPage.FilterAndClick(${title})");
            Grid.FilterReset(Column.ReportTitle.GetDescription(), title);
            Grid.ClickRow(0);
        }

        /// <summary>
        /// Filter and open report
        /// </summary>
        /// <param name="reportTitle"></param>
        /// <returns></returns>
        public ReportLaunchPage Open(string reportTitle)
        {
            FilterAndClick(reportTitle);
            return new ReportLaunchPage(driver).Load();
        }

        /// <summary>
        /// Filter and open form
        /// </summary>
        /// <param name="formTitle"></param>
        /// <returns></returns>
        public ReportLaunchForm OpenForm(string formTitle)
        {
            FilterAndClick(formTitle);
            return new ReportLaunchForm(driver).Load();
        }

        public ReportLaunchPage OpenFirst()
        {
            Grid.ClickRow(0);
            return new ReportLaunchPage(driver).Load();
        }

        public ReportsList FilterByTitle(string value)
        {
            Grid.FilterReset(Column.ReportTitle.GetDescription(), value);
            return this;
        }
    }
}
