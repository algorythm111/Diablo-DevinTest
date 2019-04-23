using EM.Tests.UI.Model.Components;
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
    public class NewSeedCapitalConversionDetails : BaseEmPage<NewSeedCapitalConversionDetails>
    {
        private const string PATH = "/em/Administration/Transactions/SeedCapital";
        private const string FRAGMENT = "/Convert/Details";

        #region Elements
#pragma warning disable 649, 169
        [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionDetailsForm']")]
        private IWebElement itemForm;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionDetailsForm'] [ng-repeat*='details.service.model.issuanceDetails']")]
        private IList<IWebElement> itemElements;
        [FindsBy(How = How.XPath, Using = "//button[contains(@ng-click, 'previousStep()')]")]
        private IWebElement backButton;
        [FindsBy(How = How.XPath, Using = "//button[contains(@ng-click, 'nextStep()')]")]
        private IWebElement nextButton;
#pragma warning restore 649, 169
        #endregion

        public NewSeedCapitalConversionDetails(IWebDriver driver)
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

        public NewSeedCapitalConversionConfirm Next()
        {
            nextButton.Click();
            return new NewSeedCapitalConversionConfirm(driver).Load();
        }

        public List<Item> Items => itemElements.Select(e => new Item(this, e)).ToList();

        public class Item : BaseEmComponent<Item>
        {
            #region Elements
#pragma warning disable 649, 169
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionDetailsForm'] [id^=isSelected_][ng-model='issuance.isSelected']")]
            private IWebElement isSelected;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionDetailsForm'] [id^=name_]")]
            private IWebElement name;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionDetailsForm'] [id^=debtid_]")]
            private IWebElement debtid;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionDetailsForm'] [name^=conversionDate][ng-model='vm.dateModel']")]
            private IWebElement conversionDate;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionDetailsForm'] [name^=approvalDate][ng-model='vm.dateModel']")]
            private IWebElement approvalDate;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionDetailsForm'] [id^=pricePerShare_]")]
            private IWebElement pricePerShare;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionDetailsForm'] [id^=additionalConversionCost_]")]
            private IWebElement additionalConversionCost;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='conversionDetailsForm'] [id^=conversionSecurity_]")]
            private IWebElement conversionSecurity;
#pragma warning restore 649, 169
            #endregion

            public bool IsSelected => page.GetCheckBoxSelected(isSelected);
            public void SetIsSelected(bool value) => page.SetCheckBoxSelected(isSelected, value);
            public string Name => name.Value();
            //public void EnterName(string value) => page.EnterValue(name, value);
            public int SeedCapitalNumber => GetInt(debtid);
            //public void EnterDebtid(string value) => page.EnterValue(debtid, value);
            public DateTime ConversionDate => page.GetDate(conversionDate);
            public void EnterConversionDate(DateTime value) => page.EnterDate(conversionDate, value);
            public DateTime ApprovalDate => page.GetDate(approvalDate);
            public void EnterApprovalDate(DateTime value) => page.EnterDate(approvalDate, value);
            public decimal PricePerShare => page.GetDecimal(pricePerShare);
            //public void EnterPricePerShare(string value) => page.EnterValue(pricePerShare, value);
            public decimal AdditionalConversionCost => page.GetDecimal(additionalConversionCost);
            //public void EnterAdditionalConversionCost(string value) => page.EnterValue(additionalConversionCost, value);
            public string ConversionSecurity => conversionSecurity.Value();
            //public void EnterConversionSecurity(string value) => page.EnterValue(conversionSecurity, value);

            private NewSeedCapitalConversionDetails page;

            public Item(NewSeedCapitalConversionDetails page, IWebElement element) : base(element)
            {
                this.page = page;
            }
        }
    }
}
