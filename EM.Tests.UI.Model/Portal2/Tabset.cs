using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Portal2
{
    public class Tabset : BaseComponent
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "li.nav-item")]
        private IList<IWebElement> tabs;

#pragma warning restore 649
        #endregion

        private readonly IWebDriver driver;

        public Tabset(IWebElement element, IWebDriver driver)
            : base(element)
        {
            this.driver = driver;
        }

        public IList<Tab> Tabs => tabs.Select(e => new Tab(e)).ToList();

        public class Tab : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "a")]
            private IWebElement a;

#pragma warning restore 649
            #endregion

            private IWebElement element;

            public Tab(IWebElement element) : base(element)
            {
                this.element = element;
            }

            public bool IsActive => element.ClassContains("active");
            public string Text => a.Value();

            public void Activate()
            {
                a.Click();
            }
        }
    }
}
