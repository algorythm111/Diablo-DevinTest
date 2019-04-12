using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class NewSeedCapitalIssuanceDetails : BaseEmPage<NewSeedCapitalIssuanceDetails>
    {
        private const string PATH = "/em/Administration/Transactions/SeedCapital";
        private const string FRAGMENT = "/Issuance/Details";

        #region Elements
#pragma warning disable 649, 169
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newIssuanceDetails'] [name='securityType'][ng-model='details.service.model.securityIssued']")]
        private IWebElement securityType;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newIssuanceDetails'] [name='issueDate'][ng-model='vm.dateModel']")]
        private IWebElement issueDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newIssuanceDetails'] [ng-model='details.service.model.debtIssued']")]
        private IWebElement debtIssued;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newIssuanceDetails'] [name='conversionSecurity'][ng-model='details.service.model.conversionSecurity']")]
        private IWebElement conversionSecurity;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newIssuanceDetails'] [ng-model='details.service.model.interestRate']")]
        private IWebElement interestRate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newIssuanceDetails'] [name='interestStartDate'][ng-model='vm.dateModel']")]
        private IWebElement interestStartDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newIssuanceDetails'] [ng-model='details.service.model.discountPercentage']")]
        private IWebElement discountPercentage;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newIssuanceDetails'] [ng-model='details.service.model.valuationCap']")]
        private IWebElement valuationCap;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newIssuanceDetails'] [ng-model='details.service.model.grantPackageCode']")]
        private IWebElement grantPackageCode;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newIssuanceDetails'] [ng-model='details.service.model.grantActionSetupCode']")]
        private IWebElement grantActionSetupCode;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newIssuanceDetails'] [ng-model='details.service.model.specialInstructionsCode']")]
        private IWebElement specialInstructionsCode;
        [FindsBy(How = How.XPath, Using = "//button[contains(@ng-click, 'previousStep()')]")]
        private IWebElement backButton;
        [FindsBy(How = How.XPath, Using = "//button[contains(@ng-click, 'nextStep()')]")]
        private IWebElement nextButton;
#pragma warning restore 649, 169
        #endregion

        public string Security => securityType.Value();
        public NewSeedCapitalIssuanceDetails SelectSecurity(string value) => EnterValue(securityType, value);
        public DateTime IssueDate => GetDate(issueDate);
        public NewSeedCapitalIssuanceDetails EnterIssueDate(DateTime value) => EnterDate(issueDate, value);
        public decimal PrincipalIssued => GetDecimal(debtIssued);
        public NewSeedCapitalIssuanceDetails EnterPrincipalIssued(decimal value) => EnterDecimal(debtIssued, value);
        public string ConversionSecurity => conversionSecurity.Value();
        public NewSeedCapitalIssuanceDetails SelectConversionSecurity(string value) => EnterValue(conversionSecurity, value);
        public decimal InterestRate => GetDecimal(interestRate);
        public NewSeedCapitalIssuanceDetails EnterInterestRate(decimal value) => EnterDecimal(interestRate, value);
        public DateTime InterestStartDate => GetDate(interestStartDate);
        public NewSeedCapitalIssuanceDetails EnterInterestStartDate(DateTime value) => EnterDate(interestStartDate, value);
        public decimal DiscountPercentage => GetDecimal(discountPercentage);
        public NewSeedCapitalIssuanceDetails EnterDiscountPercentage(decimal value) => EnterDecimal(discountPercentage, value);
        public decimal ValuationCap => GetDecimal(valuationCap);
        public NewSeedCapitalIssuanceDetails EnterValuationCap(decimal value) => EnterDecimal(valuationCap, value);
        public string GrantPackageCode => grantPackageCode.Value();
        public NewSeedCapitalIssuanceDetails SelectGrantPackageCode(string value) => EnterValue(grantPackageCode, value);
        public string GrantActionSetupCode => grantActionSetupCode.Value();
        public GrantActionSetup GrantActionSetupCodeAsEnum => grantActionSetupCode.Value().GetValueFromDescription<GrantActionSetup>();
        public NewSeedCapitalIssuanceDetails SelectGrantActionSetupCode(string value) => EnterValue(grantActionSetupCode, value);
        public NewSeedCapitalIssuanceDetails SelectGrantActionSetupCode(GrantActionSetup value) => EnterValue(grantActionSetupCode, value.GetDescription());
        public string SpecialInstructionsCode => specialInstructionsCode.Value();
        public SpecialInstructions SpecialInstructionsCodeAsEnum => specialInstructionsCode.Value().GetValueFromDescription<SpecialInstructions>();
        public NewSeedCapitalIssuanceDetails SelectSpecialInstructionsCode(string value) => EnterValue(specialInstructionsCode, value);
        public NewSeedCapitalIssuanceDetails SelectSpecialInstructionsCode(SpecialInstructions value) => EnterValue(specialInstructionsCode, value.GetDescription());

        public NewSeedCapitalIssuanceDetails(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            FragmentEqual(FRAGMENT);
            EnsureSpinnerInactive();
            return true;
        }

        protected override void ExecuteLoad()
        {
        }

        public NewSeedCapitalIssuanceParticipant Back()
        {
            backButton.Click();
            return new NewSeedCapitalIssuanceParticipant(driver).Load();
        }

        public NewSeedCapitalIssuanceConfirm Next()
        {
            nextButton.Click();
            return new NewSeedCapitalIssuanceConfirm(driver).Load();
        }
    }
}
