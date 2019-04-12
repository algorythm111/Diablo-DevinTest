using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Extensions;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class PerformanceSettings : BaseEmPage<PerformanceSettings>
    {
        private const string PATH = "/em/Settings/Accounting/Index";
        private const string FRAGMENT = "/PerformanceSettings";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.toggleAll()']")]
        private IWebElement toggleAll;

        [FindsBy(How = How.ClassName, Using = "in-add")]
        [FindsBy(How = How.ClassName, Using = "in-add-active")]
        [FindsBy(How = How.ClassName, Using = "in-remove")]
        [FindsBy(How = How.ClassName, Using = "in-remove-active")]
        private IWebElement inAddRemoveActive;

        // EVF
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.evf.awardType']")]
        private IWebElement evfAwardType;

        [FindsBy(How = How.CssSelector, Using = "[date-model='ctrl.evf.grantDate'] input")]
        private IWebElement evfGrantDate;

        [FindsBy(How = How.CssSelector, Using = "[date-model='ctrl.evf.asOfDate'] input")]
        private IWebElement evfAsOfDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.evf.awardNumber']")]
        private IWebElement evfAwardNumber;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.evf.expectedVestFactor']")]
        private IWebElement evfExpensePerformanceFactor;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.evf.plan']")]
        private IWebElement evfPlan;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.evf.grantPackageCodeId']")]
        private IWebElement evfGrantPackageCode;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.createExpectedVestFactor()']")]
        private IWebElement createExpectedVestFactor;

        [FindsBy(How = How.CssSelector, Using = "[ng-controller='settingsAcctExpectedVestFactorController as ctrl'] [ng-click='ctrl.deleteSelected()']")]
        private IWebElement deleteSelectedExpectedVestFactor;

        [FindsBy(How = How.CssSelector, Using = "[ng-controller='settingsAcctExpectedVestFactorController as ctrl'] [ng-click='ctrl.exportSelected()']")]
        private IWebElement evfExportSelected;

        [FindsBy(How = How.CssSelector, Using = "[selected='ctrl.selectedExpectedVestFactors'] .ui-grid-contents-wrapper")]
        private IWebElement evfGrid;

        // EPS
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.createExpectedPerformanceFactor()']")]
        private IWebElement createExpectedPerformanceFactor;

        [FindsBy(How = How.CssSelector, Using = "[ng-controller='settingsAcctExpectedPerformanceFactorController as ctrl'] [ng-click='ctrl.deleteSelected()']")]
        private IWebElement deleteSelectedExpectedPerformanceFactor;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.epf.awardType']")]
        private IWebElement epfAwardType;

        [FindsBy(How = How.CssSelector, Using = "[date-model='ctrl.epf.grantDate'] input")]
        private IWebElement epfGrantDate;

        [FindsBy(How = How.CssSelector, Using = "[date-model='ctrl.epf.asOfDate'] input")]
        private IWebElement epfAsOfDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.epf.awardNumber']")]
        private IWebElement epfAwardNumber;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.epf.performanceFactor']")]
        private IWebElement epfPerformanceFactor;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.epf.plan']")]
        private IWebElement epfPlan;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.epf.grantPackageCodeId']")]
        private IWebElement epfGrantPackageCodeId;

        [FindsBy(How = How.CssSelector, Using = "[selected='ctrl.selectedExpectedPerformanceFactors'] .ui-grid-contents-wrapper")]
        private IWebElement epfGrid;

        // PerformanceFlag
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.createPerformanceFlag()']")]
        private IWebElement createPerformanceFlag;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deletePerformanceFlag()']")]
        private IWebElement deletePerformanceFlag;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid EpfGrid { get; }

        public UiGrid EvfGrid { get; }

        public PerformanceSettings(IWebDriver driver)
            : this(driver, null) { }

        public PerformanceSettings(IWebDriver driver, ILoadableComponent parentPage) :
            base(driver)
        {
            this.parentPage = parentPage;
            EpfGrid = new UiGrid(driver, epfGrid);
            EvfGrid = new UiGrid(driver, evfGrid);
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
            this.ElementDisplayed(toggleAll);
            this.ElementAttached(epfGrid);
            this.ElementAttached(evfGrid);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[PerformanceSettings] Spinner is displayed";
                return false;
            }

            if (inAddRemoveActive.IsDisplayed())
            {
                UnableToLoadMessage = "[PerformanceSettings] inAddRemoveActive is displayed";
                return false;
            }

            return true;
        }

        private PerformanceSettings ToggleAll()
        {
            driver.ScrollToTop(); // added Apr 2, 2018
            toggleAll.Click();
            new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d => EvaluateLoadedStatus());
            return this;
        }

        public PerformanceSettings ExpandAll()
        {
            if (toggleAll.Text.Equals("Expand All"))
            {
                ToggleAll();
            }
            return this;
        }

        public bool AddNewExpectedVestFactorDisplayed => createExpectedVestFactor.IsDisplayed();
        public bool DeleteSelectedExpectedVestFactorDisplayed => deleteSelectedExpectedVestFactor.IsDisplayed();
        public bool AddNewEpsPerformaceFactorDisplayed => createExpectedPerformanceFactor.IsDisplayed();
        public bool DeleteSelectedPerformaceFactorDisplayed => deleteSelectedExpectedPerformanceFactor.IsDisplayed();
        public bool AddNewPerformanceFlagDisplayed => createPerformanceFlag.IsDisplayed();
        public bool DeleteSelectedPerformanceFlagDisplayed => deletePerformanceFlag.IsDisplayed();
        public string EpfAwardType => epfAwardType.Value();
        public string EpfGrantDate => epfGrantDate.Value();
        public string EpfAsOfDate => epfAsOfDate.Value();
        public string EpfAwardNumber => epfAwardNumber.Value();
        public string EpfPerformanceFactor => epfPerformanceFactor.Value();
        public string EpfPlan => epfPlan.Value();
        public string EpfGrantPackageCode => epfGrantPackageCodeId.Value();
        public string EvfAwardType => evfAwardType.Value();
        public List<string> EvfAwardTypeOptions => new SelectElement(evfAwardType).Options.Select(e => e.Text).ToList();
        public string EvfGrantDate => evfGrantDate.Value();
        public string EvfAsOfDate => evfAsOfDate.Value();
        public string EvfAwardNumber => evfAwardNumber.Value();
        public string EvfExpensePerformanceFactor => evfExpensePerformanceFactor.Value();
        public string EvfPlan => evfPlan.Value();
        public string EvfGrantPackageCode => evfGrantPackageCode.Value();

        public void ClickAddNewExpectedVestFactor()
        {
            createExpectedVestFactor.Click();
        }

        public void AddNewExpectedVestFactor()
        {
            ClickAddNewExpectedVestFactor();
            new Alert(driver).ExpectingSucccess().Load().Close();
            DiabloHelper.WaitForDiabloSpinner(driver);
        }

        /// <summary>
        /// Expense Performance Factor (EVF)
        /// </summary>
        public PerformanceSettings AddNewExpectedVestFactor(AwardType awardType, DateTime grantDate, DateTime asOfDate, decimal expensePerformanceFactor, string awardNumber = null, string planName = null, string grantPackageCode = null)
        {
            EnterEvfAwardType(awardType.StripPerformanceAwardType());
            EnterEvfGrantDate(grantDate);
            EnterEvfAsOfDate(asOfDate);
            if (awardNumber != null) EnterEvfAwardNumber(awardNumber);
            EnterEvfExpensePerformanceFactor(expensePerformanceFactor);
            if (planName != null) EnterEvfPlan(planName);
            if (grantPackageCode != null) EnterEvfGrantPackageCode(grantPackageCode);
            AddNewExpectedVestFactor();
            return new PerformanceSettings(driver).Load();
        }

        public Alert AddNewExpectedVestFactorExpectingError()
        {
            ClickAddNewExpectedVestFactor();
            return new Alert(driver).ExpectingError().Load();
        }

        public void ClickDeleteSelectedExpectedVestFactor()
        {
            deleteSelectedExpectedVestFactor.Click();
        }

        public void DeleteSelectedExpectedVestFactor()
        {
            deleteSelectedExpectedVestFactor.Click();
            new ConfirmDialog(driver).Load().Ok();
            new Alert(driver).ExpectingSucccess().Load();
        }

        public DataTable ExportSelectedExpectedVestFactors()
        {
            string file = WebDriverDownloader.GetInstance(driver).InvokeDownload(() => evfExportSelected.Click());
            return DiabloHelper.CsvToDataTable(file);
        }

        public void ClickAddNewEpsPerformaceFactor()
        {
            createExpectedPerformanceFactor.Click();
        }

        public PerformanceSettings AddNewEpsPerformaceFactor()
        {
            createExpectedPerformanceFactor.ScrollToCenter();
            createExpectedPerformanceFactor.Click();
            new Alert(driver).ExpectingSucccess().Load();
            return new PerformanceSettings(driver).Load();
        }

        public void ClickDeleteSelectedPerformaceFactor()
        {
            deleteSelectedExpectedPerformanceFactor.Click();
        }

        public void DeleteSelectedPerformaceFactorAndConfirm()
        {
            ClickDeleteSelectedPerformaceFactor();
            new ConfirmDialog(driver).Load().Ok();
            new Alert(driver).ExpectingSucccess().Load();
        }

        public void ClickAddNewPerformanceFlag()
        {
            createPerformanceFlag.Click();
        }

        public void ClickDeleteSelectedPerformanceFlag()
        {
            deletePerformanceFlag.Click();
        }

        public PerformanceSettings EnterEpfAwardType(string value)
        {
            epfAwardType.Set(value);
            return this;
        }

        public PerformanceSettings EnterEpfAwardType(AwardType value)
        {
            return EnterEpfAwardType(value.GetDescription());
        }

        public PerformanceSettings EnterEpfGrantDate(string value)
        {
            // Bug 36173:UX - Accounting > Performance Settings page should not scroll when removing focus from Grant Date or As Of Date fields
            epfGrantDate.ScrollToCenter();
            epfGrantDate.Set(value);
            epfGrantDate.SendKeys(Keys.Tab);
            epfGrantDate.ScrollToCenter();
            return this;
        }

        public PerformanceSettings EnterEpfGrantDate(DateTime value)
        {
            return EnterEpfGrantDate(DiabloHelper.Date(value));
        }

        public PerformanceSettings EnterEpfAsOfDate(string value)
        {
            // Bug 36173:UX - Accounting > Performance Settings page should not scroll when removing focus from Grant Date or As Of Date fields
            epfAsOfDate.ScrollToCenter();
            epfAsOfDate.Set(value);
            epfAsOfDate.SendKeys(Keys.Tab);
            epfAsOfDate.ScrollToCenter();
            return this;
        }

        public PerformanceSettings EnterEpfAsOfDate(DateTime value)
        {
            return EnterEpfAsOfDate(DiabloHelper.Date(value));
        }

        public PerformanceSettings EnterEpfAwardNumber(string value)
        {
            epfAwardNumber.Set(value);
            return this;
        }

        public PerformanceSettings EnterEpfPerformanceFactor(string value)
        {
            epfPerformanceFactor.Set(value);
            return this;
        }

        public PerformanceSettings EnterEpfPerformanceFactor(decimal value)
        {
            return EnterEpfPerformanceFactor(value.ToString());
        }

        public PerformanceSettings EnterEpfPlan(string value)
        {
            epfPlan.Set(value);
            return this;
        }

        public PerformanceSettings EnterEpfGrantPackageCode(string value)
        {
            epfGrantPackageCodeId.Set(value);
            return this;
        }

        public PerformanceSettings EnterEvfAwardType(string value)
        {
            evfAwardType.Set(value);
            return this;
        }

        public PerformanceSettings EnterEvfAwardType(AwardType value)
        {
            return EnterEvfAwardType(value.GetDescription());
        }

        public PerformanceSettings EnterEvfGrantDate(string value)
        {
            // Bug 36173:UX - Accounting > Performance Settings page should not scroll when removing focus from Grant Date or As Of Date fields
            evfGrantDate.ScrollToCenter();
            evfGrantDate.Set(value);
            evfGrantDate.SendKeys(Keys.Tab);
            evfGrantDate.ScrollToCenter();
            return this;
        }

        public PerformanceSettings EnterEvfGrantDate(DateTime value)
        {
            return EnterEvfGrantDate(DiabloHelper.Date(value));
        }

        public PerformanceSettings EnterEvfAsOfDate(string value)
        {
            // Bug 36173:UX - Accounting > Performance Settings page should not scroll when removing focus from Grant Date or As Of Date fields
            evfAsOfDate.ScrollToCenter();
            evfAsOfDate.Set(value);
            evfAsOfDate.SendKeys(Keys.Tab);
            evfAsOfDate.ScrollToCenter();
            return this;
        }

        public PerformanceSettings EnterEvfAsOfDate(DateTime value)
        {
            return EnterEvfAsOfDate(DiabloHelper.Date(value));
        }

        public PerformanceSettings EnterEvfAwardNumber(string value)
        {
            evfAwardNumber.Set(value);
            return this;
        }

        public PerformanceSettings EnterEvfExpensePerformanceFactor(string value)
        {
            evfExpensePerformanceFactor.Set(value);
            return this;
        }

        public PerformanceSettings EnterEvfExpensePerformanceFactor(decimal value)
        {
            return EnterEvfExpensePerformanceFactor(value.ToString());
        }

        public PerformanceSettings EnterEvfPlan(string value)
        {
            evfPlan.Set(value);
            return this;
        }

        public PerformanceSettings EnterEvfGrantPackageCode(string value)
        {
            evfGrantPackageCode.Set(value);
            return this;
        }
    }
}
