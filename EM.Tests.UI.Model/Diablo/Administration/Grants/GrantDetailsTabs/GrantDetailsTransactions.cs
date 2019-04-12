using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class GrantDetailsTransactions : BaseEmPage<GrantDetailsTransactions>
    {
        const string PATH = "/em/Administration/Grants/Detail/{type}/{id}";
        const string PATH_REGEXP = "/em/Administration/Grants/Detail/[A-Z]{3,5}/[\\d]+";
        const string FRAGMENT = "/Transactions";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[selectedrows='ctrl.selectedTaxableEvents'] .ui-grid-contents-wrapper")]
        IWebElement taxableEventsGrid;

        [FindsBy(How = How.CssSelector, Using = "[ng-controller='adminGrantsSecurityTransactionsController as ctrl'] .ui-grid-contents-wrapper")]
        IWebElement securityTransactionsGrid;

        [FindsBy(How = How.CssSelector, Using = "[ng-controller='adminGrantsDividendEquivalentsController as ctrl'] .ui-grid-contents-wrapper")]
        IWebElement dividendEquivalentsGrid;

        [FindsBy(How = How.CssSelector, Using = "[ng-controller='adminGrantsExercisesController as ctrl'] .ui-grid-contents-wrapper")]
        IWebElement exercisesGrid;

        [FindsBy(How = How.CssSelector, Using = "[ng-controller='adminGrantsTaxEventsController as ctrl'] [ng-click='ctrl.deleteTaxableEvents()']")]
        IWebElement deleteTaxableEvents;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='isoddForm'] [is-open='ctrl.isoddSection.open']")]
        IWebElement isoddSection;

        [FindsBy(How = How.Id)]
        IWebElement dispositionDate;

        [FindsBy(How = How.Id)]
        IWebElement marketPriceOnDispositionDate;

        [FindsBy(How = How.Id)]
        IWebElement sharesDisposed;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.newISODD.source']")]
        IWebElement dispositionSource;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addNewISODD()']")]
        IWebElement addNewDisqualifyingDisposition;

        [FindsBy(How = How.CssSelector, Using = "grant-list[savechanges='ctrl.saveChangedISODD'] .ui-grid-contents-wrapper")]
        IWebElement isoDisqualifyingDispositionsGrid;

#pragma warning restore 649
        #endregion

        readonly string type;
        readonly string id;
        readonly ILoadableComponent parentPage;

        public UiGrid TaxableEventsGrid { get; }
        public UiGrid SecurityTransactionsGrid { get; }
        public UiGrid DividendEquivalentsGrid { get; }
        public UiGrid ExercisesGrid { get; }
        public UiGrid IsoDisqualifyingDispositionsGrid { get; }

        public GrantDetailsTransactions(IWebDriver driver)
            : this(driver, null, null, null) { }

        public GrantDetailsTransactions(IWebDriver driver, AwardType type, int id, ILoadableComponent parentPage)
            : this(driver, type.GetDescription(), id.ToString(), parentPage) { }

        public GrantDetailsTransactions(IWebDriver driver, string type, string id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.type = type;
            this.id = id;
            this.parentPage = parentPage;

            TaxableEventsGrid = new UiGrid(driver, taxableEventsGrid);
            SecurityTransactionsGrid = new UiGrid(driver, securityTransactionsGrid);
            DividendEquivalentsGrid = new UiGrid(driver, dividendEquivalentsGrid);
            ExercisesGrid = new UiGrid(driver, exercisesGrid);
            IsoDisqualifyingDispositionsGrid = new UiGrid(driver, isoDisqualifyingDispositionsGrid);
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (GetPath() != null && !driver.CurrentPathEqualsTo(GetPath()))
            {
                UnableToLoadMessage = "[GrantDetailsTransactions] Invalid path";
                return false;
            }
            if (!driver.CurrentPathMatches(PATH_REGEXP))
            {
                UnableToLoadMessage = "[GrantDetailsTransactions] path does not match regexp";
                return false;
            }
            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[GrantDetailsTransactions] Invalid fragment";
                return false;
            }
            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[GrantDetailsTransactions] Spinner is displayed";
                return false;
            }
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && GetPath() != null)
            {
                parentPage.Load();
                driver.Open(GetPath(), FRAGMENT);
            }
            // These grids are not visible for all award types. Cannot load them here
            // TaxableEventsGrid.Load();
            // SecurityTransactionsGrid.Load();
            // DividendEquivalentsGrid.Load();
        }

        public ConfirmDialog DeleteTaxableEvents()
        {
            deleteTaxableEvents.ScrollToCenter();
            deleteTaxableEvents.Click();
            return new ConfirmDialog(driver).Load();
        }

        public GrantDetailsTransactions DeleteTaxableEventsAndConfirm()
        {
            DeleteTaxableEvents().Ok();
            driver.WaitForDiabloSpinner();
            new Alert(driver).ExpectingSucccess().Load();
            return this;
        }

        public DividendEquivalentVestingScheduleModal OpenDividendEquivalentVestingSchedule(int index)
        {
            DividendEquivalentsGrid.ClickRow(index);
            return new DividendEquivalentVestingScheduleModal(driver).Load();
        }

        public void AddIsoDisqualifyingDisposition(DateTime date, decimal marketPrice, decimal shares, DispositionSource source)
        {
            isoddSection.ScrollIntoView();

            dispositionDate.Set(DiabloHelper.Date(date));
            marketPriceOnDispositionDate.Set(marketPrice.ToString());
            sharesDisposed.Set(shares.ToString());
            dispositionSource.Set(source.GetDescription());

            addNewDisqualifyingDisposition.Click();
            Alert.WaitSpinning(driver);
            driver.WaitForDiabloSpinner();
        }

        string GetPath()
        {
            if (!string.IsNullOrEmpty(type) && !string.IsNullOrEmpty(id))
            {
                return PATH.Replace("{type}", type).Replace("{id}", id);
            }
            return null;
        }
    }
}
