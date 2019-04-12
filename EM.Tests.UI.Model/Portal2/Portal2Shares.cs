using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EM.Tests.UI.Model.Portal2
{
    public class Portal2Shares : Portal2BasePage<Portal2Shares>
    {
        private static readonly string FRAGMENT = "/shares";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "app-shares")]
        private IWebElement appshares;

        [FindsBy(How = How.CssSelector, Using = "table")]
        private IWebElement table;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public Portal2Shares(IWebDriver driver) : this(driver, null) { }

        public Portal2Shares(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            ElementDisplayed(appshares);

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                Open(FRAGMENT);
            }
        }

        public Table<Row> Table => new Table<Row>(table, driver);

        public class Row : BaseComponent
        {
            #region Elements
#pragma warning disable 649


            [FindsBy(How = How.CssSelector, Using = "td:nth-child(1)")]
            private IWebElement shares;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(2)")]
            private IWebElement @class;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(3)")]
            private IWebElement certificateNo;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(4)")]
            private IWebElement status;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(5)")]
            private IWebElement issuedOn;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(6)")]
            private IWebElement source;

            [FindsBy(How = How.CssSelector, Using = "a")]
            private IWebElement viewCertificate;

#pragma warning restore 649
            #endregion

            public Row(IWebElement container, IWebDriver driver)
                : base(container) { }

            public string SharesAsString => shares.Value();
            public string Class => @class.Value();
            public string CertificateNo => certificateNo.Value();
            public string Status => status.Value();
            public string IssuedOnAsString => issuedOn.Value();
            public string Source => source.Value();

            public decimal Shares => decimal.Parse(SharesAsString);
            public DateTime IssuedOn => DateTime.Parse(IssuedOnAsString);

            public void ViewCertificate()
            {
                viewCertificate.Click();
                //TODO
            }
        }
    }
}