using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs
{
    public class SecurityDetailBlackoutPeriods : BaseEmPage<SecurityDetailBlackoutPeriods>
    {
        private const string PATH_START = "/em/Settings/Securities/Detail/";
        private const string FRAGMENT = "/BlackoutPeriods";

        public static class Column
        {
            public static readonly string Name = "NAME";
            public static readonly string BlackoutBegin = "BLACKOUT BEGIN";
            public static readonly string BlackoutEnd = "BLACKOUT END";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

        [Obsolete]
        // Add form elements
        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newBlackoutPeriodForm']//*[@ng-model='ctrl.period.name']")]
        private IWebElement blackoutPeriodName;

        [Obsolete]
        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newBlackoutPeriodForm']//*[@date-model='ctrl.period.blackoutStart']//input")]
        private IWebElement blackoutStartDate;

        [Obsolete]
        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newBlackoutPeriodForm']//*[@date-model='ctrl.period.blackoutEnd']//input")]
        private IWebElement blackoutEndDate;

        [Obsolete]
        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newBlackoutPeriodForm']//*[@ng-click='ctrl.addBlackoutPeriod()']")]
        private IWebElement addNew;

        [Obsolete]
        // List of added blackouts
        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'securityDetail.blackoutPeriods')]")]
        private IList<IWebElement> Entries;

#pragma warning restore 649
        #endregion

        public SecurityDetailBlackoutPeriodsActions Actions { get; }
        public UiGrid Grid { get; }

        private readonly int id;
        private readonly ILoadableComponent parentPage;
        private readonly string path;

        public SecurityDetailBlackoutPeriods(IWebDriver driver)
            : this(driver, -1, null) { }

        /// <summary>
        /// Security Details / Blackout Periods tab
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="id"></param>
        /// <param name="parentPage"></param>
        public SecurityDetailBlackoutPeriods(IWebDriver driver, int id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.id = id;
            this.parentPage = parentPage;
            this.path = id > 0 ? PATH_START + id : null;

            Actions = new SecurityDetailBlackoutPeriodsActions(driver);
            Grid = new UiGrid(driver, gridContainer);
        }

        protected override void ExecuteLoad()
        {
            if (id > 0 && parentPage != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
            Grid.Load();
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (id > 0) this.PathEqual(path);
            this.FragmentEqual(FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[BlackoutPeriods] Spinner is displayed";
                return false;
            }

            return true;
        }

        [Obsolete]
        public bool PeriodNameDisplayed => blackoutPeriodName.IsDisplayed();

        [Obsolete]
        public SecurityDetailBlackoutPeriods EnterPeriodName(string value)
        {
            blackoutPeriodName.Set(value);
            return this;
        }

        [Obsolete]
        public SecurityDetailBlackoutPeriods EnterBeginDate(string value)
        {
            blackoutStartDate.Set(value);
            return this;
        }

        [Obsolete]
        public SecurityDetailBlackoutPeriods EnterBeginDate(DateTime value)
        {
            return EnterBeginDate(DiabloHelper.Date(value));
        }

        [Obsolete]
        public SecurityDetailBlackoutPeriods EnterEndDate(string value)
        {
            blackoutEndDate.Set(value);
            return this;
        }

        [Obsolete]
        public SecurityDetailBlackoutPeriods EnterEndDate(DateTime value)
        {
            return EnterEndDate(DiabloHelper.Date(value));
        }

        [Obsolete]
        public SecurityDetailBlackoutPeriods AddNew()
        {
            addNew.Click();
            return this;
        }

        [Obsolete]
        public SecurityDetailBlackoutPeriods AddNew(string name, DateTime beginDate, DateTime endDate)
        {
            EnterPeriodName(name);
            EnterBeginDate(DiabloHelper.Date(beginDate));
            EnterEndDate(DiabloHelper.Date(endDate));
            return AddNew();
        }

        public BlackoutPeriodModal Open(int index)
        {
            Grid.ClickRow(index);
            return new BlackoutPeriodModal(driver).Load();
        }

        [Obsolete]
        public IReadOnlyList<Item> Items
        {
            get { return Entries.Select(e => new Item(e, driver)).ToList(); }
        }

        [Obsolete]
        public class Item : BaseComponent
        {
#pragma warning disable 649
            [FindsBy(How = How.CssSelector, Using = "[ng-model='period.name']")]
            private IWebElement periodName;

            [FindsBy(How = How.XPath, Using = "//*[@date-model='period.blackoutStart']//input")]
            private IWebElement startDate;

            [FindsBy(How = How.XPath, Using = "//*[@date-model='period.blackoutEnd']//input")]
            private IWebElement endDate;

            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addBlackoutPeriodGroup(period)']")]
            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addBlackoutPeriodGroup($index)']")]
            private IWebElement addEditGroup;

            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteBlackoutPeriod($index)']")]
            private IWebElement delete;
#pragma warning restore 649

            private readonly IWebDriver driver;
            private readonly IWebElement container;

            public Item(IWebElement container, IWebDriver driver)
                : base(container)
            {
                this.container = container;
                this.driver = driver;
            }

            [Obsolete]
            public string BlackoutPeriodName => periodName.Value();
            [Obsolete]
            public string BlackoutPeriodBeginDate => startDate.Value();
            [Obsolete]
            public DateTime BlackoutPeriodBeginDateAsDateTime => DiabloHelper.ParseDate(BlackoutPeriodBeginDate);
            [Obsolete]
            public string BlackoutPeriodEndDate => endDate.Value();
            [Obsolete]
            public DateTime BlackoutPeriodEndDateAsDateTime => DiabloHelper.ParseDate(BlackoutPeriodEndDate);

            // getters
            [Obsolete]
            public string PeriodNameValue { get { return periodName.Value(); } set { periodName.Set(value); } }
            [Obsolete]
            public string BeginDateValue { get { return startDate.Value(); } set { startDate.Set(value); } }
            [Obsolete]
            public string EndDateValue { get { return endDate.Value(); } set { endDate.Set(value); } }

            // flagged
            [Obsolete]
            public bool PeriodNameFlagged => DiabloHelper.IsInvalid(periodName);
            [Obsolete]
            public bool BeginDateFlagged => DiabloHelper.IsInvalid(startDate);
            [Obsolete]
            public bool EndDateFlagged => DiabloHelper.IsInvalid(endDate);

            [Obsolete]
            public Item EnterPeriodName(string value)
            {
                periodName.Set(value);
                return this;
            }

            [Obsolete]
            public Item EnterBeginDate(string value)
            {
                startDate.Set(value);
                return this;
            }

            [Obsolete]
            public Item EnterBeginDate(DateTime value)
            {
                return EnterBeginDate(DiabloHelper.Date(value));
            }

            [Obsolete]
            public Item EnterEndDate(string value)
            {
                endDate.Set(value);
                return this;
            }

            [Obsolete]
            public Item EnterEndDate(DateTime value)
            {
                return EnterEndDate(DiabloHelper.Date(value));
            }

            [Obsolete]
            public BlackoutPeriodsGroup AddEditGroup()
            {
                addEditGroup.Click();
                return new BlackoutPeriodsGroup(driver).Load();
            }

            [Obsolete]
            public void ClickDelete()
            {
                delete.Click();
            }
        }
    }
}
