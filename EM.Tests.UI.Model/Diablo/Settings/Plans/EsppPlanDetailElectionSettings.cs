using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans
{
    public class EsppPlanDetailElectionSettings : BaseEmPage<EsppPlanDetailElectionSettings>
    {
        private const string PATH_START = "/em/Settings/EsppPlans/Detail";
        private const string FRAGMENT = "/ElectionSettings";

        #region Elements
#pragma warning disable 649, 169

        // Payroll Deduction Elections
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.esppPlanService.esppPlanDetail.allowPercentContrib']")]
        private IWebElement percentBasedContrib;

        [FindsBy(How = How.Id)]
        private IWebElement percentBasedMinimum;

        [FindsBy(How = How.Id)]
        private IWebElement percentBasedMaximum;

        // Mid-Cycle Changes
        // Mid-Cycle Election Changes
        [FindsBy(How = How.Id)]
        private IWebElement enableLockout;

        [FindsBy(How = How.Id)]
        private IWebElement enableLockoutText;

        [FindsBy(How = How.Id)]
        private IWebElement allowLockoutWithdrawal;

        // PAYROLL DEDUCTION CHANGES
        [FindsBy(How = How.Id)]
        private IWebElement separateInc;

        [FindsBy(How = How.Id)]
        private IWebElement combineInc;

        [FindsBy(How = How.Id)]
        private IWebElement Increases;

        [FindsBy(How = How.Id)]
        private IWebElement payrollIncreaseValue;

        [FindsBy(How = How.Id)]
        private IWebElement Decreases;

        [FindsBy(How = How.Id)]
        private IWebElement payrollDecreaseValue;

        [FindsBy(How = How.Id)]
        private IWebElement Changes;

        [FindsBy(How = How.Id)]
        private IWebElement payrollChangeValue;

        [FindsBy(How = How.Id)]
        private IWebElement allowWithdrawals;

        [FindsBy(How = How.Id)]
        private IWebElement incSuspendAsDecrease;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.esppPlanService.esppPlanDetail.lockoutPeriodText']")]
        private IWebElement lockoutPeriodText;

#pragma warning restore 649, 169
        #endregion

        private readonly ILoadableComponent parentPage;
        private readonly int? id;
        private readonly string path;

        public EsppPlanDetailActions<EsppPlanDetailProfile> Actions { get; }

        public EsppPlanDetailElectionSettings(IWebDriver Driver)
            : this(Driver, null, null) { }

        public EsppPlanDetailElectionSettings(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.id = id;
            this.parentPage = parentPage;
            this.path = id >= 0 ? PATH_START + "/" + id : id != null ? PATH_START : null;

            Actions = new EsppPlanDetailActions<EsppPlanDetailProfile>(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (path != null) this.PathEqual(path);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(Increases);
            this.ElementDisplayed(payrollIncreaseValue);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[EsppPlanDetailElectionSettings] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && path != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
        }

        public CheckboxElement PercentBasedContrib => new CheckboxElement(percentBasedContrib);
        public string PercentBasedMinimum => percentBasedMinimum.Value();
        public decimal PercentBasedMinimumAsDecimal => decimal.Parse(PercentBasedMinimum);
        public string PercentBasedMaximum => percentBasedMaximum.Value();
        public decimal PercentBasedMaximumAsDecimal => decimal.Parse(PercentBasedMaximum);


        public string MidCycleIncrease => Increases.Value();
        public ESPPPlanMidCycleIncrease MidCycleIncreaseAsEnum => MidCycleIncrease.GetValueFromDescription<ESPPPlanMidCycleIncrease>();
        public string PayrollIncreaseValue => payrollIncreaseValue.Value();
        public int PayrollIncreaseValueAsInt => int.Parse(PayrollIncreaseValue);

        // Payroll Deduction Elections
        public EsppPlanDetailElectionSettings EnterPercentBasedMinimum(string value)
        {
            percentBasedMinimum.Set(value);
            return this;
        }

        public EsppPlanDetailElectionSettings EnterPercentBasedMinimum(int value)
        {
            return EnterPercentBasedMinimum(value.ToString());
        }

        public EsppPlanDetailElectionSettings EnterPercentBasedMaximum(string value)
        {
            percentBasedMaximum.Set(value);
            return this;
        }

        public EsppPlanDetailElectionSettings EnterPercentBasedMaximum(int value)
        {
            return EnterPercentBasedMaximum(value.ToString());
        }

        public EsppPlanDetailElectionSettings SelectIncreases(string value)
        {
            Increases.Set(value);
            return this;
        }

        public EsppPlanDetailElectionSettings SelectIncreases(ESPPPlanMidCycleIncrease value)
        {
            return SelectIncreases(value.GetDescription());
        }

        public EsppPlanDetailElectionSettings EnterPayrollIncreaseValue(string value)
        {
            payrollIncreaseValue.Set(value);
            return this;
        }

        public EsppPlanDetailElectionSettings EnterPayrollIncreaseValue(int value)
        {
            return EnterPayrollIncreaseValue(value.ToString());
        }

        public EsppPlanDetailElectionSettings SelectCombineInc()
        {
            combineInc.Click();
            return this;
        }

        public EsppPlanDetailElectionSettings SelectMidCycleChange(ESPPMidCycleChange value)
        {
            Changes.Set(value.GetDescription());
            return this;
        }

        public EsppPlanDetailElectionSettings EnterPayrollChangeValue(string value)
        {
            payrollChangeValue.Set(value);
            return this;
        }

        public EsppPlanDetailElectionSettings EnterPayrollChangeValue(int value)
        {
            return EnterPayrollChangeValue(value.ToString());
        }
    }
}
