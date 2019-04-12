using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Extensions;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class GrantModificationModal : Modal<GrantModificationModal>
    {
        #region Elements
#pragma warning disable 649

        // top row
        [FindsBy(How = How.CssSelector, Using = "[ng-value='ctrl.grantSvc.grant.equityHolder.equityHolderCode']")]
        private IWebElement grantSvcEquityHolderCode;

        [FindsBy(How = How.CssSelector, Using = "[ng-value='ctrl.grantSvc.grant.equityHolder.displayName']")]
        private IWebElement grantSvcDisplayName;

        [FindsBy(How = How.CssSelector, Using = "[ng-value='ctrl.grantSvc.grant.awardNumber']")]
        private IWebElement grantSvcAwardNumber;

        [FindsBy(How = How.CssSelector, Using = "[ng-value='ctrl.grantSvc.grant.awardType']")]
        private IWebElement grantSvcAwardType;

        [FindsBy(How = How.CssSelector, Using = "[ng-value=\"ctrl.grantSvc.grant.grantDate | date: 'MM/dd/yyyy'\"]")]
        private IWebElement grantSvcGrantDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-value^='ctrl.grantSvc.grant.shareBalance']")]
        private IWebElement grantSvcShareBalance;

        [FindsBy(How = How.CssSelector, Using = "[ng-value^='ctrl.grantSvc.grant.sharesVested']")]
        private IWebElement grantSvcSharesVested;

        // buttons
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.save()']")]
        private IWebElement saveButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveAndExit()']")]
        private IWebElement saveAndExitButton;

        // form fields
        [FindsBy(How = How.Id)]
        private IWebElement newGrantType;

        [FindsBy(How = How.Id)]
        private IWebElement grantDate;

        [FindsBy(How = How.Id)]
        private IWebElement useOriginalVestingSchedule;

        [FindsBy(How = How.Id)]
        private IWebElement newVestingScheduleDate;

        [FindsBy(How = How.Id)]
        private IWebElement plan;

        [FindsBy(How = How.Id)]
        private IWebElement vestingTemplate;

        [FindsBy(How = How.Id)]
        private IWebElement expirationDate;

        [FindsBy(How = How.Id)]
        private IWebElement performanceTreatmentType;

        [FindsBy(How = How.Id)]
        private IWebElement metricName;

        // line

        [FindsBy(How = How.Id)]
        private IWebElement newSharesGranted;

        [FindsBy(How = How.Id)]
        private IWebElement newGrantPrice;

        [FindsBy(How = How.Id)]
        private IWebElement accountingCreateDate;

        [FindsBy(How = How.Id)]
        private IWebElement grantActionSetup;

        [FindsBy(How = How.Id)]
        private IWebElement grantPackageCode;

        [FindsBy(How = How.Id)]
        private IWebElement specialInstructions;

        [FindsBy(How = How.Id)]
        private IWebElement performanceCycleParameter;

        [FindsBy(How = How.Id)]
        private IWebElement awardLabels;

#pragma warning restore 649
        #endregion

        public GrantModificationModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(grantSvcEquityHolderCode);
            // this.ElementDisplayed(save);

            return base.EvaluateLoadedStatus();
        }

        public bool ExpirationDateDisplayed => expirationDate.IsDisplayed();

        public string EquityHolderCode => grantSvcEquityHolderCode.Value();
        public string DisplayName => grantSvcDisplayName.Value();
        public string AwardNumber => grantSvcAwardNumber.Value();
        public string GrantType => grantSvcAwardType.Value();
        public AwardType AwardType => GrantType.GetValueFromDescription<AwardType>();
        public string GrantDate => grantSvcGrantDate.Value();
        public DateTime GrantDateAsDateTime => DiabloHelper.ParseDate(GrantDate);
        public string ShareBalance => grantSvcShareBalance.Value();
        [Obsolete]
        public int SharesOutstandingAsInt => int.Parse(ShareBalance);
        public decimal SharesOutstandingAsDecimal => decimal.Parse(ShareBalance);
        public string SharesVested => grantSvcSharesVested.Value();
        public decimal SharesVestedAsDecimal => decimal.Parse(SharesVested);
        [Obsolete("SharesVestedAsDecimal")]
        public int VestedAndOutstanding => int.Parse(SharesVested);
        
        public CheckboxElement UseOriginalVestingSchedule => new CheckboxElement(useOriginalVestingSchedule);

        public GrantModificationModal Save()
        {
            saveButton.ScrollIntoView().Click();
            WaitForClose();
            return new GrantModificationModal(driver).Load();
        }

        public void SaveAndExit()
        {
            saveAndExitButton.ScrollIntoView().Click();
            WaitForClose();
        }

        public T SaveAndExit<T>() where T : ILoadableComponent
        {
            SaveAndExit();
            var page = (T)Activator.CreateInstance(typeof(T), driver);
            return (T)page.Load();
        }

        public void Exit()
        {
            ClickExit();
            WaitForClose();
        }

        public GrantModificationModal SelectNewGrantType(string value)
        {
            newGrantType.Set(value);
            return this;
        }

        public GrantModificationModal SelectNewGrantType(AwardType value)
        {
            return SelectNewGrantType(value.StripPerformanceAwardType().GetDescription());
        }

        public GrantModificationModal EnterModificationDate(DateTime value)
        {
            // Workaround for Bug 31574:UX - Outstanding Shares on Cancel/Replace grant modal may be incorrect.
            grantDate.Set(value);
            return this;
        }

        public GrantModificationModal EnterVestingScheduleStartDate(string value)
        {
            newVestingScheduleDate.Set(value);
            return this;
        }

        public GrantModificationModal EnterVestingScheduleStartDate(DateTime value)
        {
            return EnterVestingScheduleStartDate(DiabloHelper.Date(value));
        }

        public GrantModificationModal SelectPlan(string value)
        {
            plan.Set(value);
            return this;
        }

        public GrantModificationModal SelectVestingTemplate(string value)
        {
            vestingTemplate.Set(value);
            return this;
        }

        public GrantModificationModal EnterExpirationDate(string value)
        {
            expirationDate.Set(value);
            return this;
        }

        public GrantModificationModal EnterExpirationDate(DateTime value)
        {
            return EnterExpirationDate(DiabloHelper.Date(value));
        }

        public GrantModificationModal EnterNewSharesGranted(string value)
        {
            newSharesGranted.Set(value);
            return this;
        }

        public GrantModificationModal EnterNewGrantPrice(string value)
        {
            newGrantPrice.Set(value);
            return this;
        }

        public GrantModificationModal EnterAccountingCreateDate(string value)
        {
            accountingCreateDate.Set(value);
            return this;
        }

        public GrantModificationModal SelectGrantActionSetup(string value)
        {
            grantActionSetup.Set(value);
            return this;
        }

        public GrantModificationModal SelectGrantActionSetup(GrantActionSetup value)
        {
            return SelectGrantActionSetup(value.GetDescription());
        }

        public GrantModificationModal SelectGrantPackageCode(string value)
        {
            grantPackageCode.Set(value);
            return this;
        }

        public GrantModificationModal SelectSpecialInstructions(string value)
        {
            specialInstructions.Set(value);
            return this;
        }

        public MultiSelectPopup AwardLabels => new MultiSelectPopup(awardLabels);

        public GrantModificationModal SelectPerformanceCycleParameter(string value)
        {
            performanceCycleParameter.Set(value);
            return this;
        }

        public GrantModificationModal SelectPerformanceTreatmentType(string value)
        {
            performanceTreatmentType.Set(value);
            return this;
        }

        public GrantModificationModal SelectPerformanceTreatmentType(PerformanceTreatmentType value)
        {
            new SelectElement(performanceTreatmentType).SelectByValue($"string:{value.GetDescription()}");
            return this;
        }

        public GrantModificationModal EnterMetricName(string value)
        {
            metricName.Set(value);
            return this;
        }
    }
}
