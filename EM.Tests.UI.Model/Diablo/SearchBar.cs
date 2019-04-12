using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo
{
    public class SearchBar : BaseComponent
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.searchText']")]
        private IWebElement searchText;

        [FindsBy(How = How.CssSelector, Using = "[ng-if='!ctrl.searchText']")]
        private IWebElement searchIcon;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.clearSearchText()']")]
        private IWebElement clearSearchText;

        [FindsBy(How = How.CssSelector, Using = "[ng-repeat='match in matches track by $index']")]
        private IList<IWebElement> matches;

#pragma warning restore 649
        #endregion

        private readonly IWebDriver driver;

        public SearchBar(IWebDriver driver)
            : base(driver)
        {
            this.driver = driver;
        }

        public string SearchText => searchText.Value();

        public bool Active => clearSearchText.ClassContains("-active");

        private IReadOnlyList<TypeaheadItem> TypeaheadItems => matches.Select(e => new TypeaheadItem(e)).ToList().AsReadOnly();

        private void EnterSearch(string value)
        {
            searchText.Set(value);
            System.Threading.Thread.Sleep(1000);
        }

        public IReadOnlyList<TypeaheadItem> Search(string value)
        {
            EnterSearch(value);

            new WebDriverWait(driver, TimeSpan.FromSeconds(5))
            {
                Message = "!searchIcon.IsDisplayed()"
            }.Until(d => !searchIcon.IsDisplayed());

            new WebDriverWait(driver, TimeSpan.FromSeconds(15))
            {
                Message = "!Active"
            }.Until(d => !Active);

            return TypeaheadItems;
        }

        public class TypeaheadItem : BaseComponent
        {
            private readonly IWebElement element;

            public TypeaheadItem(IWebElement element)
                : base(element)
            {
                this.element = element;
            }

            public string Text => element.Value();

            public bool Active => element.ClassContains("active");

            public T Select<T>() where T : LoadableComponent<T>
            {
                element.Click();
                var page = (T)Activator.CreateInstance(typeof(T), element.GetDriver());
                return page.Load();
            }
        }
    }
}
