using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    public abstract class ActionsDropdown<T> : BaseEmPage<T>
        where T : BaseEmPage<T>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "div.dropdown")]
        private IWebElement divDropdown;

        [FindsBy(How = How.CssSelector, Using = "button[data-toggle='dropdown']")]
        private IWebElement actionsButton;

        [FindsBy(How = How.ClassName, Using = "actions-dropdown-menu")]
        private IWebElement actionsDropdownMenu;

        [FindsBy(How = How.CssSelector, Using = ".actions-dropdown-menu li a")]
        private IList<IWebElement> items;

#pragma warning restore 649
        #endregion

        private ISearchContext searchContext;

        protected ActionsDropdown(IWebDriver driver)
            : this(null, driver)
        {
        }

        protected ActionsDropdown(ISearchContext searchContext, IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(15))
        {
            if (searchContext == null && driver == null)
            {
                throw new ArgumentNullException();
            }

            this.searchContext = searchContext ?? driver;

#pragma warning disable CS0618 // Type or member is obsolete
            PageFactory.InitElements(this.searchContext, this);
#pragma warning restore CS0618 // Type or member is obsolete
        }

        protected override void ExecuteLoad()
        {
            driver.ScrollToTop();
            actionsButton.ClickOnceReady();
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(actionsDropdownMenu);

            if (!divDropdown.GetAttribute("class").Contains("open"))
            {
                UnableToLoadMessage = "[ActionsMenu] Invalid class";
                return false;
            }

            return true;
        }

        protected void ClickOnAction(string action)
        {
            var locator = By.XPath($".//a[@ng-click='actionObj.action()' and normalize-space(text()) = '{action}']");
            Load();
            searchContext.FindElement(locator).Click();
        }

        public IReadOnlyList<string> Items => items.Select(i => i.Text).ToList().AsReadOnly();

        protected bool IsDisplayedByText(string text) =>
            Items.Contains(text, StringComparer.OrdinalIgnoreCase);

        protected bool IsEnabled(string text)
        {
            var attribute = GetElementByText(text).GetAttribute("ng-click");
            return attribute != null && attribute.Contains("actionObj.action()");
        }

        private IWebElement GetElementByText(string text)
        {
            return items.Single(e => e.Text == text);
        }
    }
}