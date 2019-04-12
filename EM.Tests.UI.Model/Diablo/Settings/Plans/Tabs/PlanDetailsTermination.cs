using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs
{
    public class PlanDetailsTermination : BaseEmPage<PlanDetailsTermination>
    {
        private const string PATH = "/em/Settings/Plan/Detail";
        private const string FRAGMENT = "/Termination";

        #region Elements

#pragma warning disable 649, 169

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'planTerminationConfigs') and ./h4[text()='ISO']]")]
        private IWebElement iso;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'planTerminationConfigs') and ./h4[text()='NQSO']]")]
        private IWebElement nqso;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'planTerminationConfigs') and ./h4[text()='CSAR']]")]
        private IWebElement csar;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'planTerminationConfigs') and ./h4[text()='SSAR']]")]
        private IWebElement ssar;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'planTerminationConfigs') and ./h4[text()='RSA']]")]
        private IWebElement rsa;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'planTerminationConfigs') and ./h4[text()='RSP']]")]
        private IWebElement rsp;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'planTerminationConfigs') and ./h4[text()='RSU']]")]
        private IWebElement rsu;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'planTerminationConfigs') and ./h4[text()='PSU']]")]
        private IWebElement psu;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'planTerminationConfigs') and ./h4[text()='PSS']]")]
        private IWebElement pss;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'planTerminationConfigs') and ./h4[text()='PNQ']]")]
        private IWebElement pnq;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'planTerminationConfigs') and ./h4[text()='CRSU']]")]
        private IWebElement crsu;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'planTerminationConfigs') and ./h4[text()='CPSU']]")]
        private IWebElement cpsu;

        [FindsBy(How = How.Id, Using = "planDetail.terminationShouldAccelerateVesting")]
        private IWebElement terminationShouldAccelerateVesting;

        [FindsBy(How = How.Id)]
        private IWebElement accelerateVestingCalendarYears;

#pragma warning restore 649, 169

        #endregion

        private ILoadableComponent parentPage;
        private string id;

        public PlanDetailsTermination(IWebDriver driver)
            : this(driver, null, null) { }

        public PlanDetailsTermination(IWebDriver driver, string id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.id = id;
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (!driver.CurrentPathMatches(PATH))
            {
                UnableToLoadMessage = "[PlanDetailsTermination] Invalid path";
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[PlanDetailsTermination] Invalid fragment";
                return false;
            }

            if (id != null && !IdAsString.Equals(id))
            {
                UnableToLoadMessage = "[PlanDetailsTermination] Invalid id";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[PlanDetailsTermination] Spinner is displayed";
                return false;
            }

            if (!csar.IsDisplayed())
            {
                UnableToLoadMessage = "[PlanDetailsTermination] csar is not displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                var path = (id == null) ? PATH : PATH + "/" + id;
                driver.Open(path, FRAGMENT);
            }
        }

        public CheckboxElement TerminationShouldAccelerateVesting => new CheckboxElement(terminationShouldAccelerateVesting);

        public PlanDetailsTermination SetAccelerateVestingCalendarYears(int value)
        {
            accelerateVestingCalendarYears.Set(value.ToString());
            return this;
        }

        public ExercisableTerminationConfig Iso() { return new ExercisableTerminationConfig(iso); }
        public ExercisableTerminationConfig Nqso() { return new ExercisableTerminationConfig(nqso); }
        public ExercisableTerminationConfig Csar() { return new ExercisableTerminationConfig(csar); }
        public ExercisableTerminationConfig Ssar() { return new ExercisableTerminationConfig(ssar); }
        public TerminationConfig Rsa() { return new TerminationConfig(rsa); }
        public TerminationConfig Rsp() { return new TerminationConfig(rsp); }
        public TerminationConfig Rsu() { return new TerminationConfig(rsu); }
        public TerminationConfig Psu() { return new TerminationConfig(psu); }
        public TerminationConfig Pss() { return new TerminationConfig(pss); }
        public ExercisableTerminationConfig Pnq() { return new ExercisableTerminationConfig(pnq); }
        public TerminationConfig Crsu() { return new TerminationConfig(crsu); }
        public TerminationConfig Cpsu() { return new TerminationConfig(cpsu); }

        public TerminationConfig GetConfig(AwardType awardType)
        {
            return GetConfig(awardType.GetDescription());
        }

        public TerminationConfig GetConfig(string grantType)
        {
            switch (grantType)
            {
                case "CSAR":
                    return Csar();
                case "ISO":
                    return Iso();
                case "NQSO":
                    return Nqso();
                case "PNQ":
                    return Pnq();
                case "SSAR":
                    return Ssar();
                case "RSA":
                    return Rsa();
                case "CRSU":
                    return Crsu();
                case "CPSU":
                case "CPSUM":
                case "CPSUB":
                    return Cpsu();
                case "RSP":
                    return Rsp();
                case "PSS":
                case "PSSM":
                case "PSSB":
                    return Pss();
                case "PSU":
                case "PSUM":
                case "PSUB":
                    return Psu();
                case "RSU":
                    return Rsu();

                default:
                    throw new ArgumentException("Invalid grant type", nameof(grantType));
            }
        }

        public class TerminationConfig : BaseComponent
        {
            #region Elements

#pragma warning disable 649

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'For CauseAction')]")]
            private IWebElement forCauseAction;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'VoluntaryAction')]")]
            private IWebElement voluntaryAction;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'InvoluntaryAction')]")]
            private IWebElement involuntaryAction;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'DeathAction')]")]
            private IWebElement deathAction;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'DisabilityAction')]")]
            private IWebElement disabilityAction;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'RetirementAction')]")]
            private IWebElement retirementAction;

            [FindsBy(How = How.XPath, Using = ".//input[contains(@id, 'For CausePeriodNumber')]")]
            private IWebElement forCausePeriodNumber;

            [FindsBy(How = How.XPath, Using = ".//input[contains(@id, 'VoluntaryPeriodNumber')]")]
            private IWebElement voluntaryPeriodNumber;

            [FindsBy(How = How.XPath, Using = ".//input[contains(@id, 'InvoluntaryPeriodNumber')]")]
            private IWebElement involuntaryPeriodNumber;

            [FindsBy(How = How.XPath, Using = ".//input[contains(@id, 'DeathPeriodNumber')]")]
            private IWebElement deathPeriodNumber;

            [FindsBy(How = How.XPath, Using = ".//input[contains(@id, 'DisabilityPeriodNumber')]")]
            private IWebElement disabilityPeriodNumber;

            [FindsBy(How = How.XPath, Using = ".//input[contains(@id, 'RetirementPeriodNumber')]")]
            private IWebElement retirementPeriodNumber;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'For CausePeriodType')]")]
            private IWebElement forCausePeriodType;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'VoluntaryPeriodType')]")]
            private IWebElement voluntaryPeriodType;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'InvoluntaryPeriodType')]")]
            private IWebElement involuntaryPeriodType;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'DeathPeriodType')]")]
            private IWebElement deathPeriodType;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'DisabilityPeriodType')]")]
            private IWebElement disabilityPeriodType;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'RetirementPeriodType')]")]
            private IWebElement retirementPeriodType;

#pragma warning restore 649

            #endregion

            protected IWebElement container;

            public TerminationConfig(IWebElement container)
                : base(container)
            {
                this.container = container;
            }

            #region Getters
            public string ForCauseAction
            {
                get { return new SelectElement(forCauseAction).SelectedOption.Text; }
            }
            public string VoluntaryActionAction
            {
                get { return new SelectElement(voluntaryAction).SelectedOption.Text; }
            }
            public string InvoluntaryActionAction
            {
                get { return new SelectElement(involuntaryAction).SelectedOption.Text; }
            }
            public string DeathAction
            {
                get { return new SelectElement(deathAction).SelectedOption.Text; }
            }
            public string DisabilityAction
            {
                get { return new SelectElement(disabilityAction).SelectedOption.Text; }
            }
            public string RetirementAction
            {
                get { return new SelectElement(retirementAction).SelectedOption.Text; }
            }

            #endregion

            #region Setters

            public TerminationConfig SelectForCauseAction(string value)
            {
                new SelectElement(forCauseAction).SelectByText(value);
                return this;
            }

            public TerminationConfig SelectVoluntaryAction(string value)
            {
                new SelectElement(voluntaryAction).SelectByText(value);
                return this;
            }

            public TerminationConfig SelectInvoluntaryAction(string value)
            {
                new SelectElement(involuntaryAction).SelectByText(value);
                return this;
            }

            public TerminationConfig SelectDeathAction(string value)
            {
                new SelectElement(deathAction).SelectByText(value);
                return this;
            }

            public TerminationConfig SelectDisabilityAction(string value)
            {
                new SelectElement(disabilityAction).SelectByText(value);
                return this;
            }

            public TerminationConfig SelectRetirementAction(string value)
            {
                new SelectElement(retirementAction).SelectByText(value);
                return this;
            }
            #endregion

            public TerminationConfig Set(TermReason terminationReason, string action)
            {
                switch (terminationReason)
                {
                    case TermReason.ForCause:
                        SelectForCauseAction(action);
                        break;
                    case TermReason.Voluntary:
                        SelectVoluntaryAction(action);
                        break;
                    case TermReason.Involuntary:
                        SelectInvoluntaryAction(action);
                        break;
                    case TermReason.DueToDeath:
                        SelectDeathAction(action);
                        break;
                    case TermReason.DueToDisability:
                        SelectDisabilityAction(action);
                        break;
                    case TermReason.DueToRetirement:
                        SelectRetirementAction(action);
                        break;
                    default:
                        throw new ArgumentException("Invalid termination reason: " + terminationReason, nameof(terminationReason));
                }

                if (action == TerminationAction.ProrateWithContinueVest.GetDescription())
                    container.GetDriver().DismissModalMessage();
                return this;
            }

            public TerminationConfig Set(TermReason terminationReason, TerminationAction action)
            {
                return Set(terminationReason, action.GetDescription());
            }

            public TerminationConfig Set(TermReason terminationReason, TerminationAction action, TerminationExercisePeriod period, decimal units)
            {
                switch (terminationReason)
                {
                    case TermReason.ForCause:
                        forCausePeriodNumber.Set(units.ToString());
                        forCausePeriodType.Set(period.GetDescription());
                        break;
                    case TermReason.Voluntary:
                        voluntaryPeriodNumber.Set(units.ToString());
                        voluntaryPeriodType.Set(period.GetDescription());
                        break;
                    case TermReason.Involuntary:
                        involuntaryPeriodNumber.Set(units.ToString());
                        involuntaryPeriodType.Set(period.GetDescription());
                        break;
                    case TermReason.DueToDeath:
                        deathPeriodNumber.Set(units.ToString());
                        deathPeriodType.Set(period.GetDescription());
                        break;
                    case TermReason.DueToDisability:
                        disabilityPeriodNumber.Set(units.ToString());
                        disabilityPeriodType.Set(period.GetDescription());
                        break;
                    case TermReason.DueToRetirement:
                        retirementPeriodNumber.Set(units.ToString());
                        retirementPeriodType.Set(period.GetDescription());
                        break;
                    default:
                        throw new ArgumentException("Invalid termination reason: " + terminationReason, nameof(terminationReason));
                }
                return Set(terminationReason, action);
            }
        }

        public class ExercisableTerminationConfig : TerminationConfig
        {
            #region Elements

#pragma warning disable 649

            // number
            [FindsBy(How = How.XPath, Using = ".//input[contains(@id, 'For CausePeriodNumber')]")]
            private IWebElement ForCausePeriodNumber;

            [FindsBy(How = How.XPath, Using = ".//input[contains(@id, 'VoluntaryPeriodNumber')]")]
            private IWebElement VoluntaryPeriodNumber;

            [FindsBy(How = How.XPath, Using = ".//input[contains(@id, 'InvoluntaryPeriodNumber')]")]
            private IWebElement InvoluntaryPeriodNumber;

            [FindsBy(How = How.XPath, Using = ".//input[contains(@id, 'DeathPeriodNumber')]")]
            private IWebElement DeathPeriodNumber;

            [FindsBy(How = How.XPath, Using = ".//input[contains(@id, 'DisabilityPeriodNumber')]")]
            private IWebElement DisabilityPeriodNumber;

            [FindsBy(How = How.XPath, Using = ".//input[contains(@id, 'RetirementPeriodNumber')]")]
            private IWebElement RetirementPeriodNumber;

            // type
            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'For CausePeriodType')]")]
            private IWebElement forCausePeriodType;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'VoluntaryPeriodType')]")]
            private IWebElement voluntaryPeriodType;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'InvoluntaryPeriodType')]")]
            private IWebElement involuntaryPeriodType;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'DeathPeriodType')]")]
            private IWebElement deathPeriodType;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'DisabilityPeriodType')]")]
            private IWebElement disabilityPeriodType;

            [FindsBy(How = How.XPath, Using = ".//select[contains(@id, 'RetirementPeriodType')]")]
            private IWebElement retirementPeriodType;

#pragma warning restore 649

            #endregion

            public ExercisableTerminationConfig(IWebElement container)
                : base(container)
            {
            }

            #region Setters

            public ExercisableTerminationConfig EnterForCausePeriodNumber(string value)
            {
                ForCausePeriodNumber.Set(value);
                return this;
            }

            public ExercisableTerminationConfig EnterVoluntaryPeriodNumber(string value)
            {
                VoluntaryPeriodNumber.Set(value);
                return this;
            }
            public ExercisableTerminationConfig EnterInvoluntaryPeriodNumber(string value)
            {
                InvoluntaryPeriodNumber.Set(value);
                return this;
            }
            public ExercisableTerminationConfig EnterDeathPeriodNumber(string value)
            {
                DeathPeriodNumber.Set(value);
                return this;
            }
            public ExercisableTerminationConfig EnterDisabilityPeriodNumber(string value)
            {
                DisabilityPeriodNumber.Set(value);
                return this;
            }
            public ExercisableTerminationConfig EnterRetirementPeriodNumber(string value)
            {
                RetirementPeriodNumber.Set(value);
                return this;
            }

            public ExercisableTerminationConfig SelectForCausePeriodType(string value)
            {
                new SelectElement(forCausePeriodType).SelectByText(value);
                return this;
            }

            public ExercisableTerminationConfig SelectVoluntaryPeriodType(string value)
            {
                new SelectElement(voluntaryPeriodType).SelectByText(value);
                return this;
            }

            public ExercisableTerminationConfig SelectInvoluntaryPeriodType(string value)
            {
                new SelectElement(involuntaryPeriodType).SelectByText(value);
                return this;
            }

            public ExercisableTerminationConfig SelectDeathPeriodType(string value)
            {
                new SelectElement(deathPeriodType).SelectByText(value);
                return this;
            }

            public ExercisableTerminationConfig SelectDisabilityPeriodType(string value)
            {
                new SelectElement(disabilityPeriodType).SelectByText(value);
                return this;
            }

            public ExercisableTerminationConfig SelectRetirementPeriodType(string value)
            {
                new SelectElement(retirementPeriodType).SelectByText(value);
                return this;
            }

            #endregion

            public ExercisableTerminationConfig Set(TermReason terminationReason, string action, int number, string type)
            {
                string num = number.ToString();
                base.Set(terminationReason, action);
                switch (terminationReason)
                {
                    case TermReason.ForCause:
                        return EnterForCausePeriodNumber(num).SelectForCausePeriodType(type);
                    case TermReason.Voluntary:
                        return EnterVoluntaryPeriodNumber(num).SelectVoluntaryPeriodType(type);
                    case TermReason.Involuntary:
                        return EnterInvoluntaryPeriodNumber(num).SelectInvoluntaryPeriodType(type);
                    case TermReason.DueToDeath:
                        return EnterDeathPeriodNumber(num).SelectDeathPeriodType(type);
                    case TermReason.DueToDisability:
                        return EnterDisabilityPeriodNumber(num).SelectDisabilityPeriodType(type);
                    case TermReason.DueToRetirement:
                        return EnterRetirementPeriodNumber(num).SelectRetirementPeriodType(type);
                    default:
                        throw new ArgumentException("Invalid termination reason: " + terminationReason, nameof(terminationReason));
                }
            }
        }
    }
}
