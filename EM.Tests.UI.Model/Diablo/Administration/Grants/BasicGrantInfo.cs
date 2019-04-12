using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using EM.Tests.UI.Model.Components;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants
{
    /// <summary>
    /// Deprecated. Use BasicGrantInfoL instead
    /// </summary>
    public class BasicGrantInfo : BaseEmPage<BasicGrantInfo>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newGrantDetailsForm']")]
        private IWebElement Form;

        [FindsBy(How = How.Id)]
        private IWebElement grantType;

        [FindsBy(How = How.Id)]
        private IWebElement stockIncentivePlan;

        [FindsBy(How = How.Id)]
        private IWebElement grantDate;

        [FindsBy(How = How.Id)]
        private IWebElement vestingTemplate;

        [FindsBy(How = How.Id)]
        private IWebElement vestingDate;

        [FindsBy(How = How.Id)]
        private IWebElement accountingCreateDate;

#pragma warning restore 649
        #endregion


        public BasicGrantInfo(IWebDriver driver) : base(driver, TimeSpan.FromSeconds(5))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (!Form.IsDisplayed())
            {
                UnableToLoadMessage = "Basic Grant Info form is not displayed";
                return false;
            }
            return true;
        }

        protected override void ExecuteLoad()
        {
            // no-op
            // Admin - Grants - New Crant - Select Participant - Grant Details
        }

        /// <summary>
        /// Select grant type by its text value from the dropdown
        /// </summary>
        /// <param name="grandType"></param>
        public BasicGrantInfo SelectGrandType(string grandType)
        {
            new SelectElement(grantType).SelectByText(grandType);
            return this;
        }

        public bool GrantTypeDisplayed => grantType.IsDisplayed(); 
        public bool StockIncentivePlanDisplayed { get { return stockIncentivePlan.IsDisplayed(); } }
        public bool GrantDateDisplayed { get { return grantDate.IsDisplayed(); } }
        public bool VestingTemplateDisplayed { get { return vestingTemplate.IsDisplayed(); } }
        public bool VestingDateDisplayed { get { return vestingDate.IsDisplayed(); } }
        public bool AccountingCreateDateDisplayed { get { return accountingCreateDate.IsDisplayed(); } }


        public bool GrantTypeFlagged { get { return DiabloHelper.IsInvalid(grantType); } }
        public bool StockIncentivePlanFlagged { get { return DiabloHelper.IsInvalid(stockIncentivePlan); } }
        public bool GrantDateFlagged { get { return DiabloHelper.IsInvalid(grantDate); } }
        public bool VestingTemplateFlagged { get { return DiabloHelper.IsInvalid(vestingTemplate); } }
        public bool VestingDateFlagged { get { return DiabloHelper.IsInvalid(vestingDate); } }
        public bool AccountingCreateDateFlagged { get { return DiabloHelper.IsInvalid(accountingCreateDate); } }
    }
}
