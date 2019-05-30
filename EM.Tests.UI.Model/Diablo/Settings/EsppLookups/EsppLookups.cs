using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.EsppLookups
{
    public class EsppLookups : BaseEmPage<EsppLookups>
    {
        private const string PATH = "/em/Settings/EsppLookups/Index";

        public static class Column
        {
            public static readonly string LookupValue = "LOOKUP VALUE";
            public static readonly string LookupDescription = "LOOKUP DESCRIPTION";
            public static readonly string ParentLookupValue = "PARENT LOOKUP VALUE";
            public static readonly string ParentLookupDescription = "PARENT LOOKUP DESCRIPTION";
        }

        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.CssSelector, Using = "div.master-item")]
        private IList<IWebElement> Categories;

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement uiGridContainer;

#pragma warning restore 649, 169
        #endregion

        private ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public EsppLookupsActions Actions { get; }

        public EsppLookups(IWebDriver driver) : this(driver, null) { }

        public EsppLookups(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, uiGridContainer);
            Actions = new EsppLookupsActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            EnsureSpinnerInactive();
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH);
            }
        }

        public EsppLookups SelectCategory(string category)
        {
            var xpath = $"//div[contains(@class, 'master-item') and normalize-space(text())='{category}']";
            var elements = driver.FindElements(By.XPath(xpath));
            if (elements.Count != 1)
            {
                throw new InvalidOperationException("No such category: " + category);
            }

            elements.Single().ScrollIntoView(false).Click();
            return new EsppLookups(driver).Load();
        }

        public EsppLookups SelectCategory(EsppLookupCategory category)
        {
            return SelectCategory(category.GetDescription());
        }

        public EsppLookupDetails Open(int index)
        {
            Grid.ClickRow(index);
            return new EsppLookupDetails(driver).Load();
        }
    }
}
