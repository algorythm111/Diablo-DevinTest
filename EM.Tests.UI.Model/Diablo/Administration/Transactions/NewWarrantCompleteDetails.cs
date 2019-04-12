using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class NewWarrantCompleteDetails : BaseEmPage<NewWarrantCompleteDetails>
    {
        const string PATH = "/EM/Administration/Transactions/Index";
        const string FRAGMENT = "/Transactions/Warrants/New/CompleteDetails";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.previousStep()']")]
        IWebElement previousStep;

        [FindsBy(How = How.Id)]
        IWebElement security;

        [FindsBy(How = How.Id)]
        IWebElement certificateNumber;

        [FindsBy(How = How.Id)]
        IWebElement sharePrice;

        [FindsBy(How = How.Id)]
        IWebElement numberOfShares;

        [FindsBy(How = How.Id)]
        IWebElement issueDate;

        [FindsBy(How = How.Id)]
        IWebElement expirationDate;

        [FindsBy(How = How.Id)]
        IWebElement comment;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public NewWarrantCompleteDetails(IWebDriver driver) 
            : this(driver, null) { }

        public NewWarrantCompleteDetails(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(security);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[NewWarrantCompleteDetails] Spinner is displayed";
                return false;
            }            

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        public NewWarrantSelectSecurityOwner Back()
        {
            previousStep.Click();
            return new NewWarrantSelectSecurityOwner(driver).Load();
        }

        public NewWarrantCompleteDetails SelectSecurity(string value)
        {
            security.Set(value);
            return this;
        }

        public NewWarrantCompleteDetails EnterWarrantNumber(string value)
        {
            certificateNumber.Set(value);
            return this;
        }

        public NewWarrantCompleteDetails EnterWarrantNumber(int value)
        {
            return EnterWarrantNumber(value.ToString());
        }

        public NewWarrantCompleteDetails EnterSharePrice(string value)
        {
            sharePrice.Set(value);
            return this;
        }

        public NewWarrantCompleteDetails EnterSharePrice(decimal value)
        {
            return EnterSharePrice(value.ToString());
        }

        public NewWarrantCompleteDetails EnterShares(string value)
        {
            numberOfShares.Set(value);
            return this;
        }

        public NewWarrantCompleteDetails EnterShares(decimal value)
        {
            return EnterShares(value.ToString());
        }

        public NewWarrantCompleteDetails EnterIssueDate(string value)
        {
            issueDate.Set(value);
            return this;
        }

        public NewWarrantCompleteDetails EnterIssueDate(DateTime value)
        {
            return EnterIssueDate(DiabloHelper.Date(value));
        }


        public NewWarrantCompleteDetails EnterExpirationDate(string value)
        {
            expirationDate.Set(value);
            return this;
        }

        public NewWarrantCompleteDetails EnterExpirationDate(DateTime value)
        {
            return EnterExpirationDate(DiabloHelper.Date(value));
        }

        public NewWarrantCompleteDetails EnterComment(string value)
        {
            comment.Set(value);
            return this;
        }
    }
}
