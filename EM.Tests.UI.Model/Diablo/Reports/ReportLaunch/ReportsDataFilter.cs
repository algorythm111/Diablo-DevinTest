using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    public class ReportsDataFilter : Modal<ReportsDataFilter>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.searchText']")]
        IWebElement searchText;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.searchItems()']")]
        IWebElement searchButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='colFilter.term']")]
        IWebElement searchFilter;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.okay()']")]
        IWebElement okButton;

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        public UiGrid Grid { get; }

        public ReportsDataFilter(IWebDriver driver)
            : base(driver)
        {
            Grid = new UiGrid(driver, gridContainer);
        }

        protected override void ExecuteLoad()
        {
            //
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(searchText);
            this.ElementDisplayed(searchButton);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ReportsDataFilter] spinner is displayed";
                return false;
            }
            // true when modal and grid is visible, false otherwice
            return base.EvaluateLoadedStatus();
        }

        public ReportsDataFilter EnterSearchText(string value)
        {
            searchText.Set(value);
            return this;
        }

        public ReportsDataFilter Search()
        {
            searchButton.Click();
            return new ReportsDataFilter(driver).Load();
        }

        public ReportsDataFilter Search(string value)
        {
            EnterSearchText(value);
            return Search();
        }

        public ReportLaunchPage Ok()
        {
            okButton.Click();
            WaitForClose();
            return new ReportLaunchPage(driver).Load();
        }

        public ReportsDataFilter AddItems(IEnumerable<string> values)
        {
            foreach (var value in values)
            {
                Search(value);
                if (Grid.SelectAllWhereEquals(0, value) <= 0)
                {
                    throw new EntityNotFoundException($"Entity Not Found: {value}");
                }
            }
            return this;
        }

        public ReportLaunchPage AddItem(string value)
        {
            Search(value);
            Grid.SelectAllWhereEquals(0, value);
            okButton.Click();
            WaitForClose();
            return new ReportLaunchPage(driver).Load();
        }

        public ReportLaunchPage FilterByCriteria(string searchCriteria)
        {
            EnterSearchText(searchCriteria);
            searchButton.Click();
            searchFilter.Set(searchCriteria);

            new WebDriverWait(driver, TimeSpan.FromSeconds(30))
                .Until(d => Grid.Count > 0);

            Grid.SelectRow(0);
            okButton.Click();
            WaitForClose();
            return new ReportLaunchPage(driver).Load();
        }
    }
}
