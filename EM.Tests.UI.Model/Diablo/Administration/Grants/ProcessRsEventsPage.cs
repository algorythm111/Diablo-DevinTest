using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.ComponentModel;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants
{
    public class ProcessRsEventsPage : BaseEmPage<ProcessRsEventsPage>
    {
        private const string PATH = "/em/Administration/Grants/ViewProcessEvents";
        private const string FRAGMENT = "/RS";

        public static class Column
        {
            public static readonly string GrantNumber = "GRANT NUMBER";
            public static readonly string ParticipantId = "PARTICIPANT ID";
            public static readonly string GrantType = "GRANT TYPE";
            public static readonly string GrantDate = "GRANT DATE";
            public static readonly string SharesGranted = "SHARES GRANTED";
            public static readonly string EventType = "EVENT TYPE";
            public static readonly string EventDate = "EVENT DATE";
            public static readonly string VestingDate = "VESTING DATE";
            public static readonly string SharesForEvent = "SHARES FOR EVENT";

            public static readonly string Id = "Id";
            public static readonly string AwardNumber = "Award Number";
            public static readonly string EquityholderId = "Equityholder Id";
            public static readonly string EquityholderCode = "Equityholder Code";
            public static readonly string Name = "Name";
            public static readonly string AwardType = "Award Type";
            public static readonly string RestrictedStockTypeCode = "Restricted Stock Type Code";
            public static readonly string AwardDate = "Award Date";
            //public static readonly string SharesGranted = "Shares Granted";
            public static readonly string VestDate = "Vest Date";
            public static readonly string StockOptionPlanName = "Stock Option Plan Name";
            public static readonly string Relationship = "Relationship";
            public static readonly string EquityholderStatus = "Equityholder Status";
            public static readonly string NumberOfEventShares = "Number Of Event Shares";
            public static readonly string DeuSharesAwarded = "Deu Shares Awarded";
        }

        public UiGrid Grid { get; }
        public ProcessEventsActions Actions { get; }

        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.Id)]
        private IWebElement eventType;

        [FindsBy(How = How.Id)]
        private IWebElement grantNumber;

        [FindsBy(How = How.Id)]
        private IWebElement viewButton;

        [FindsBy(How = How.Id)]
        private IWebElement resetButton;

        [FindsBy(How = How.XPath, Using = "//label[@for='Unsuspended']")]
        private IWebElement UnsuspendedLabel;

        [FindsBy(How = How.Id, Using = "Unsuspended")]
        private IWebElement UnsuspendedElement;

        [FindsBy(How = How.Id)]
        private IWebElement overrideEventDate;

        [FindsBy(How = How.Id)]
        private IWebElement overrideTaxCompensationFmv;

        [FindsBy(How = How.Id)]
        private IWebElement overrideWhtcFmv;

        [FindsBy(How = How.Id)]
        private IWebElement vestDateStart;

        [FindsBy(How = How.Id)]
        private IWebElement vestDateEnd;

        [FindsBy(How = How.Id)]
        private IWebElement grantDateStart;

        [FindsBy(How = How.Id)]
        private IWebElement grantDateEnd;

        [FindsBy(How = How.Id)]
        private IWebElement deferredReleaseDateStart;

        [FindsBy(How = How.Id)]
        private IWebElement deferredReleaseDateEnd;

        [FindsBy(How = How.Id)]
        private IWebElement retirementEligibilityDateStart;

        [FindsBy(How = How.Id)]
        private IWebElement retirementEligibilityDateEnd;

        [FindsBy(How = How.CssSelector, Using = "div.ui-grid-contents-wrapper")]
        private IWebElement gridContainer;

        [FindsBy(How = How.CssSelector, Using = "[ng-if='ctrl.noRecordsFound']")]
        private IWebElement noRecords;

#pragma warning restore 649, 169
        #endregion

        private readonly ILoadableComponent parentPage;

        public bool GridDisplayed => gridContainer.IsDisplayed();
        public bool NoRecordsDisplayed => noRecords.IsDisplayed();
        public CheckboxElement Unsuspended => new CheckboxElement(UnsuspendedElement);

        public ProcessRsEventsPage(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;

            Grid = new UiGrid(driver, gridContainer);
            Actions = new ProcessEventsActions(driver);
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
            // Do not call Grid.Load because the grid is not yet visible
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(eventType);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ProcessRsEventsPage] Spinner is displayed";
                return false;
            }

            return true;
        }

        public ProcessRsEventsPage EnterGrantNumber(string value)
        {
            log.Debug($"ProcessRsEventsPage.EnterGrantNumber({value})");
            grantNumber.Set(value);
            return this;
        }

        public ProcessRsEventsPage ViewRecords()
        {
            viewButton.ClickOnceReady(); // TODO use Click() ?
            new WebDriverWait(driver, TimeSpan.FromSeconds(30)).Until(d => GridDisplayed || NoRecordsDisplayed);
            if (!GridDisplayed)
            {
                throw new AwardNotFoundException($"No awards to process. Event: {eventType.Value()}; Award Number: {grantNumber.Value()}");
            }
            Grid.Load();
            return new ProcessRsEventsPage(driver, null).Load();
        }

        public ProcessRsEventsPage Reset()
        {
            resetButton.Click();
            new WebDriverWait(driver, TimeSpan.FromSeconds(30)).Until(d => !GridDisplayed && !NoRecordsDisplayed);
            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(10));
            return new ProcessRsEventsPage(driver, null).Load();
        }

        public ProcessRsEventsPage ViewRecordsOrNoRecords()
        {
            viewButton.ClickOnceReady();
            new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d => GridDisplayed || NoRecordsDisplayed);
            if (GridDisplayed)
                Grid.Load();
            return new ProcessRsEventsPage(driver, null).Load();
        }

        public ProcessRsEventsPage ViewRecords(string grantNumber, RsEventTypes eventType)
        {
            SelectEventType(eventType);
            EnterGrantNumber(grantNumber);
            if (eventType == RsEventTypes.VestWithRelease || eventType == RsEventTypes.VestWithDeferral || eventType == RsEventTypes.CrsuPayoutWithRelease)
            {
                SetVestDateRanges("01/01/2001", "01/01/3001");
            }
            return ViewRecords();
        }

        public ProcessRsEventsPage ViewRecords(string grantNumber, RsEventTypes eventType, DateTime startDate, DateTime endDate)
        {
            SelectEventType(eventType);
            EnterGrantNumber(grantNumber);
            SetVestDateRanges(startDate, endDate);

            return ViewRecords();
        }

        public Alert ViewRecordsExpectingError()
        {
            viewButton.Click();
            return new Alert(driver).ExpectingError().Load();
        }

        public ProcessRsEventsPage EnterVestStartDate(string value)
        {
            vestDateStart.Set(value);
            return this;
        }

        public ProcessRsEventsPage EnterVestStartDate(DateTime value)
        {
            return EnterVestStartDate(DiabloHelper.Date(value));
        }

        public ProcessRsEventsPage EnterVestEndDate(string value)
        {
            vestDateEnd.Set(value);
            return this;
        }

        public ProcessRsEventsPage EnterVestEndDate(DateTime value)
        {
            return EnterVestEndDate(DiabloHelper.Date(value));
        }

        public ProcessRsEventsPage SetVestDateRanges(string startDate, string endDate)
        {
            if (startDate != null)
                vestDateStart.WaitDisplayed().Set(startDate);
            if (endDate != null)
                vestDateEnd.WaitDisplayed().Set(endDate);
            return this;
        }

        public ProcessRsEventsPage ClearVestDateRanges()
        {
            vestDateStart.WaitDisplayed().Clear();
            vestDateEnd.WaitDisplayed().Clear();
            return this;
        }

        public ProcessRsEventsPage SetVestDateRanges(DateTime? startDate, DateTime? endDate)
        {
            return SetVestDateRanges(startDate == null ? null : DiabloHelper.Date(startDate.Value), endDate == null ? null : DiabloHelper.Date(endDate.Value));
        }

        public ProcessRsEventsPage SetGrantDateRanges(string startDate, string endDate)
        {
            if (startDate != null)
                grantDateStart.WaitDisplayed().Set(startDate);
            if (endDate != null)
                grantDateEnd.WaitDisplayed().Set(endDate);
            return this;
        }

        public ProcessRsEventsPage SetGrantDateRanges(DateTime? startDate, DateTime? endDate)
        {
            return SetGrantDateRanges(startDate == null ? null : DiabloHelper.Date(startDate.Value), endDate == null ? null : DiabloHelper.Date(endDate.Value));
        }

        public ProcessRsEventsPage SetDeferredReleaseDateRanges(string startDate, string endDate)
        {
            if (startDate != null)
                deferredReleaseDateStart.WaitDisplayed().Set(startDate);
            if (endDate != null)
                deferredReleaseDateEnd.WaitDisplayed().Set(endDate);
            return this;
        }

        public ProcessRsEventsPage SetDeferredReleaseDateRanges(DateTime? startDate, DateTime? endDate)
        {
            return SetDeferredReleaseDateRanges(startDate == null ? null : DiabloHelper.Date(startDate.Value), endDate == null ? null : DiabloHelper.Date(endDate.Value));
        }

        public ProcessRsEventsPage EnterOverrideEventDate(string value)
        {
            overrideEventDate.Set(value);
            return this;
        }

        public ProcessRsEventsPage EnterOverrideEventDate(DateTime value)
        {
            return EnterOverrideEventDate(DiabloHelper.Date(value));
        }

        public ProcessRsEventsPage SelectByGrantNumber(string value)
        {
            Grid.FilterReset();
            Grid.SelectWhere(value, ProcessRsEventsPage.Column.GrantNumber, "GRANT NUMBER");
            return this;
        }

        public ProcessRsEventsPage SelectEventType(string value)
        {
            eventType.SelectOptionOnceReady(value);

            new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(d => vestDateStart.IsDisplayed() || grantDateStart.IsDisplayed());

            return this;
        }

        public ProcessRsEventsPage SelectEventType(RsEventTypes strEventType)
        {
            return SelectEventType(strEventType.GetDescription());
        }

        public EquityTransactionsList Process(string grantNumber, RsEventTypes eventType)
        {
            ViewRecords(grantNumber, eventType);
            return ProcessAllRecords();
        }

        public EquityTransactionsList Process(string grantNumber, RsEventTypes eventType, DateTime startDate, DateTime endDate)
        {
            ViewRecords(grantNumber, eventType, startDate, endDate);
            return ProcessAllRecords();
        }

        public EquityTransactionsList ProcessAllRecords()
        {
            if (!GridDisplayed)
            {
                throw new AwardNotFoundException($"No awards to process. Event: {eventType.Value()}; Award Number: {grantNumber.Value()}");
            }
            Grid.FilterReset();
            Grid.SelectAll();
            return Actions.ProcessSelectedAndConfirm();
        }

        public EquityTransactionsList CompleteEvent(RsEventTypes eventType, string grantNumber)
        {
            Load();
            SelectEventType(eventType).EnterGrantNumber(grantNumber).ViewRecords();
            Grid.FilterReset();
            Grid.SelectWhere(grantNumber, ProcessRsEventsPage.Column.GrantNumber, "GRANT NUMBER");
            return Actions.ProcessSelectedAndConfirm();
        }

        public enum RsEventTypes
        {
            [Description("CRSU Payout with Release")]
            CrsuPayoutWithRelease,
            [Description("83b")]
            Event83b,
            [Description("Vest with Deferral")]
            VestWithDeferral,
            [Description("Vest with Release")]
            VestWithRelease,
            [Description("Deferred Release")]
            DeferredRelease,
            [Description("RSU/DSU – Retirement Eligibility Date")]
            RetirementEligibility,
            [Description("RSU/DSU – Vest with Release after Retirement Eligibility Date")]
            RetirementEligibilityWithRelease,
            [Description("RSU/DSU – Vest with Deferral after Retirement Eligibility Date")]
            RetirementEligibilityWithDeferral
        }
    }
}
