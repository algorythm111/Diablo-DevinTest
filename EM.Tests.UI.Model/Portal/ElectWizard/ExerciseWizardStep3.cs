using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Model.Components;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Portal
{
    public class ExerciseWizardStep3 : BaseEmPage<ExerciseWizardStep3>
    {
        private const string PATH = "/sys/participant/option_exercise_process_newppt.aspx";

        #region Elements
#pragma warning disable 649, 169

        // Buttons
        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_btnCancel;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_btnPrevious;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_btnNext;

        //Title
        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_lblTitle;

        // Grant List
        [FindsBy(How = How.CssSelector, Using = "#ctl00_Main_pnlGrantInfo tr")]
        private IList<IWebElement> grants;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_lblGIExerciseDate;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_rbSellAll; // Cashless (sell all shares to be exercised)

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_rbSellAllOff; // Other Exercise Election (retain some or all shares to be exercised)

        [FindsBy(How = How.XPath, Using = "//*[@id='ctl00_Main_pnlElections']//div[contains(@style,'margin-bottom')]")]
        private IWebElement animatingElement;

        //For Cashless
        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_cbISOWithholdTaxes; // Withhold Taxes checkbox

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_txtTradePrice; // Sell Price

        //For Other Exercise Election
        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ddGrantPayment; // Select: Grant Price payment method

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ddTaxPayment; // Select: Taxes Due payment method

        // For GrantPrice Payment method == Withhold to Cover
        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_txtShareFMV; // input: FMV for Share Payment:

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_cbSellRemaining; // Checkbox: Sell Remaining

        // For GrantPrice Payment method == Stock Swap
        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_rbSwapAttest; // Attestation

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_rbSwapSurrender;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_txtSurrenderedShares;

#pragma warning restore 649, 169
        #endregion

        public ExerciseWizardStep3(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
        }

        protected override void ExecuteLoad()
        {
            // 
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(ctl00_Main_lblTitle);

            if (ctl00_Main_lblTitle.Text != "Step 3: Make Exercise Election")
            {
                UnableToLoadMessage = "[ExerciseWizardStep3] Invalid Title";
                return false;
            }

            if (animatingElement.IsDisplayed())
            {
                UnableToLoadMessage = "[ExerciseWizardStep3] animatingElement is displayed";
                return false;
            }
            return true;
        }

        public ExerciseWizardStep3 EnterSalePrice(string value)
        {
            ctl00_Main_txtTradePrice.InvokeOnceReady(e => e.Set(value), 10);
            return this;
        }

        public ExerciseWizardStep3 EnterSalePrice(decimal value)
        {
            return EnterSalePrice(value.ToString());
        }


        private void ClickCancel()
        {
            ctl00_Main_btnCancel.Click();
        }

        private void ClickPrevious()
        {
            ctl00_Main_btnPrevious.Click();
        }

        private void ClickNext()
        {
            ctl00_Main_btnNext.Click();
        }

        public PortalDashboard Cancel()
        {
            ClickCancel();
            return new PortalDashboard(driver).Load();
        }

        public ExerciseWizardStep2 Previous()
        {
            ClickNext();
            return new ExerciseWizardStep2(driver).Load();
        }


        public EstimateReminderModal Next()
        {
            ClickNext();
            return new EstimateReminderModal(driver).Load();
        }

        public IList<GrantItem> Grants => grants.Select(e => new GrantItem(e)).ToList();

        public string ExerciseDate => ctl00_Main_lblGIExerciseDate.Value();

        public ExerciseWizardStep3 SelectCashless()
        {
            ctl00_Main_rbSellAll.Click();
            return this.Load();
        }

        public ExerciseWizardStep3 SelectOtherExerciseElection()
        {
            ctl00_Main_rbSellAllOff.Click();
            return this.Load();
        }

        public bool GrantPricePaymentMethodDisplayed => ctl00_Main_ddGrantPayment.IsDisplayed();
        public IEnumerable<string> GrantPricePaymentMethodOptions => new SelectElement(ctl00_Main_ddGrantPayment).Options.Select(o => o.Value());

        public ExerciseWizardStep3 SelectGrantPricePaymentMethod(string value)
        {
            ctl00_Main_ddGrantPayment.Set(value);
            return this.Load();
        }

        public ExerciseWizardStep3 SelectGrantPricePaymentMethod(AwardPaymentMethod value)
        {
            return SelectGrantPricePaymentMethod(value.GetDescription());
        }

        public bool TaxesDuePaymentMethodDisplayed => ctl00_Main_ddTaxPayment.IsDisplayed();
        public IEnumerable<string> TaxesDuePaymentMethods => new SelectElement(ctl00_Main_ddTaxPayment).Options.Select(o => o.GetNodeText());

        public ExerciseWizardStep3 SelectTaxesDuePaymentMethod(string value)
        {
            ctl00_Main_ddTaxPayment.Set(value);
            return this.Load();
        }

        public ExerciseWizardStep3 SelectTaxesDuePaymentMethod(TaxPaymentMethod sellToCover)
        {
            return SelectTaxesDuePaymentMethod(sellToCover.GetDescription());
        }

        public ExerciseWizardStep3 SelectAttestation()
        {
            ctl00_Main_rbSwapAttest.Click();
            return this.Load();
        }

        public ExerciseWizardStep3 SelectSurrender()
        {
            ctl00_Main_rbSwapSurrender.Click();
            return this.Load();
        }

        public ExerciseWizardStep3 EnterctSurrenderedShares(string value)
        {
            ctl00_Main_txtSurrenderedShares.Set(value);
            return this;
        }

        public ExerciseWizardStep3 EnterctSurrenderedShares(int value)
        {
            return EnterctSurrenderedShares(value.ToString());
        }

        public ExerciseWizardStep3 EnterFmvForSharePayment(string value)
        {
            ctl00_Main_txtShareFMV.Set(value);
            return this;
        }

        public ExerciseWizardStep3 EnterFmvForSharePayment(decimal value)
        {
            return EnterFmvForSharePayment(value.ToString());
        }

        public class GrantItem : BaseComponent
        {
            private readonly IWebElement container;

            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.TagName)]
            private IWebElement input;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(2)")]
            private IWebElement grantNumber;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(3)")]
            private IWebElement grantDate;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(4)")]
            private IWebElement grantType;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(5)")]
            private IWebElement grantPrice;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(6)")]
            private IWebElement exercisableShares;

#pragma warning restore 649
            #endregion

            public GrantItem(IWebElement container)
                : base(container)
            {
                this.container = container;
            }

            public GrantItem Select()
            {
                input.Click();
                return this;
            }

            public string GrantNumber => grantNumber.Value();
            public string GrantDate => grantDate.Value();
            public string GrantType => grantType.Value();
            public string GrantPrice => grantPrice.Value();
            public string ExercisableShares => exercisableShares.Value();
        }
    }
}
