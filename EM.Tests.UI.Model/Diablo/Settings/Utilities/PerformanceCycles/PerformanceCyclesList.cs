using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.PerformanceCycles
{
    public class PerformanceCyclesList : BaseEmPage<PerformanceCyclesList>
    {
        const string PATH = "/em/Settings/Utilities/Index";
        const string FRAGMENT = "/PerformanceCycles";

        public static class Column
        {
            public const string ScheduleNumber = "SCHEDULE NUMBER";
            public const string ScheduleName = "SCHEDULE NAME";
            public const string Type = "TYPE";
            public const string GrantDateUsedForCycleStartDate = "GRANT DATE USED FOR CYCLE START DATE";
            public const string CycleStartDate = "CYCLE START DATE";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "list-page[name='Performance Cycle Parameters']")]
        private IWebElement listPage;

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public PerformanceCyclesList(IWebDriver driver)
            : this(driver, null) { }

        public PerformanceCyclesList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementAttached(listPage);
            this.ElementDisplayed(gridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[PerformanceCyclesList] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        public PerformanceCyclesDetails FilterAndOpen(string columnName, string value)
        {
            Grid.FilterReset(columnName, new[] { value });
            Grid.ClickRowWhere(columnName, value);
            return new PerformanceCyclesDetails(driver).Load();
        }

        public PerformanceCyclesList FilterByName(string value)
        {
            Grid.FilterReset(Column.ScheduleName, value);
            return this;
        }

        public PerformanceCyclesList SelectByName(string value)
        {
            Grid.SelectWhere(value, Column.ScheduleName);
            return this;
        }


        public PerformanceCyclesDetails Open(string scheduleName)
        {
            Grid.FilterReset(Column.ScheduleName, new[] { scheduleName });
            Grid.ClickRowWhere(Column.ScheduleName, scheduleName);
            return new PerformanceCyclesDetails(driver).Load();
        }

        public PerformanceCyclesDetails ClickFirstRow()
        {
            Grid.ClickRow(0);
            driver.WaitForDiabloSpinner();
            return new PerformanceCyclesDetails(driver, null, null).Load();
        }
    }
}
