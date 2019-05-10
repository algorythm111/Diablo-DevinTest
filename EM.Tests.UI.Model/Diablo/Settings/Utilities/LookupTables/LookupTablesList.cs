using EM.Entities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using EM.Tests.Core.Enums;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.LookupTables
{
    public class LookupTablesList : BaseEmPage<LookupTablesList>
    {
        const string PATH = "/em/Settings/Utilities/Index";
        const string FRAGMENT = "/LookupTables";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "div.master-item")]
        IList<IWebElement> Categories;

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        IWebElement uiGridContainer;

#pragma warning restore 649
        #endregion

        ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public LookupTablesList(IWebDriver driver) : this(driver, null) { }

        public LookupTablesList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, uiGridContainer);
        }

        public enum GridColumns
        {
            [Description("LOOKUP VALUE")]
            LookupValue,
            [Description("LOOKUP DESCRIPTION")]
            LookupDescription,
            [Description("PARENT LOOKUP VALUE")]
            ParentLookupValue,
            [Description("PARENT LOOKUP DESCRIPTION")]
            ParentLookupDescription
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (!driver.CurrentPathEqualsTo(PATH))
            {
                UnableToLoadMessage = "[LookupTablesList] Invalid path";
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[LookupTablesList] Invalid fragment";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[LookupTablesList] Spinner is displayed";
                return false;
            }

            if (!Categories.Any())
            {
                UnableToLoadMessage = "[LookupTablesList] No Categories";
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

        public LookupTablesList SelectCategory(string category)
        {
            var xpath = $"//div[contains(@class, 'master-item') and normalize-space(text())='{category}']";
            var elements = driver.FindElements(By.XPath(xpath));
            if (elements.Count != 1)
            {
                throw new InvalidOperationException("No such category: " + category);
            }

            elements.Single().ScrollIntoView(false).Click();
            return new LookupTablesList(driver).Load();
        }

        public LookupTablesList SelectCategory(LookupCategories category)
        {
            return SelectCategory(category.GetDescription());
        }

        public LookupTablesList SelectCategory(LookupCategory category)
        {
            return SelectCategory(((LookupCategories)((int)category)).GetDescription());
        }

        public LookupTablesList FilterGrid(GridColumns column, string value)
        {
            Grid.FilterBy(column.GetDescription(), value);
            driver.WaitForDiabloSpinner();
            return this;
        }

        public LookupDetails OpenFirst(int index = 0)
        {
            Grid.ClickRow(index);
            return new LookupDetails(driver).Load();
        }
    }
}
