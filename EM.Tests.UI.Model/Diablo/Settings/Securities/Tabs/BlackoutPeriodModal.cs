using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs
{
    public class BlackoutPeriodModal : Modal<BlackoutPeriodModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.period.name']")]
        private IWebElement periodName;

        [FindsBy(How = How.Name)]
        private IWebElement startDate;

        [FindsBy(How = How.Name)]
        private IWebElement endDate;

        [FindsBy(How = How.Id, Using = "ctrl.period.ignoreTerminationNonSection16Insiders")]
        private IWebElement ignoreTerminationNonSection16Insiders;

        // Transaction Types
        [FindsBy(How = How.Id)]
        private IWebElement tranTypesAll;

        [FindsBy(How = How.Id, Using = "ctrl.blackoutMethod.sellAll")]
        private IWebElement sellAll;

        [FindsBy(How = How.Id, Using = "ctrl.blackoutMethod.sellRemaining")]
        private IWebElement sellRemaining;

        [FindsBy(How = How.Id, Using = "ctrl.blackoutMethod.sellToCover")]
        private IWebElement sellToCover;

        [FindsBy(How = How.Id, Using = "ctrl.blackoutMethod.stockSwap")]
        private IWebElement stockSwap;

        [FindsBy(How = How.Id, Using = "ctrl.blackoutMethod.withholdToCover")]
        private IWebElement withholdToCover;

        [FindsBy(How = How.Id, Using = "ctrl.blackoutMethod.cash")]
        private IWebElement cash;

        [FindsBy(How = How.Id, Using = "ctrl.blackoutMethod.account")]
        private IWebElement account;

        [FindsBy(How = How.Id, Using = "ctrl.blackoutMethod.payroll")]
        private IWebElement payroll;

        [FindsBy(How = How.Id, Using = "ctrl.blackoutMethod.loan")]
        private IWebElement loan;

        // All Equityholders
        [FindsBy(How = How.Id)]
        private IWebElement allEquityHolders;

        // Insiders Groups
        [FindsBy(How = How.Id)]
        private IWebElement insiderGroups;

        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.insiderGroup.blackoutInsider']/..")]
        private IWebElement blackoutInsider;

        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.insiderGroup.section16Insider']/..")]
        private IWebElement section16Insider;

        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.insiderGroup.director']/..")]
        private IWebElement director;

        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.insiderGroup.namedExecutive']/..")]
        private IWebElement namedExecutive;

        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.insiderGroup.officers']/..")]
        private IWebElement officers;

        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.insiderGroup.tenPercentShareHolders']/..")]
        private IWebElement tenPercentShareHolders;


        [FindsBy(How = How.Id)]
        private IWebElement departments;

        [FindsBy(How = How.Id)]
        private IWebElement TITLE;

        [FindsBy(How = How.Id)]
        private IWebElement BRANCH;

        [FindsBy(How = How.Id)]
        private IWebElement SECTION;

        [FindsBy(How = How.Id)]
        private IWebElement experienceGroup;

#pragma warning restore 649
        #endregion

        public BlackoutPeriodModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            EnsureSpinnerInactive();
            return base.EvaluateLoadedStatus();
        }

        public CheckboxElement IgnoreTerminationNonSection16Insiders => new CheckboxElement(ignoreTerminationNonSection16Insiders);
        public CheckboxElement TranTypesAll => new CheckboxElement(tranTypesAll);
        public CheckboxElement SellAll => new CheckboxElement(sellAll);
        public CheckboxElement SellRemaining => new CheckboxElement(sellRemaining);
        public CheckboxElement SellToCover => new CheckboxElement(sellToCover);
        public CheckboxElement StockSwap => new CheckboxElement(stockSwap);
        public CheckboxElement WithholdToCover => new CheckboxElement(withholdToCover);
        public CheckboxElement Cash => new CheckboxElement(cash);
        public CheckboxElement Account => new CheckboxElement(account);
        public CheckboxElement Payroll => new CheckboxElement(payroll);
        public CheckboxElement Loan => new CheckboxElement(loan);

        public CheckboxElement AllEquityHolders => new CheckboxElement(allEquityHolders);

        public CheckboxElement InsiderGroups => new CheckboxElement(insiderGroups);
        public CheckboxElement BlackoutInsider => new CheckboxElement(blackoutInsider);
        public CheckboxElement Section16Insider => new CheckboxElement(section16Insider);
        public CheckboxElement Director => new CheckboxElement(director);
        public CheckboxElement NamedExecutive => new CheckboxElement(namedExecutive);
        public CheckboxElement Officers => new CheckboxElement(officers);
        public CheckboxElement TenPercentShareHolders => new CheckboxElement(tenPercentShareHolders);

        public CheckboxElement Departments => new CheckboxElement(departments);
        public CheckboxElement Title => new CheckboxElement(TITLE);
        public CheckboxElement Branch => new CheckboxElement(BRANCH);
        public CheckboxElement Section => new CheckboxElement(SECTION);
        public CheckboxElement ExperienceGroup => new CheckboxElement(experienceGroup);


        public string BlackoutPeriodName => periodName.Value();
        public string BeginDate => startDate.Value();
        public DateTime BeginDateAsDateTime => DiabloHelper.ParseDate(BeginDate);
        public string EndDate => endDate.Value();
        public DateTime EndDateAsDateTime => DiabloHelper.ParseDate(EndDate);

        // flagged
        public bool PeriodNameFlagged => DiabloHelper.IsInvalid(periodName);
        public bool BeginDateFlagged => DiabloHelper.IsInvalid(startDate);
        public bool EndDateFlagged => DiabloHelper.IsInvalid(endDate);

        public BlackoutPeriodModal EnterPeriodName(string value)
        {
            periodName.Set(value);
            return this;
        }

        public BlackoutPeriodModal EnterBeginDate(string value)
        {
            startDate.Set(value);
            return this;
        }

        public BlackoutPeriodModal EnterBeginDate(DateTime value)
        {
            return EnterBeginDate(DiabloHelper.Date(value));
        }

        public BlackoutPeriodModal EnterEndDate(string value)
        {
            endDate.Set(value);
            return this;
        }

        public BlackoutPeriodModal EnterEndDate(DateTime value)
        {
            return EnterEndDate(DiabloHelper.Date(value));
        }

        public SecurityDetailBlackoutPeriods SaveAndClose()
        {
            ClickSaveAndClose();
            return new SecurityDetailBlackoutPeriods(driver).Load();
        }

        public SecurityDetailBlackoutPeriods Cancel()
        {
            ClickCancel();
            return new SecurityDetailBlackoutPeriods(driver).Load();
        }
    }
}