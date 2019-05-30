using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.Entities.Helpers;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Portal;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Portal2
{
    public class Portal2Wizard : Portal2BasePage<Portal2Wizard>
    {
        private static readonly string FRAGMENT_START = "/grants/wizard/";

        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.TagName, Using = "app-public-exercise-wizard")]
        private IWebElement appElement;

        [FindsBy(How = How.CssSelector, Using = "app-public-exercise-wizard tbody tr td:nth-child(1)")]
        private IWebElement grantNumber;

        [FindsBy(How = How.CssSelector, Using = "app-public-exercise-wizard tbody tr td:nth-child(2)")]
        private IWebElement grantType;

        [FindsBy(How = How.CssSelector, Using = "app-public-exercise-wizard tbody tr td:nth-child(3)")]
        private IWebElement grantDate;

        [FindsBy(How = How.CssSelector, Using = "app-public-exercise-wizard tbody tr td:nth-child(4)")]
        private IWebElement grantPrice;

        [FindsBy(How = How.CssSelector, Using = "app-public-exercise-wizard tbody tr td:nth-child(5)")]
        private IWebElement exerciseableShares;

        [FindsBy(How = How.CssSelector, Using = "app-public-exercise-wizard tbody tr td:nth-child(6)")]
        [FindsBy(How = How.CssSelector, Using = "app-public-exercise-form > div > p > span:nth-child(2)")]
        private IWebElement exerciseDate;


        [FindsBy(How = How.Id, Using = "shares-to-exercise")]
        private IWebElement sharesToExercise;

        [FindsBy(How = How.Id, Using = "num-shares-messages")]
        private IWebElement numSharesMessages;

        [FindsBy(How = How.CssSelector, Using = "#num-shares-messages .alert-danger")]
        private IWebElement numSharesMessagesDanger;

        [FindsBy(How = How.Id, Using = "btn-exercise-all")]
        private IWebElement btnExerciseAll;

        [FindsBy(How = How.Id, Using = "share-election-cashless")]
        private IWebElement shareElectionCashless;

        [FindsBy(How = How.Id, Using = "share-election-other")]
        private IWebElement shareElectionOther;

        [FindsBy(How = How.Id, Using = "withhold-taxes")]
        private IWebElement withholdTaxes;

        [FindsBy(How = How.CssSelector, Using = "[formcontrolname='salePrice']")]
        private IWebElement salePrice;


        [FindsBy(How = How.Id, Using = "gpm-select")]
        private IWebElement gpmSelect;

        [FindsBy(How = How.Id, Using = "tpm-select")]
        private IWebElement tpmSelect;

        [FindsBy(How = How.Id, Using = "fmv-share-payment")]
        private IWebElement tpmfmvSharePayment;

        [FindsBy(How = How.Id, Using = "share-payment-sell-remaining")]
        private IWebElement sharePaymentSellRemaining;

        [FindsBy(How = How.Id, Using = "share-swap-attest")]
        private IWebElement shareSwapAttest;

        [FindsBy(How = How.Id, Using = "share-swap-surrender")]
        private IWebElement shareSwapSurrender;

        [FindsBy(How = How.Id, Using = "share-swap-surrender-number")]
        private IWebElement shareSwapSurrenderNumber;


        // buttons

        [FindsBy(How = How.Id, Using = "public-wizard-form-backbtn")]
        private IWebElement backbtn;

        [FindsBy(How = How.CssSelector, Using = "[aria-label='Exercise Option Wizard Actions'] .btn-secondary")]
        private IWebElement resetbtn;

        [FindsBy(How = How.CssSelector, Using = "[aria-label='Exercise Option Wizard Actions'] .btn-primary")]
        private IWebElement submitbtn;

#pragma warning restore 649, 169
        #endregion

        private readonly ILoadableComponent parentPage;

        public Portal2Wizard(IWebDriver driver) : this(driver, null) { }

        public Portal2Wizard(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            FragmentContains(FRAGMENT_START);
            ElementDisplayed(appElement);

            return true;
        }

        protected override void ExecuteLoad()
        {
            // no-op
        }

        public string GrantNumber => grantNumber.Value();
        public string GrantType => grantType.Value();
        public string GrantDateAsString => grantDate.Value();
        public string GrantPriceAsString => grantPrice.Value();
        public string ExerciseableSharesAsString => exerciseableShares.Value();
        public string ExerciseDateAsString => exerciseDate.Value();

        public AwardType AwardType => new AwardEnumTranslator().TranslateAwardType(GrantType);

        public decimal GrantPrice => decimal.Parse(GrantPriceAsString, NumberStyles.Currency);
        public decimal ExerciseableShares => decimal.Parse(ExerciseableSharesAsString);
        public DateTime GrantDate => DateTime.Parse(GrantDateAsString);
        public DateTime ExerciseDate => DateTime.Parse(ExerciseDateAsString);

        public string SharesToExerciseAsString => sharesToExercise.Value();
        public decimal SharesToExercise => decimal.Parse(SharesToExerciseAsString);
        public bool SharesToExerciseMessageDisplayed => numSharesMessagesDanger.IsDisplayed();
        public string ExerciseAllText => btnExerciseAll.Value();
        public decimal ExerciseAllShares => decimal.Parse(Regex.Replace(ExerciseAllText, @"[^\d]", ""));

        public string SharesToExerciseMessage => numSharesMessages.Value();

        public bool SaveExerciseEnabled => submitbtn.IsEnabled();

        public Portal2Wizard EnterSharesToExercise(decimal value)
        {
            sharesToExercise.Set(value.ToString());
            return this.Load();
        }

        public Portal2Wizard ClickExerciseAll()
        {
            btnExerciseAll.Click();
            return this.Load();
        }

        public Portal2Wizard SelectCashless()
        {
            shareElectionCashless.Click();
            return this.Load();
        }

        public Portal2Wizard SelectShareElectionOther()
        {
            shareElectionOther.Click();
            return Load();
        }

        public Portal2Wizard SelectAwardPaymentMethod(AwardPaymentMethod awardPaymentMethod)
        {
            var code = new AwardEnumTranslator().TranslateAwardPaymentMethod(awardPaymentMethod);
            new SelectElement(gpmSelect).SelectByValue(code);
            return Load();
        }

        public Portal2Wizard SelectTaxPaymentMethod(TaxPaymentMethod taxPaymentMethod)
        {
            var code = new TaxEnumTranslator().TranslateTaxPaymentMethod(taxPaymentMethod);
            new SelectElement(tpmSelect).SelectByValue(code);
            return Load();
        }

        public Portal2Wizard EnterFmvSharePayment(decimal value)
        {
            tpmfmvSharePayment.Set(value.ToString());
            return Load();
        }


        public Portal2Wizard EnterSurrenderNumber(decimal value)
        {
            shareSwapSurrenderNumber.Set(value.ToString());
            return Load();
        }

        public Portal2Wizard EnterSalePrice(decimal value)
        {
            salePrice.Set(value.ToString());
            return Load();
        }

        public Portal2Wizard SelectSellRemaining()
        {
            if (!sharePaymentSellRemaining.Selected) sharePaymentSellRemaining.Click();
            return Load();
        }

        public Portal2Wizard SelectAttest()
        {
            shareSwapAttest.Click();
            return Load();
        }

        public Portal2Wizard SelectSurrender()
        {
            shareSwapSurrender.Click();
            return Load();
        }

        // buttons
        public void Cancel()
        {
            backbtn.Click();
            throw new NotImplementedException();
        }

        public Portal2Wizard Reset()
        {
            resetbtn.Click();
            return Load();
        }

        public ExerciseDetail SaveExercise()
        {
            if(!this.SaveExerciseEnabled)
            {
                throw new InvalidOperationException("Cannot click on Save Exercise button because it is disabled");
            }

            submitbtn.Click();
            return new ExerciseDetailFinalStepModal(driver).Load().Continue();
        }
    }
}