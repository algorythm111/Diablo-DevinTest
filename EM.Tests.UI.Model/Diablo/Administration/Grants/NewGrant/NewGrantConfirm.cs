using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.NewGrant
{
    public class NewGrantConfirm : BaseEmPage<NewGrantConfirm>
    {
        private const string PATH = "/em/Administration/Grants/Detail";
        private const string FRAGMENT = "/Confirm";

        #region Elements
#pragma warning disable 649
        // Upper right button bar 
        [FindsBy(How = How.XPath, Using = "//*[@ng-click='headerCtrl.previousStep()']")]
        private IWebElement previousStep;

        [FindsBy(How = How.XPath, Using = "//*[@ng-click='headerCtrl.grantService.validateAndCreate(false)']")]
        private IWebElement createButton;

        [FindsBy(How = How.XPath, Using = "//*[@ng-click='headerCtrl.grantService.validateAndCreate(true)']")]
        private IWebElement validateButton;


        // Form
        [FindsBy(How = How.Id)]
        private IWebElement stockIncentivePlan;

        [FindsBy(How = How.Id)]
        private IWebElement vestingTemplate;

        [FindsBy(How = How.Id)]
        private IWebElement grantType;

        [FindsBy(How = How.Id)]
        private IWebElement security;

        [FindsBy(How = How.Id)]
        private IWebElement awardLabel;

        // Grantees list
        [FindsBy(How = How.XPath, Using = "//*[@ng-form='grantConfirmDetailForm']/div")]
        private IList<IWebElement> GranteeRows;

#pragma warning restore 649
        #endregion

        public NewGrantConfirm(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(45))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(validateButton);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[NewGrantConfirm] Spinner is displayed";
                return false;
            }

            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(10));

            return true;
        }

        protected override void ExecuteLoad()
        {
            // no-op. There is not way to open this page directly
        }

        // Upper Right buttons
        public bool BackButtonEnabled => previousStep.Enabled;
        public bool CreateButtonEnabled => createButton.Enabled;
        public bool ValidateButtonEnabled => validateButton.Enabled;

        // Form data
        public string StockIncentivePlan => stockIncentivePlan.Value();
        public string VestingTemplate => vestingTemplate.Value();
        public string GrantType => grantType.Value();
        public AwardType AwardType => GrantType.GetValueFromDescription<AwardType>();
        public string Security => security.Value();
        public string AwardLabelText => awardLabel.Value();

        /// <summary>
        /// Click Back to return to Grant Detals page
        /// </summary>
        /// <returns></returns>
        public NewGrantBasicInfo Back()
        {
            previousStep.Click();
            return new NewGrantBasicInfo(driver).Load();
        }

        private void ClickCreateButton()
        {
            if (!CreateButtonEnabled)
            {
                throw new InvalidOperationException("Create button disabled");
            }
            createButton.Click();
        }

        private void ClickValidateButton()
        {
            if (!ValidateButtonEnabled)
            {
                throw new InvalidOperationException("Validate button disabled");
            }
            validateButton.Click();
        }

        /// <summary>
        /// Click Create expecting succesfull grant creation to return to GrantsList
        /// </summary>
        /// <returns></returns>
        public GrantsList Create()
        {
            ClickCreateButton();
            return new GrantsList(driver).Load();
        }

        /// <summary>
        /// Click Validate expecting success
        /// </summary>
        /// <returns></returns>
        public NewGrantConfirm Validate()
        {
            ClickValidateButton();

            new DefaultWait<NewGrantConfirm>(this)
            {
                Timeout = TimeSpan.FromSeconds(15),
                Message = "Create button disabled",
            }.Until(p => p.CreateButtonEnabled);

            return new NewGrantConfirm(driver).Load();
        }

        /// <summary>
        /// Click Validate expecting error
        /// </summary>
        /// <returns></returns>
        public Alert ValidateExpectingError()
        {
            ClickValidateButton();
            return new Alert(driver).Load();
        }

        public IReadOnlyList<Grantee> Grantees => GranteeRows.Select(e => new Grantee(e, driver)).ToList().AsReadOnly();

        public class Grantee : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.XPath, Using = ".//*[contains(@name, 'select')]")]
            private IWebElement checkbox;

            [FindsBy(How = How.TagName, Using = "label")]
            private IWebElement checkboxLabel;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@name, 'name')]")]
            private IWebElement name;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@name, 'grantDate')]")]
            private IWebElement grantDate;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@name, 'vestingStartDate')]")]
            private IWebElement vestingStartDate;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@name, 'sharesGranted')]")]
            private IWebElement sharesGranted;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@name, 'grantPrice')]")]
            private IWebElement grantPrice;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@name, 'marketPrice')]")]
            private IWebElement marketPrice;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@name, 'errorMessage')]")]
            private IWebElement errorMessage;

#pragma warning restore 649
            #endregion

            readonly IWebElement container;
            readonly IWebDriver driver;

            public Grantee(IWebElement container, IWebDriver driver)
                : base(container)
            {
                this.driver = driver;
                this.container = container;
            }

            #region Getters
            public bool Selected => checkbox.Selected;
            public string Name => name.Value();
            public string GrantDate => grantDate.Value();
            public DateTime GrantDateAsDateTime => DiabloHelper.ParseDate(GrantDate);
            public string VestingStartDate => vestingStartDate.Value();
            public DateTime VestingStartDateAsDateTime => DiabloHelper.ParseDate(VestingStartDate);
            public string SharesGranted => sharesGranted.Value();
            public decimal SharesGrantedAsDecimal => decimal.Parse(SharesGranted);
            public string GrantPrice => grantPrice.Value();
            public string MarketPrice => marketPrice.Value();
            public decimal MarketPriceAsDecimal => decimal.Parse(MarketPrice);
            public decimal GrantPriceAsDecimal => decimal.Parse(GrantPrice);
            public string ErrorMessage => errorMessage.Value();

            #endregion

            public Grantee Select()
            {
                if (!Selected) checkboxLabel.Click();
                return this;
            }

            public Grantee Deselect()
            {
                if (Selected) checkboxLabel.Click();
                return this;
            }

            public Grantee EnterGrantDate(string value)
            {
                grantDate.Set(value);
                return this;
            }

            public Grantee EnterVestingStartDate(string value)
            {
                vestingStartDate.Set(value);
                return this;
            }

            public Grantee EnterSharesGranted(string value)
            {
                sharesGranted.Set(value);
                return this;
            }

            public Grantee EnterSharesGranted(decimal value)
            {
                return EnterSharesGranted(value.ToString());
            }

            public Grantee EnterGrantPrice(string value)
            {
                grantPrice.Set(value);
                return this;
            }
        }
    }
}
