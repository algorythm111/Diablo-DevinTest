using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class BankingCycleEvents : BaseEmPage<BankingCycleEvents>
    {
        private const string PATH = "/em/Administration/Transactions/Index";
        private const string FRAGMENT = "/Transactions/BankingCycleEvents";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "list-page[name='Events']")]
        IWebElement listPage;

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        public UiGrid Grid { get; }
        public BankingCycleEventsActions Actions { get; }

        readonly ILoadableComponent parentPage;

        public BankingCycleEvents(IWebDriver driver) : this(driver, null) { }

        public BankingCycleEvents(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;

            Grid = new UiGrid(driver, gridContainer);
            Actions = new BankingCycleEventsActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementAttached(listPage);
            this.ElementDisplayed(gridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[BankingCycleEvents] Spinner is displayed";
                return false;
            }
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        public GrantDetailsProfile Open(string columnName, string value)
        {
            var finder = new PopupWindowFinder(driver);
            var newHandle = finder.Invoke(() => Grid.ClickRowWhere(columnName, value));
            driver.SwitchTo().Window(newHandle);
            return new GrantDetailsProfile(driver).Load();
        }

        public int Delete(string awardNumber)
        {
            Grid.FilterReset(EquityTransactionsList.Column.GrantNumber, awardNumber);
            int numSelected = Grid.SelectAllWhereEquals(EquityTransactionsList.Column.GrantNumber, awardNumber);
            new EquityTransactionsActions(driver).DeleteSelectedAction().Ok();
            new Alert(driver).ExpectingSuccess().Load();
            return numSelected;
        }

        public static class Column
        {
            public static readonly string Name = "NAME";
            public static readonly string ParticipantId = "PARTICIPANT ID";
            public static readonly string GrantNumber = "GRANT NUMBER";
            public static readonly string GrantType = "GRANT TYPE";
            public static readonly string GrantDate = "GRANT DATE";
            public static readonly string BeginDate = "BEGIN DATE";
            public static readonly string EndDate = "END DATE";
            public static readonly string MetricName = "METRIC NAME";
            public static readonly string EventTargetShares = "EVENT TARGET SHARES";
            public static readonly string FinalPerfFactor = "FINAL PERF FACTOR";
            public static readonly string CancelledShares = "CANCELLED SHARES";
            public static readonly string IncrementalShares = "INCREMENTAL SHARES";
            public static readonly string SharesAfterFactorApplied = "SHARES AFTER FACTOR APPLIED";
        }
    }
}
