using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class NewSeedCapitalIssuanceConfirm : BaseEmPage<NewSeedCapitalIssuanceConfirm>
    {
        private const string PATH = "/em/Administration/Transactions/SeedCapital";
        private const string FRAGMENT = "/Issuance/Confirm";

        #region Elements
#pragma warning disable 649, 169
        [FindsBy(How = How.XPath, Using = "//button[contains(@ng-click, 'previousStep()')]")]
        private IWebElement backButton;
        [FindsBy(How = How.XPath, Using = "//button[contains(@ng-click, 'createIssuance')]")]
        private IWebElement createButton;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='confirmIssuanceParticipants'] [ng-repeat*='confirm.service.model.participantIssuanceDetails']")]
        private IList<IWebElement> itemElements;
#pragma warning restore 649, 169
        #endregion

        public NewSeedCapitalIssuanceConfirm(IWebDriver driver)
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

        public NewSeedCapitalIssuanceDetails Back()
        {
            backButton.Click();
            return new NewSeedCapitalIssuanceDetails(driver).Load();
        }

        public SeedCapitalTransactionsList Create()
        {
            createButton.Click();
            driver.WaitForDiabloSpinner();
            return new SeedCapitalTransactionsList(driver).Load();
        }

        public List<Item> Items => itemElements.Select(e => new Item(this, e)).ToList();

        public class Item : BaseComponent
        {
            #region Elements
#pragma warning disable 649, 169
            [FindsBy(How = How.CssSelector, Using = "[ng-form='confirmIssuanceParticipants'] [ng-model='details.isSelected']")]
            private IWebElement isSelected;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='confirmIssuanceParticipants'] [ng-model='details.name']")]
            private IWebElement name;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='confirmIssuanceParticipants'] [ng-model='vm.dateModel']")]
            private IWebElement issueDate;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='confirmIssuanceParticipants'] [ng-model='details.debtIssued']")]
            private IWebElement debtIssued;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='confirmIssuanceParticipants'] [ng-model='details.discountPercentage']")]
            private IWebElement discountPercentage;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='confirmIssuanceParticipants'] [ng-model='details.interestRate']")]
            private IWebElement interestRate;
            [FindsBy(How = How.CssSelector, Using = "[ng-form='confirmIssuanceParticipants'] [ng-model='details.errorInfo']")]
            private IWebElement errorInfo;
#pragma warning restore 649, 169
            #endregion

            public bool IsSelected => page.GetCheckBoxSelected(isSelected);
            public void SetIsSelected(bool value) => page.SetCheckBoxSelected(isSelected, value);
            public string Name => name.Value();
            public void EnterName(string value) => page.EnterValue(name, value);
            public DateTime IssueDate => page.GetDate(issueDate);
            public void EnterIssueDate(DateTime value) => page.EnterDate(issueDate, value);
            public decimal PrincipalIssued => page.GetDecimal(debtIssued);
            public void EnterPrincipalIssued(decimal value) => page.EnterDecimal(debtIssued, value);
            public decimal DiscountPercentage => page.GetDecimal(discountPercentage);
            public void EnterDiscountPercentage(decimal value) => page.EnterDecimal(discountPercentage, value);
            public decimal InterestRate => page.GetDecimal(interestRate);
            public void EnterInterestRate(decimal value) => page.EnterDecimal(interestRate, value);
            public string ErrorInfo => errorInfo.Value();
            public void EnterErrorInfo(string value) => page.EnterValue(errorInfo, value);

            private NewSeedCapitalIssuanceConfirm page;

            public Item(NewSeedCapitalIssuanceConfirm page, IWebElement element) : base(element)
            {
                this.page = page;
            }
        }
    }
}
