using EM.BusinessLogic.Accounting.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Globalization;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class AccountingSetup : BaseEmPage<AccountingSetup>
    {
        private const string PATH = "/em/Settings/Accounting/Index";
        private const string FRAGMENT = "/AccountingSetup";
        private readonly ILoadableComponent parentPage;

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveChanges()']")]
        private IWebElement saveChanges;

        [FindsBy(How = How.Id)]
        private IWebElement effectiveDate;

        [FindsBy(How = How.Id)]
        private IWebElement estimated;

        [FindsBy(How = How.Id)]
        private IWebElement actual;

        [FindsBy(How = How.Id)]
        private IWebElement MPA;

        [FindsBy(How = How.Id)]
        private IWebElement MRA;

        [FindsBy(How = How.Id)]
        private IWebElement PA;

        [FindsBy(How = How.Id)]
        private IWebElement Regular;

        [FindsBy(How = How.Id)]
        private IWebElement Alternative;

        [FindsBy(How = How.Id)]
        private IWebElement periodEndDate;

        [FindsBy(How = How.Id)]
        private IWebElement tansactionDate;

        [FindsBy(How = How.Id)]
        private IWebElement defaultEffectiveTaxRate;

        [FindsBy(How = How.Id)]
        private IWebElement useSalePriceOnProxyExerciseReporting;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='accountingSetupForm'] #asuAdoptionDate")]
        private IWebElement asuAdoptionDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='accountingSetupForm'] #intrinsicValueForAwardValuation")]
        private IWebElement intrinsicValueForAwardValuation;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='accountingSetupForm'] #asu201807Date")]
        private IWebElement asu201807Date;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='accountingSetupForm']")]
        private IWebElement formaccountingSetupForm;

#pragma warning restore 649
        #endregion

        public AccountingSetup(IWebDriver driver)
            : this(driver, null) { }

        public AccountingSetup(IWebDriver driver, ILoadableComponent parentPage) :
            base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(effectiveDate);

            //if (string.IsNullOrWhiteSpace(EffectiveDate))
            //{
            //    UnableToLoadMessage = "[AccountingSetup] string.IsNullOrWhiteSpace(EffectiveDate)";
            //    return false;
            //}

            EnsureSpinnerInactive();
            driver.WaitForPendingRequestsAndDigestCycle();
            return true;
        }

        public string EffectiveDate => effectiveDate.Value();

        public decimal DefaultEffectiveTaxRate => decimal.Parse(defaultEffectiveTaxRate.Value(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands);

        private void ClickSaveChanges()
        {
            saveChanges.ScrollToCenter();
            saveChanges.Click();
        }

        public AccountingSetup SaveChanges()
        {
            ClickSaveChanges();
            new Alert(driver).ExpectingSuccess().Load();
            return new AccountingSetup(driver).Load();
        }

        public AccountingSetup EnterEffectiveDate(string value)
        {
            effectiveDate.Set(value);
            return this;
        }

        public AccountingSetup EnterEffectiveDate(DateTime value)
        {
            return EnterEffectiveDate(DiabloHelper.Date(value));
        }

        public AccountingSetup SelectPre123Rmethod(Pre123RForfeitureMethod value)
        {
            switch (value)
            {
                case Pre123RForfeitureMethod.Actual:
                    estimated.Click();
                    break;
                case Pre123RForfeitureMethod.Estimated:
                    actual.Click();
                    break;
            }
            return this;
        }

        public AccountingSetup SelectTransitionMethod(TransitionMethod value)
        {
            switch (value)
            {
                case TransitionMethod.ModifiedProspectiveApplication:
                    MPA.Click();
                    break;
                case TransitionMethod.ModifiedRetrospectiveApplication:
                    MRA.Click();
                    break;
                case TransitionMethod.ProspectiveApplication:
                    PA.Click();
                    break;
            }
            return this;
        }

        public AccountingSetup SelectAPICPoolCalculationMethod(APICPoolCalculationMethod value)
        {
            switch (value)
            {
                case APICPoolCalculationMethod.Regular:
                    Regular.Click();
                    break;
                case APICPoolCalculationMethod.Alternative:
                    Alternative.Click();
                    break;
            }
            return this;
        }

        public AccountingSetup SelectDTAReversalCalculation(DTAReversalCalculation value)
        {
            switch (value)
            {
                case DTAReversalCalculation.TaxRateAsOfPeriodEndDate:
                    periodEndDate.Click();
                    break;
                case DTAReversalCalculation.TaxRateAsOfTransactionDate:
                    tansactionDate.Click();
                    break;
            }
            return this;
        }

        public AccountingSetup EnterDefaultEffectiveTaxRate(decimal value)
        {
            defaultEffectiveTaxRate.Set(value.ToString());
            return this;
        }

        public CheckboxElement UseSalePriceOnProxyExerciseReporting => new CheckboxElement(useSalePriceOnProxyExerciseReporting);

        public DateTime? AsuAdoptionDate => GetNullableDate(asuAdoptionDate);
        public AccountingSetup EnterAsuAdoptionDate(DateTime? value) => EnterDate(asuAdoptionDate, value);
        public bool IntrinsicValueForAwardValuation => GetCheckBoxSelected(intrinsicValueForAwardValuation);
        public AccountingSetup SetIntrinsicValueForAwardValuation(bool value) => SetCheckBoxSelected(intrinsicValueForAwardValuation, value);
        public DateTime? Asu201807Date => GetNullableDate(asu201807Date);
        public AccountingSetup EnterAsu201807Date(DateTime? value) => EnterDate(asu201807Date, value);
    }
}