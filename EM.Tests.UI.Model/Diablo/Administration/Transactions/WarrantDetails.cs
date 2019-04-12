using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Text.RegularExpressions;
using EM.Utilities.Extensions;
using EM.BusinessLogic.Transactions.Enums;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class WarrantDetails : BaseEmPage<WarrantDetails>
    {
        readonly string PATH = "/em/Administration/Transactions/Index";
        readonly string FRAGMENT_START = "/Transactions/Warrants/";
        readonly string FRAGMENT_END = "/Details";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ui-sref='Transactions.Warrants.List']")]
        IWebElement warrants;

        [FindsBy(How = How.Id)]
        IWebElement security;

        [FindsBy(How = How.Id)]
        IWebElement warrantNumber;

        [FindsBy(How = How.Id)]
        IWebElement warrantStatus;

        [FindsBy(How = How.Id)]
        IWebElement numberOfShares;

        [FindsBy(How = How.Id)]
        IWebElement certificateNumber;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;
        readonly string id;

        readonly string fragment;

        public WarrantDetailsActions Actions { get; private set; }

        public WarrantDetails(IWebDriver driver)
                : this(driver, null, null) { }

        public WarrantDetails(IWebDriver driver, ILoadableComponent parentPage, string id)
                : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            this.id = id;

            if (id != null) fragment = FRAGMENT_START + id + FRAGMENT_END;

            Actions = new WarrantDetailsActions(driver);
        }

        public WarrantDetails(IWebDriver driver, ILoadableComponent parentPage, int id)
            : this(driver, parentPage, id.ToString())
        {
        }


        protected override bool EvaluateLoadedStatus()
        {
            if (!driver.CurrentPathEqualsTo(PATH))
            {
                UnableToLoadMessage = "[WarrantDetails] Invalid path";
                return false;
            }

            if (!driver.CurrentFragmentContains(FRAGMENT_START) || !driver.CurrentFragmentContains(FRAGMENT_END))
            {
                UnableToLoadMessage = "[WarrantDetails] Invalid fragment";
                return false;
            }

            if (id != null && !IdAsString.Equals(id))
            {
                UnableToLoadMessage = "[WarrantDetails] Invalid UrlId";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[WarrantDetails] Spinner is displayed";
                return false;
            }

            if (!warrantNumber.IsDisplayed())
            {
                UnableToLoadMessage = "[WarrantDetails] certificateNumber is not displayed";
                return false;
            }

            if (!UnderlyingSecurities.Any())
            {
                UnableToLoadMessage = "[WarrantDetails] !UnderlyingSecurities.Any()";
                return false;
            }

            if (string.IsNullOrEmpty(WarrantNumber))
            {
                UnableToLoadMessage = "[WarrantDetails] string.IsNullOrEmpty(WarrantNumber)";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && fragment != null)
            {
                parentPage.Load();
                driver.Open(PATH, fragment);
            }
        }

        public string WarrantNumber => warrantNumber.Value();
        public string WarrantStatus => warrantStatus.Value();
        public WarrantStatus WarrantStatusAsEnum => WarrantStatus.GetValueFromDescription<WarrantStatus>();
        public string NumberOfShares => numberOfShares.Value();
        public decimal NumberOfSharesAsDecimal => decimal.Parse(NumberOfShares);
        public string CertificateNumber => certificateNumber.Value();

        public IReadOnlyList<string> UnderlyingSecurities => security.Values();

        public WarrantDetails EnterNumberOfShares(decimal shares)
        {
            numberOfShares.Set(shares.ToString());
            return this;
        }

        public Warrants ToWarrants()
        {
            warrants.Click();
            return new Warrants(driver).Load();
        }
    }
}
