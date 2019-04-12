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
    public class Portal2Account : Portal2BasePage<Portal2Account>
    {
        private static readonly string FRAGMENT = "/account";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.TagName, Using = "app-account")]
        private IWebElement appAccount;

        [FindsBy(How = How.CssSelector, Using = "app-account > div > div:nth-child(1) > div > div.card-body > div > p:nth-child(2) > strong")]
        private IWebElement employeeId;

        [FindsBy(How = How.CssSelector, Using = "app-account > div > div:nth-child(1) > div > div.card-body > div > p:nth-child(3) > strong")]
        private IWebElement name;

        [FindsBy(How = How.CssSelector, Using = "app-account > div > div:nth-child(1) > div > div.card-body > div > p:nth-child(4) > strong")]
        private IWebElement title;

        [FindsBy(How = How.CssSelector, Using = "app-account > div > div:nth-child(1) > div > div.card-body > div > p:nth-child(5) > strong")]
        private IWebElement taxId;

        [FindsBy(How = How.CssSelector, Using = "app-account > div > div:nth-child(1) > div > div.card-body > div > p:nth-child(6) > strong")]
        private IWebElement email;

        [FindsBy(How = How.CssSelector, Using = "app-account > div > div:nth-child(2) > div > div.card-body > div:nth-child(2) > div:nth-child(2) > strong")]
        private IWebElement homeAddress;

        [FindsBy(How = How.CssSelector, Using = "app-account > div > div:nth-child(2) > div > div.card-body > div:nth-child(2) > div:nth-child(3) > strong")]
        private IWebElement homeCityCodeZipCountry;

        [FindsBy(How = How.CssSelector, Using = "app-account > div > div:nth-child(2) > div > div.card-body > div:nth-child(3) > div:nth-child(2) > strong")]
        private IWebElement workAddress;

        [FindsBy(How = How.CssSelector, Using = "app-account > div > div:nth-child(2) > div > div.card-body > div:nth-child(3) > div:nth-child(3) > strong")]
        private IWebElement workCityCodeZipCountry;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public Portal2Account(IWebDriver driver) : this(driver, null) { }

        public Portal2Account(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(appAccount);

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

        public string EmployeeId => employeeId.Value();
        public string Name => name.Value();
        public string Title => title.Value();
        public string TaxId => taxId.Value();
        public string Email => email.Value();

        public string HomeAddress => homeAddress.Value();
        public string HomeCityCodeZipCountry => homeCityCodeZipCountry.Value();
        public string WorkAddress => workAddress.Value();
        public string WorkCityCodeZipCountry => workCityCodeZipCountry.Value();
    }
}