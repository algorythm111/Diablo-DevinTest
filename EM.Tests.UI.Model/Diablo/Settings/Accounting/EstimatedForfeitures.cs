using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.Extensions;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class EstimatedForfeitures : BaseEmPage<EstimatedForfeitures>
    {
        private const string PATH = "/em/Settings/Accounting/Index";
        private const string FRAGMENT = "/ExpectedForfeitures";

        public static class Column
        {
            public static readonly string ExperienceGroup = "Experience Group";
            public static readonly string EffectiveDate = "Effective Date";
            public static readonly string VestingPeriod = "Vesting Period";
            public static readonly string AwardType = "Award Type";
            public static readonly string ForfeitureRate = "Forfeiture Rate";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement experienceGroup;

        [FindsBy(How = How.Id)]
        private IWebElement asOfDate;

        [FindsBy(How = How.Id)]
        private IWebElement vestingPeriods;

        [FindsBy(How = How.Id)]
        private IWebElement awardType;

        [FindsBy(How = How.Id)]
        private IWebElement forfeitureRate;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.createForfeitureRate()']")]
        private IWebElement createForfeitureRate;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteSelected()']")]
        private IWebElement deleteSelected;

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public EstimatedForfeitures(IWebDriver driver)
            : this(driver, null) { }

        public EstimatedForfeitures(IWebDriver driver, ILoadableComponent parentPage) :
            base(driver)
        {
            this.parentPage = parentPage;

            Grid = new UiGrid(driver, gridContainer);
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(gridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[EstimatedForfeitures] Spinner is displayed";
                return false;
            }

            if (!IsAccountingOptionsLoaded())
            {
                UnableToLoadMessage = "[EstimatedForfeitures] accountingOptions object is not loaded";
                return false;
            }

            return true;
        }

        private bool IsAccountingOptionsLoaded()
        {
            var script = @"
                try {
                    var scope = $($('#settings\\.accounting [ui-view]')).scope();
                    scope.$apply();
                    return 'securities' in scope.ctrl.accountingOptions;
	            }
	            catch(e) {
                    return false;
	            }
            ";

            return driver.ExecuteJavaScript<bool>(script);
        }

        public EstimatedForfeitures SelectExperienceGroup(string value)
        {
            value = value == null ? "--ALL--" : value;
            experienceGroup.Set(value);
            return this;
        }

        public EstimatedForfeitures EnterEffectiveDate(string value)
        {
            asOfDate.ScrollToCenter();
            asOfDate.Set(value);
            asOfDate.SendKeys(Keys.Tab);
            asOfDate.ScrollToCenter();
            return this;
        }

        public EstimatedForfeitures SelectVestingPeriod(string value)
        {
            value = value == null ? "--ALL--" : value;
            vestingPeriods.Set(value);
            return this;
        }

        public EstimatedForfeitures SelectAwardType(string value)
        {
            new SelectElement(awardType).SelectByText(value);
            return this;
        }

        public EstimatedForfeitures SelectAwardType(AwardType value)
        {
            var str = value == AwardType.ALL ? "--ALL--" : value.GetDescription();
            return SelectAwardType(str);
        }

        public EstimatedForfeitures EnterForfeitureRate(string value)
        {
            forfeitureRate.Set(value);
            return this;
        }

        public void ClickAddNew()
        {
            createForfeitureRate.Click();
        }

        public EstimatedForfeitures AddNew()
        {
            ClickAddNew();
            new Alert(driver).ExpectingSucccess().Load();
            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(30));
            return new EstimatedForfeitures(driver).Load();
        }

        public EstimatedForfeitures AddNew(string expGroup, DateTime effectiveDate, string vestingPeriod, string awardType, decimal forfeitureDate)
        {
            SelectExperienceGroup(expGroup);
            EnterEffectiveDate(DiabloHelper.Date(effectiveDate));
            SelectVestingPeriod(vestingPeriod);
            SelectAwardType(awardType);
            EnterForfeitureRate(forfeitureDate.ToString());
            return AddNew();
        }

        public EstimatedForfeitures AddNew(string expGroup, DateTime effectiveDate, string vestingPeriod, AwardType awardType, decimal forfeitureDate)
        {
            SelectExperienceGroup(expGroup);
            EnterEffectiveDate(DiabloHelper.Date(effectiveDate));
            SelectVestingPeriod(vestingPeriod);
            SelectAwardType(awardType);
            EnterForfeitureRate(forfeitureDate.ToString());
            return AddNew();
        }

        public bool DeleteSelectedEnabled => deleteSelected.GetAttribute("disabled") == null;

        public void ClickDeleteSelected()
        {
            deleteSelected.ScrollIntoView(false).Click();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickDeleteSelected();
            return new ConfirmDialog(driver).Load();
        }

        public EstimatedForfeitures DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            new Alert(driver).ExpectingSucccess().Load();
            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(15));
            return new EstimatedForfeitures(driver).Load();
        }

        public EstimatedForfeitures FilterByExperienceGroup(string value)
        {
            Grid.FilterReset(Column.ExperienceGroup, value);
            return this;
        }

        public EstimatedForfeitures FilterByForfeitureRate(string value)
        {
            Grid.FilterReset(Column.ForfeitureRate, value);
            return this;
        }

        public EstimatedForfeitures FilterByForfeitureRate(decimal value)
        {
            return FilterByForfeitureRate(value.ToString());
        }
    }
}
