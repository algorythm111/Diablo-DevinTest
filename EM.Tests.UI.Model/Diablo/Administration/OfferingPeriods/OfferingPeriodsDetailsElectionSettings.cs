using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodsDetailsElectionSettings : BaseEmPage<OfferingPeriodsDetailsElectionSettings>
    {
        private const string PATH = "/em/Administration/ESPPOfferingPeriods/Detail/";
        private const string FRAGMENT = "/ElectionSettings";

        #region Elements
#pragma warning disable 649

        // Participant Withdrawal and Contribution Suspend Choices

        [FindsBy(How = How.Id)]
        private IWebElement withdrawDays;

        [FindsBy(How = How.Id)]
        private IWebElement payrollChangeValue;
#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        private readonly string path;
        private readonly int? id;

        public OfferingPeriodsActions<OfferingPeriodsDetailsElectionSettings> Actions { get; }

        public OfferingPeriodsDetailsElectionSettings(IWebDriver driver) : this(driver, null, null) { }

        public OfferingPeriodsDetailsElectionSettings(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.id = id;
            this.path = id == null ? PATH : PATH + id;

            Actions = new OfferingPeriodsActions<OfferingPeriodsDetailsElectionSettings>(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathContains(PATH);
            FragmentEqual(FRAGMENT);
            EnsureSpinnerInactive();

            if (id.HasValue && id.Value >= 0 && id.Value != Id)
            {
                SetUnableToLoadMessageAndThrow("Invalid id");
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && id != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
        }

        // Payroll Deduction Elections

        // Mid-Cycle Changes

        // Participant Withdrawal and Contribution Suspend Choices

        public OfferingPeriodsDetailsElectionSettings SelectParticipantWithdrawalContributionSuspend(ESPPPlanParticpantWdSuspendRefund value)
        {
            var locator = By.CssSelector($"[ng-model='ctrl.offeringPeriodsSvc.offeringPeriod.electionSettings.participantWdContribSuspendOption'][value='{value.GetDescription()}']");
            var option = driver.FindElement(locator);
            option.Click();
            return this;
        }

        public OfferingPeriodsDetailsElectionSettings EnterWithdrawDays(string value)
        {
            withdrawDays.Set(value);
            return this;
        }

        public OfferingPeriodsDetailsElectionSettings EnterWithdrawDays(int value)
        {
            return EnterWithdrawDays(value.ToString());
        }

        public OfferingPeriodsDetailsElectionSettings EnterPayrollChangeValue(string value)
        {
            payrollChangeValue.Set(value);
            return this;
        }

        public OfferingPeriodsDetailsElectionSettings EnterPayrollChangeValue(int value)
        {
            return EnterPayrollChangeValue(value.ToString());
        }
    }
}
