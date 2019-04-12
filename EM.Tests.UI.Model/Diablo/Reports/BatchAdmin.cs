using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Reports
{
    public class BatchList : BaseEmPage<BatchList>
    {
        const string PATH = "/em/Reports/Batch/Index";
        const string FRAGMENT = "/Admin";

        public class Column
        {
            public static readonly string BatchName = "BATCH NAME";
        }

#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        IWebElement gridContainer;

#pragma warning restore 649

        readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public BatchList(IWebDriver driver) : this(driver, null) { }

        public BatchList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(15))
        {
            this.parentPage = parentPage;
            this.Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);

            /*
            if (!driver.CurrentPathEqualsTo(PATH))
            {
                UnableToLoadMessage = "[BatchList] Invalid path";
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[BatchList] Invalid fragment";
                return false;
            }
            */

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[BatchList] Spinner is displayed";
                return false;
            }

            // Dismiss the "Interactive Reporting Down" modal dialog.
            //driver.DismissPendoMessages();

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
            Grid.Load();
        }

        public BatchList FilterByBatchName(string value)
        {
            Grid.FilterReset(Column.BatchName, value);
            return this;
        }

    }
}
