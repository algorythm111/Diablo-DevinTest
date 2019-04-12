using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    public abstract class ActionsMenu<T> : BasePage<T>
        where T : BasePage<T>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.XPath, Using = "//actions-dropdown[not(.//button[contains(@class,'disabled-btn')])]//*[contains(@class, 'actions-dropdown-menu')]")]
        private IWebElement actionsDropdownMenu;

        [FindsBy(How = How.XPath, Using = "//actions-dropdown[not(.//button[contains(@class,'disabled-btn')])]//button[@data-toggle='dropdown']")]
        private IWebElement actionsButton;

        [FindsBy(How = How.CssSelector, Using = ".actions-dropdown-menu li a")]
        private IList<IWebElement> items;

#pragma warning restore 649
        #endregion

        private By ActionsSubContainerBy => By.XPath("//actions-dropdown[not(.//button[contains(@class,'disabled-btn')])]//div[@ng-show='vm.actions.length != 1']");

        private IWebElement ActionsSubContainer
        {
            get { return driver.FindElement(ActionsSubContainerBy).WaitDisplayed(); }
        }

        private IWebElement ActiveMenuOption(string action) => ActionsSubContainer.FindElement(By.XPath($".//a[@ng-click='actionObj.action()' and normalize-space(text()) = '{action}']"));



        protected ActionsMenu(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(15))
        {
        }

        protected override void ExecuteLoad()
        {
            driver.ScrollToTop();
            actionsButton.ClickOnceReady();
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(actionsDropdownMenu);

            if (!ActionsSubContainer.GetAttribute("class").Contains("open"))
            {
                UnableToLoadMessage = "[ActionsMenu] Invalid class";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Click on defined ACTION into menu. Provide action name as it displayed in menu.
        /// </summary>
        /// <param name="action">Action name</param>
        protected void ClickOnAction(string action)
        {
            Load();
            var targetElement = ActiveMenuOption(action);
            targetElement.ClickOnceReady(); // TODO use Click() ?
        }

        public IReadOnlyList<string> Items => items.Select(i => i.Text).ToList().AsReadOnly();

        protected bool IsDisplayedByText(string text) =>
            Items.Contains(text, StringComparer.OrdinalIgnoreCase);

        protected bool IsEnabled(string text)
        {
            var attribute = GetElementByText(text).GetAttribute("ng-click");
            return attribute != null && attribute.Contains("actionObj.action()");
        }

        protected T LoadPage<T>() where T : LoadableComponent<T>
        {
            return ((T)Activator.CreateInstance(typeof(T), driver)).Load();
        }

        private IWebElement GetElementByText(string text)
        {
            return items.Single(e => e.Text == text);
        }
    }
}