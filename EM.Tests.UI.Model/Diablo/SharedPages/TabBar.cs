using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    public abstract class TabBar : BaseComponent
    {
        protected readonly IWebDriver driver;

        private static readonly By tabLocator = By.CssSelector("[role='tablist'] > li > a");
        private static readonly By activeTabLocator = By.XPath("//*[@role='tablist']//*[contains(@class, 'tab-title-active')]"); // TODO use CssSelector

        private static By GetTabLocatorByTabText(string text) => By.XPath($"//*[contains(@class, 'nav-tabs-title')]//a[normalize-space()='{text}']");
        private static By GetTabLocatorByUiSerf(string uisref) => By.XPath($"//*[contains(@class, 'nav-tabs-title')]//a[@ui-sref='{uisref}']");

        protected TabBar(IWebDriver driver) 
            : base(driver)
        {
            this.driver = driver;
        }

        /// <summary>
        /// Active tab text
        /// </summary>
        public string Active => driver.FindElement(activeTabLocator).Value();

        public IReadOnlyList<string> Tabs => driver.FindElements(tabLocator).Select(e => e.Value()).ToList().AsReadOnly();

        /// <summary>
        /// Click on tab by its text
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        protected void ClickTabByText(string text)
        {
            var element = GetTabElement(text);

            if (element == null)
            {
                throw new InvalidOperationException("No such tab: " + text);
            }

            element.ClickOnceReady(); // TODO use .Click() ?
        }

        protected bool IsTabDisplayed(string text)
        {
            var element = GetTabElement(text);
            return element != null && element.IsDisplayed();
        }

        /// <summary>
        /// Returns the value represeting wether the tab is displayed or not
        /// </summary>
        /// <param name="uisref">The ui-sref attribute</param>
        /// <returns></returns>
        protected bool IsDisplayedByUiSref(string uisref)
        {
            var element = driver.FindElements(GetTabLocatorByUiSerf(uisref)).FirstOrDefault();
            return element != null && element.Displayed;
        }

        private IWebElement GetTabElement(string text)
        {
            return driver.FindElements(GetTabLocatorByTabText(text)).FirstOrDefault();
        }
    }
}
