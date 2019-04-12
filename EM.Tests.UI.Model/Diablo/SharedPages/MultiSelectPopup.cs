using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Internal;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    public class MultiSelectPopup : LoadableComponent<MultiSelectPopup>, IWrapsElement
    {
        #region
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "ul.dropdown-menu.multi-select-popup")]
        private IWebElement dropdownMenu;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='toggleSelect()']")]
        private IWebElement button;

        [FindsBy(How = How.TagName, Using = "input")]
        private IWebElement input;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='clearFilter()']")]
        private IWebElement clearFilter;

        [FindsBy(How = How.CssSelector, Using = "[ng-repeat='i in items | filter:searchText']")]
        private IList<IWebElement> options;

        [FindsBy(How = How.XPath, Using = ".//*[contains(@ng-repeat, 'filter:searchText') and .//*[contains(@class, 'glyphicon-ok')]]/a/span")]
        private IList<IWebElement> selectedOptions;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='uncheckAll()']")]
        private IWebElement uncheckAll;

#pragma warning restore 649
        #endregion

        private readonly IWebElement container;

        public bool IsPopupLoaded { get { return IsLoaded; } }

        public MultiSelectPopup(IWebElement container)
        {
#pragma warning disable CS0618 // Type or member is obsolete
            PageFactory.InitElements(container, this);
#pragma warning restore CS0618 // Type or member is obsolete
            this.container = container;
        }

        protected override void ExecuteLoad()
        {
            container.ScrollIntoView(false);
            container.Click();
        }

        protected override bool EvaluateLoadedStatus()
        {
            //if (!clearFilter.IsDisplayed())
            //{
            //    UnableToLoadMessage = "[MultiSelectPopup] clearFilter is not displayed";
            //    return false;
            //}

            //if (!uncheckAll.IsDisplayed())
            //{
            //    UnableToLoadMessage = "[MultiSelectPopup] uncheckAll is not displayed";
            //    return false;
            //}

            if (!dropdownMenu.IsDisplayed())
            {
                UnableToLoadMessage = "[MultiSelectPopup] dropdownMenu is not displayed";
                return false;
            }

            return true;
        }

        public string Text
        {
            get { return button.Value(); }
        }

        public IWebElement WrappedElement
        {
            get { return container; }
        }

        public IReadOnlyList<string> Options => options.Select(e => e.Text).ToList().AsReadOnly();

        public IReadOnlyList<string> SelectedOptions => selectedOptions.Select(e => e.GetNodeText()).ToList().AsReadOnly();

        /// <summary>
        /// Click on options by its text
        /// </summary>
        /// <param name="option"></param>
        /// <returns></returns>
        public MultiSelectPopup ClickOptionByText(string option)
        {
            var xpath = $"//*[contains(@ng-repeat, 'filter:searchText')]//span[normalize-space()='{option}']";

            try
            {
                container.FindElement(By.XPath(xpath)).ClickOnceReady();
            }
            catch (WebDriverException e)
            {
                throw new InvalidOperationException("No such option", e);
            }
            return this;
        }

        /// <summary>
        /// Options state: check/unchecked
        /// </summary>
        /// <param name="option"></param>
        /// <returns></returns>
        public bool IsSelectedByText(string option)
        {
            var xpath = $"//*[contains(@ng-repeat, 'filter:searchText') and .//span[normalize-space()='{option}']]//i";
            return container.FindElement(By.XPath(xpath)).GetAttribute("class").Contains("glyphicon-ok");
        }

        public bool IsOptionVisibleByText(string option)
        {
            var xpath = $"//*[contains(@ng-repeat, 'filter:searchText') and .//span[normalize-space()='{option}']]";
            return container.FindElements(By.XPath(xpath)).Count > 0;
        }

        private void SetStateByText(bool selected, params string[] options)
        {
            foreach (var option in options)
            {
                if (IsSelectedByText(option) != selected)
                {
                    ClickOptionByText(option);
                }
            }
        }

        /// <summary>
        /// Select given options by text
        /// </summary>
        /// <param name="options"></param>
        /// <returns></returns>
        public MultiSelectPopup SelectByText(params string[] options)
        {
            SetStateByText(true, options);
            return this;
        }
        /// <summary>
        /// Deselect given options by text
        /// </summary>
        /// <param name="options"></param>
        /// <returns></returns>
        public MultiSelectPopup DeselectByText(params string[] options)
        {
            SetStateByText(false, options);
            return this;
        }

        public MultiSelectPopup Filter(string text)
        {
            input.Set(text);
            return this;
        }

        public MultiSelectPopup ClearFilter()
        {
            clearFilter.Click();
            return this;
        }

        public MultiSelectPopup UncheckAll()
        {
            uncheckAll.Click();
            return this;
        }
    }
}
