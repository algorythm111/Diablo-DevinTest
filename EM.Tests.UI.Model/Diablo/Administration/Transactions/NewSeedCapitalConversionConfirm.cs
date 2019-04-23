using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class NewSeedCapitalConversionConfirm : BaseEmPage<NewSeedCapitalConversionConfirm>
    {
        private const string PATH = "/em/Administration/Transactions/SeedCapital";
        private const string FRAGMENT = "/Convert/Confirm";

        #region Elements
#pragma warning disable 649, 169
        [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionConfirmForm']")]
        private IWebElement itemForm;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionConfirmForm'] [ng-repeat*='confirm.service.model.issuanceDetails']")]
        private IList<IWebElement> itemElements;
        [FindsBy(How = How.XPath, Using = "//button[contains(@ng-click, 'previousStep()')]")]
        private IWebElement backButton;
        [FindsBy(How = How.XPath, Using = "//button[contains(@ng-click, 'header.convertIssuance')]")]
        private IWebElement convertButton;
        [FindsBy(How = How.CssSelector, Using = "[ng-click='header.validateConversion()']")]
        private IWebElement validateConversion;
#pragma warning restore 649, 169
        #endregion

        public NewSeedCapitalConversionConfirm(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            FragmentEqual(FRAGMENT);
            ElementDisplayed(itemForm);
            EnsureSpinnerInactive();

            return true;
        }

        protected override void ExecuteLoad()
        {
        }

        public NewSeedCapitalConversionIssuance Back()
        {
            backButton.Click();
            return new NewSeedCapitalConversionIssuance(driver).Load();
        }

        public SecurityTransactionsList Convert()
        {
            convertButton.Click();
            Alert.WaitSpinning(driver);
            return new SecurityTransactionsList(driver).Load();
        }

        public NewSeedCapitalConversionConfirm Validate()
        {
            validateConversion.Click();
            throw new NotImplementedException();
        }

        public List<Item> Items => itemElements.Select(e => new Item(this, e)).ToList();

        public class Item : BaseEmComponent<Item>
        {
            #region Elements
#pragma warning disable 649, 169
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionConfirmForm'] [id^=isSelected_][ng-model='issuance.isSelected']")]
            private IWebElement isSelected;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionConfirmForm'] [id^=equityHolderName_]")]
            private IWebElement equityHolderName;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionConfirmForm'] [id^=debtIdNumber_]")]
            private IWebElement debtIdNumber;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionConfirmForm'] [id^=principal_]")]
            private IWebElement principal;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionConfirmForm'] [id^=conversionInterest_][ng-model='issuance.conversionInterest']")]
            private IWebElement conversionInterest;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionConfirmForm'] [id^=totalConversionAmount_]")]
            private IWebElement totalConversionAmount;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionConfirmForm'] [id^=discountPurchasePrice_]")]
            private IWebElement discountPurchasePrice;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionConfirmForm'] [id^=conversionShares_]")]
            private IWebElement conversionShares;
#pragma warning restore 649, 169
            #endregion

            public bool IsSelected => page.GetCheckBoxSelected(isSelected);
            public void SetIsSelected(bool value) => page.SetCheckBoxSelected(isSelected, value);
            public decimal ConversionInterest => page.GetDecimal(conversionInterest);
            public void EnterConversionInterest(decimal value) => page.EnterDecimal(conversionInterest, value);
            public string EquityHolderName => equityHolderName.Value();
            public int SeedCapitalNumber => GetInt(debtIdNumber);
            public decimal Principal => page.GetDecimal(principal);
            public decimal TotalConversionAmount => page.GetDecimal(totalConversionAmount);
            public decimal DiscountPurchasePrice => page.GetDecimal(discountPurchasePrice);
            public decimal ConversionShares => page.GetDecimal(conversionShares);

            private NewSeedCapitalConversionConfirm page;

            public Item(NewSeedCapitalConversionConfirm page, IWebElement element) : base(element)
            {
                this.page = page;
            }
        }
    }
}
