using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EM.Tests.UI.Model.Portal2
{
    public class Portal2Espp : Portal2BasePage<Portal2Espp>
    {
        private static readonly string FRAGMENT = "/espp";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.TagName, Using = "app-espp")]
        private IWebElement appespp;

        [FindsBy(How = How.CssSelector, Using = "app-espp table tbody tr")]
        private IList<IWebElement> rows;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public Portal2Espp(IWebDriver driver) : this(driver, null) { }

        public Portal2Espp(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            ElementDisplayed(appespp);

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

        public IList<Row> Rows => rows.Select(e => new Row(e, driver)).ToList();

        public class Row : BaseComponent
        {

            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(1)")]
            private IWebElement offeringNumber;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(2)")]
            private IWebElement offeringPeriod;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(3)")]
            private IWebElement enrollmentPeriod;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(4)")]
            private IWebElement nextPurchaseDate;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(5)")]
            private IWebElement status;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(6)")]
            private IWebElement statusChangeDate;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(7)")]
            private IWebElement contributionElection;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(8)")]
            private IWebElement contributionBalanceDate;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(9) > a")]
            private IWebElement action;

#pragma warning restore 649
            #endregion

            private IWebDriver driver;

            public Row(IWebElement element, IWebDriver driver)
                : base(element)
            {
                this.driver = driver;
            }

            public string OfferingNumber => offeringNumber.Value();
            public string OfferingPeriod => offeringPeriod.Value();
            public string EnrollmentPeriod => enrollmentPeriod.Value();
            public string NextPurchaseDateAsString => nextPurchaseDate.Value();
            public string StatusAsString => status.Value();
            public ESPPEnrollmentStatus Status => StatusAsString.GetValueFromDescription<ESPPEnrollmentStatus>();
            public string StatusChangeDateAsString => statusChangeDate.Value();
            public string ContributionElectionAsString => contributionElection.Value();
            public string ContributionBalanceAsString => contributionBalanceDate.Value();

            public decimal ContributionElection => decimal.Parse(ContributionElectionAsString.Replace(CultureInfo.CurrentCulture.NumberFormat.PercentSymbol, ""));
            public decimal ContributionBalance => decimal.Parse(ContributionBalanceAsString, NumberStyles.Currency);

            public EsppEnrollModal ChangeWithdraw()
            {
                action.Click();
                return new EsppEnrollModal(driver).Load();
            }
        }
    }
}