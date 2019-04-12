using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Portal.ElectWizard;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EM.Tests.UI.Model.Portal
{
    public class ExerciseDetail : BaseEmPage<ExerciseDetail>
    {
        private const string PATH = "/sys/participant/option_exercise_detail_newppt.aspx";

        #region Elements
#pragma warning disable 649, 169
        //Buttons
        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_hlExit;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_btnChangeElections;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_btnElected;

        // Exercise Summary - Grant Information
        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblGrantNumber;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblGrantDate;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblGrantType;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblGrantPrice;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblExercisableShares;

        // Exercise Summary - Exercise Information
        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblSharesExercised;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblExerciseDate;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblExerciseSequenceNo;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblElections;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblOrdinaryIncome;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblDDShares;

        // Costs and Distributions
        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblSharesToSell;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblSalePrice;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblGrossProceeds;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblTotalGrantPrice;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblTotalTaxes;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblTotalCommissionsAndFees;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblNetSaleProceeds;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_ExerciseSummary_lblSharesToDistribute;

        // Grant & Exercise Info - Grant Information:

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_lblGIPlanName;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_lblGISecurity;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_hlGIGrantNumber;

        [FindsBy(How = How.Id)]
        private IWebElement ctl00_Main_lblGIGrantDate;
        // TODO complete this...

        // Costs & Payments

        [FindsBy(How = How.XPath, Using = "//fieldset[./legend[text()='Tax Information:']]//*[@id='ctl00_Main_gvTaxItems']//tr[./td[1][string-length(normalize-space()) > 0]]")]
        private IList<IWebElement> taxItems;

#pragma warning restore 649, 169
        #endregion

        public ExerciseDetail(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);

            this.ElementDisplayed(ctl00_Main_ExerciseSummary_lblGrantNumber);

            return true;
        }

        protected override void ExecuteLoad()
        {
            // -
        }

        private void ClickExit()
        {
            driver.ScrollToTop();
            ctl00_Main_hlExit.Click();
        }

        private void ClickChangeElection()
        {
            driver.ScrollToTop();
            ctl00_Main_btnChangeElections.Click();
        }

        private void ClickElectToExercise()
        {
            driver.ScrollToTop();
            ctl00_Main_btnElected.Click();
        }

        public PortalTransactions Exit()
        {
            ClickExit();
            return new PortalTransactions(driver, null).Load();
        }

        public void ChangeElection()
        {
            ClickChangeElection();
            throw new NotImplementedException();
        }

        public ExerciseDetail ElectToExercise()
        {
            ClickElectToExercise();
            return new ExerciseDetail(driver).Load();
        }

        public ApprovalRequiredModal ElectToExerciseExpectingApprovalRequired()
        {
            ClickElectToExercise();
            return new ApprovalRequiredModal(driver).Load();
        }

        // Exercise Summary - Grant Information

        public string GrantNumber => ctl00_Main_ExerciseSummary_lblGrantNumber.Value();
        public string GrantDate => ctl00_Main_ExerciseSummary_lblGrantDate.Value();
        public string GrantType => ctl00_Main_ExerciseSummary_lblGrantType.Value();
        public AwardType AwardType => GrantType.GetValueFromDescription<AwardType>();
        public string GrantPrice => ctl00_Main_ExerciseSummary_lblGrantPrice.Value();
        public string ExercisableShares => ctl00_Main_ExerciseSummary_lblExercisableShares.Value();

        // Exercise Summary - Exercise Information
        public string SharesExercised => ctl00_Main_ExerciseSummary_lblSharesExercised.Value();
        public string ExerciseDate => ctl00_Main_ExerciseSummary_lblExerciseDate.Value();
        public string ExerciseSequenceNo => ctl00_Main_ExerciseSummary_lblExerciseSequenceNo.Value();
        public string Elections => ctl00_Main_ExerciseSummary_lblElections.Value();
        public string OrdinaryIncome => ctl00_Main_ExerciseSummary_lblOrdinaryIncome.Value();
        public decimal OrdinaryIncomeAsDecimal => decimal.Parse(OrdinaryIncome, NumberStyles.Currency);
        public string DDShares => ctl00_Main_ExerciseSummary_lblDDShares.Value();

        // Costs and Distributions
        public string SharesToSell => ctl00_Main_ExerciseSummary_lblSharesToSell.Value();
        public string SalePrice => ctl00_Main_ExerciseSummary_lblSalePrice.Value();
        public string GrossProceeds => ctl00_Main_ExerciseSummary_lblGrossProceeds.Value();
        public string TotalGrantPrice => ctl00_Main_ExerciseSummary_lblTotalGrantPrice.Value();
        public bool TotalTaxesDisplayed => ctl00_Main_ExerciseSummary_lblTotalTaxes.IsDisplayed();
        public string TotalTaxes => ctl00_Main_ExerciseSummary_lblTotalTaxes.Value();
        public string TotalCommissionsAndFees => ctl00_Main_ExerciseSummary_lblTotalCommissionsAndFees.Value();
        public string NetSaleProceeds => ctl00_Main_ExerciseSummary_lblNetSaleProceeds.Value();
        public string SharesToDistribute => ctl00_Main_ExerciseSummary_lblSharesToDistribute.Value();

        // Grant & Exercise Info - Grant Information:
        public string GIPlanName => ctl00_Main_lblGIPlanName.Value();
        public string GISecurity => ctl00_Main_lblGISecurity.Value();
        public string GIGrantNumber => ctl00_Main_hlGIGrantNumber.Value();
        public string GIGrantDate => ctl00_Main_lblGIGrantDate.Value();

        public IList<TaxItem> TaxItems => taxItems.Select(e => new TaxItem(e)).ToList();
    }

    public class TaxItem : BaseComponent
    {

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.XPath, Using = "./td[1]")]
        private IWebElement taxItemName;

        [FindsBy(How = How.XPath, Using = "./td[2]")]
        private IWebElement appliesTo;

        [FindsBy(How = How.XPath, Using = "./td[3]")]
        private IWebElement rateAmount;

        [FindsBy(How = How.XPath, Using = "./td[4]")]
        private IWebElement annualSalaryLimit;

        [FindsBy(How = How.XPath, Using = "./td[5]")]
        private IWebElement additionalTax;

        [FindsBy(How = How.XPath, Using = "./td[6]")]
        private IWebElement cost;

#pragma warning restore 649
        #endregion

        private readonly IWebElement context;

        public TaxItem(IWebElement context)
            : base(context)
        {
            this.context = context;
        }

        public string TaxItemName => taxItemName.Value();
        public string AppliesTo => appliesTo.Value();
        public string RateAmount => rateAmount.Value();
        public decimal RateAmountAsDecimal => decimal.Parse(RateAmount.Replace(CultureInfo.CurrentCulture.NumberFormat.PercentSymbol, ""));
        public string AnnualSalaryLimit => annualSalaryLimit.Value();
        public string AdditionalTax => additionalTax.Value();
        public string Cost => cost.Value();
        public decimal CostAsDecimal => decimal.Parse(Cost, NumberStyles.Currency);
    }
}
