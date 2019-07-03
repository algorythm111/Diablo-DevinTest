using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants
{
    public class ProcessPerformanceEvents : BaseEmPage<ProcessPerformanceEvents>
    {
        private const string PATH = "/em/Administration/Grants/ViewProcessEvents";
        private const string FRAGMENT = "/Performance";

        public static class Column
        {
            public const string GrantAcceptanceReleaseDate = "GRANT ACCEPTANCE RELEASE DATE";
            public const string GrantDate = "GRANT DATE";
            public const string GrantNumber = "GRANT NUMBER";
            public const string GrantType = "GRANT TYPE";
            public const string MetricName = "METRIC NAME";
            public const string Name = "NAME";
            public const string ParticipantId = "PARTICIPANT ID";
            public const string ParticipantStatus = "PARTICIPANT STATUS";
            public const string Plan = "PLAN";
            public const string Relationship = "RELATIONSHIP";
            public const string SharesGranted = "SHARES GRANTED";
            public const string VestingDate = "VESTING DATE";
            public const string TargetSharesAwarded = "TARGET SHARES AWARDED";
            public const string TargetDeusAwarded = "TARGET DEUs AWARDED";
            public const string TargetSharesScheduledToVest = "TARGET SHARES SCHEDULED TO VEST";
            public const string TargetDeusScheduledToVest = "TARGET DEUs SCHEDULED TO VEST";
            public const string PerformanceFactor = "PERFORMANCE FACTOR";
            public const string NoOfSharesToCancel = "NO. OF SHARES TO CANCEL";
            public const string NoOfDeusToCancel = "NO. OF DEUs TO CANCEL";
            public const string NoOfIncrementalShares = "NO. OF INCREMENTAL SHARES";
            public const string NoOfIncrementalDeus = "NO. OF INCREMENTAL DEUs";
            public const string NoOfSharesToBeEarnedAndVesting = "NO. OF SHARES TO BE EARNED AND VESTING";
            public const string NoOfDeusToBeEarnedAndVesting = "NO. OF DEUs TO BE EARNED AND VESTING";
            public const string GrantPackageCode = "GRANT PACKAGE CODE";
            public const string Country = "COUNTRY";
            public const string Subsidiary = "SUBSIDIARY";
            public const string Branch = "BRANCH";
            public const string AwardLabels = "AWARD LABELS";
            public const string EventTargetShares = "EVENT TARGET SHARES";
            public const string SharesToCancel = "SHARES TO CANCEL";
            public const string IncrementalShares = "INCREMENTAL SHARES";
            public const string FactoredShares = "FACTORED SHARES";
            public const string TargetSharesGranted = "TARGET SHARES GRANTED";
            public const string CancelledShares = "CANCELLED SHARES";
            public const string BeginDate = "BEGIN DATE";
            public const string EndDate = "END DATE";
            public const string VestDate = "VEST DATE";
            public const string ActualPerformanceFactor = "ACTUAL PERFORMANCE FACTOR";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement eventType;

        [FindsBy(How = How.Id)]
        private IWebElement performanceModel;

        [FindsBy(How = How.Id)]
        private IWebElement performanceFactor;

        [FindsBy(How = How.Id)]
        private IWebElement viewButton;

        [FindsBy(How = How.CssSelector, Using = "div.ui-grid-contents-wrapper")]
        private IWebElement gridContainer;

        [FindsBy(How = How.Id)]
        private IWebElement fromVestBeginDate;

        [FindsBy(How = How.Id)]
        private IWebElement toVestBeginDate;

        [FindsBy(How = How.Id)]
        private IWebElement fromBeginDate;

        [FindsBy(How = How.Id)]
        private IWebElement toBeginDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-if='ctrl.noRecordsFound']")]
        private IWebElement noRecords;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.viewAwardsOutsideRange()']")]
        private IWebElement viewAwardsOutsideRange;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public ProcessEventsActions Actions;

        public ProcessPerformanceEvents(IWebDriver driver, ILoadableComponent parentPage)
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
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(eventType);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ProcessPerformanceEvents] Spinner is displayed";
                return false;
            }

            return true;
        }

        public ProcessPerformanceEvents SelectEventType(string value)
        {
            eventType.SelectOptionOnceReady(value);

            if (value == PerformanceEventType.PerformanceBanking.GetDescription())
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d => fromBeginDate.IsDisplayed());
            }

            if (value == PerformanceEventType.PerformanceNqVesting.GetDescription() ||
                value == PerformanceEventType.VestWithRelease.GetDescription() ||
                value == PerformanceEventType.VestWithDeferral.GetDescription() ||
                value == PerformanceEventType.CpsuPayoutWithRelease.GetDescription())
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d => fromVestBeginDate.IsDisplayed());
            }

            return this;
        }

        public ProcessPerformanceEvents SelectEventType(PerformanceEventType eventType)
        {
            return SelectEventType(eventType.GetDescription());
        }

        public ProcessPerformanceEvents EnterFromVestBeginDate(string value)
        {
            fromVestBeginDate.Set(value);
            return this;
        }

        public ProcessPerformanceEvents EnterFromVestBeginDate(DateTime value)
        {
            return EnterFromVestBeginDate(DiabloHelper.Date(value));
        }

        public ProcessPerformanceEvents EnterToVestBeginDate(string value)
        {
            toVestBeginDate.Set(value);
            return this;
        }

        public ProcessPerformanceEvents EnterToVestBeginDate(DateTime value)
        {
            return EnterToVestBeginDate(DiabloHelper.Date(value));
        }

        public ProcessPerformanceEvents EnterCycleBeginDate(DateTime value)
        {
            fromBeginDate.Set(DiabloHelper.Date(value));
            return this;
        }

        public ProcessPerformanceEvents EnterCycleEndDate(DateTime value)
        {
            toBeginDate.Set(DiabloHelper.Date(value));
            return this;
        }

        public ProcessPerformanceEvents ClearCycleDateRange()
        {
            fromBeginDate.Set("");
            toBeginDate.Set("");
            return this;
        }

        public string VestBeginDate => fromVestBeginDate.Value();
        public string VestEndDate => toVestBeginDate.Value();
        public string CycleBeginDate => fromBeginDate.Value();
        public string CycleEndDate => toBeginDate.Value();
        public bool GridDisplayed => gridContainer.IsDisplayed();
        public bool NoRecordsDisplayed => noRecords.IsDisplayed();

        public ProcessPerformanceEvents EnterPerformanceFactor(string value)
        {
            performanceFactor.WaitDisplayed().Set(value);
            return this;
        }

        public ProcessPerformanceEvents EnterPerformanceFactor(decimal value)
        {
            return EnterPerformanceFactor(value.ToString());
        }

        public ProcessPerformanceEvents SelectPerformanceModel(string model)
        {
            new SelectElement(performanceModel).SelectByText(model);
            return this;
        }

        public ProcessPerformanceEvents SelectPerformanceModel(PerformanceAwardType value)
        {
            return SelectPerformanceModel(value.GetDescription());
        }

        /// <summary>
        /// Click ViewRecords and wait for spinners
        /// </summary>
        /// <returns></returns>
        public ProcessPerformanceEvents ClickViewRecords()
        {
            viewButton.ClickOnceReady();
            driver.WaitForDiabloSpinner();
            return this;
        }

        /// <summary>
        /// Press ViewRecords button expecting the grid
        /// </summary>
        /// <returns></returns>
        public ProcessPerformanceEvents ViewRecords()
        {
            ClickViewRecords();
            if (NoRecordsDisplayed)
            {
                throw new AwardNotFoundException("[ProcessPerformanceEvents] No processable awards found");
            }
            Grid.Load();
            return this;
        }

        public ProcessPerformanceEvents ViewRecordsOrNoRecords()
        {
            ClickViewRecords();
            new WebDriverWait(driver, TimeSpan.FromSeconds(30)).Until(d => GridDisplayed || NoRecordsDisplayed);
            if (GridDisplayed)
                Grid.Load();
            return this;
        }

        public AwardsOutsidePerformanceFactorRangeModal ViewAwardsOutsideRange()
        {
            viewAwardsOutsideRange.Click();
            return new AwardsOutsidePerformanceFactorRangeModal(driver).Load();
        }

        public UiGrid FilterByGrantNumber(string value)
        {
            Grid.FilterReset(ProcessPerformanceEvents.Column.GrantNumber, value);
            return Grid;
        }

        public void SetProcessingEventBasicDetails(PerformanceEventType type, decimal performance, bool multiplier)
        {
            EnterBasicDetails(type, performance, multiplier);
            ViewRecords();
        }

        private void EnterBasicDetails(PerformanceEventType eventType, decimal performanceFactor, bool multiplier)
        {
            SelectEventType(eventType);
            switch (eventType)
            {
                case PerformanceEventType.PerformanceBanking:
                    // For this case Performance Model is set to banking and the field is disabled
                    EnterPerformanceFactor(performanceFactor);
                    break;
                case PerformanceEventType.DeferredRelease:
                    // In these cases Performance model is set to Banking and the field is disabled
                    // Performance factor (percent) field is also disabled
                    break;
                case PerformanceEventType.PerformanceNqVesting:
                    // In these cases Performance model is set to Banking and the field is disabled
                    // Performance factor (percent) field is also disabled
                    //VestBeginDate = DiabloHelper.Date(DateTime.Now.AddYears(-15));
                    //VestEndDate = DiabloHelper.Date(DateTime.Now.AddYears(15));
                    EnterFromVestBeginDate(DateTime.Now.AddYears(-15));
                    EnterToVestBeginDate(DateTime.Now.AddYears(15));
                    break;
                case PerformanceEventType.VestWithRelease:
                case PerformanceEventType.VestWithDeferral:
                case PerformanceEventType.CpsuPayoutWithRelease:
                    if (multiplier)
                    {
                        SelectPerformanceModel(PerformanceAwardType.Multiplier);
                        EnterPerformanceFactor(performanceFactor);
                    }
                    else
                    {
                        SelectPerformanceModel(PerformanceAwardType.Banking);
                    }
                    break;
            }
        }

        public EquityTransactionsList CompleteCycle(PerformanceEventType eventType, string awardNumber, int performanceFactor, bool multiplier = false)
        {
            // Set bacis event parameters
            Load();
            SetProcessingEventBasicDetails(eventType, performanceFactor, multiplier);
            // Filter by grant number
            Grid.FilterReset(ProcessPerformanceEvents.Column.GrantNumber, awardNumber);
            // Select all metrics for cycle. In case, when you need select only defined metrics - please use another method (filter by metric)
            var selected = Grid.SelectAllWhere(ProcessPerformanceEvents.Column.GrantNumber, awardNumber);
            if (selected == 0) throw new AwardNotFoundException("No such grant: GRANT NUMBER = " + awardNumber);
            // After processing events - automatically redirected to Equity transactions page
            return Actions.ProcessSelectedAndConfirm();
        }

        public ProcessPerformanceEvents CompleteCycleExpectingNoRecords(PerformanceEventType eventType, string awardNumber, int performanceFactor = 0, bool multiplier = false)
        {
            EnterBasicDetails(eventType, performanceFactor, multiplier);
            ClickViewRecords();

            if (!NoRecordsDisplayed)
            {
                Grid.FilterReset(ProcessPerformanceEvents.Column.GrantNumber, awardNumber);
                var grantNumbers = Grid.GetColumn(ProcessPerformanceEvents.Column.GrantNumber);
                if (grantNumbers.Contains(awardNumber))
                {
                    throw new InvalidOperationException("Grant processable: " + awardNumber);
                }
            }
            return this;
        }

        private EquityTransactionsList ViewRecordsAndProcess(string awardNumber)
        {
            ViewRecords();
            Grid.FilterReset(ProcessPerformanceEvents.Column.GrantNumber, awardNumber);
            if (Grid.SelectAllWhereEquals(ProcessPerformanceEvents.Column.GrantNumber, awardNumber) == 0)
            {
                throw new AwardNotFoundException("[ProcessPerformanceEvents] No such grant: GRANT NUMBER = " + awardNumber);
            }
            return Actions.ProcessSelectedAndConfirm();
        }

        public EquityTransactionsList PerformanceBanking(string awardNumber, decimal factor)
        {
            SelectEventType(PerformanceEventType.PerformanceBanking);
            EnterPerformanceFactor(factor);
            ClearCycleDateRange();
            return ViewRecordsAndProcess(awardNumber);
        }

        public EquityTransactionsList PerformanceBanking(string awardNumber, string[] metrics, decimal factor)
        {
            SelectEventType(PerformanceEventType.PerformanceBanking);
            EnterPerformanceFactor(factor);
            ClearCycleDateRange();

            ViewRecords();
            Grid.FilterReset(Column.GrantNumber, awardNumber);
            if (Grid.Count == 0)
            {
                throw new AwardNotFoundException("[PerformanceBanking] No such grant: GRANT NUMBER = " + awardNumber);
            }
            foreach (var metric in metrics)
            {
                if (Grid.SelectAllWhereEquals(Column.MetricName, metric) == 0)
                {
                    throw new InvalidOperationException("[PerformanceBanking] Metric is not available for processing: " + metric);
                }
            }
            return Actions.ProcessSelectedAndConfirm();
        }

        public EquityTransactionsList PerformanceNqVesting(string awardNumber)
        {
            SelectEventType(PerformanceEventType.PerformanceNqVesting);
            EnterFromVestBeginDate(DateTime.Today.AddYears(-50));
            EnterToVestBeginDate(DateTime.Today.AddYears(50));
            return ViewRecordsAndProcess(awardNumber);
        }

        public EquityTransactionsList VestWithReleaseBanking(string awardNumber)
        {
            SelectEventType(PerformanceEventType.VestWithRelease);
            SelectPerformanceModel(PerformanceAwardType.Banking);
            EnterFromVestBeginDate(DateTime.Today.AddYears(-50));
            EnterToVestBeginDate(DateTime.Today.AddYears(50));
            return ViewRecordsAndProcess(awardNumber);
        }

        public EquityTransactionsList VestWithReleaseMultiplier(string awardNumber, decimal performance, DateTime? fromVestBeginDate = null, DateTime? toVestBeginDate = null)
        {
            var fromDate = fromVestBeginDate ?? DateTime.Today.AddYears(-50);
            var toDate = toVestBeginDate ?? DateTime.Today.AddYears(50);

            SelectEventType(PerformanceEventType.VestWithRelease);
            EnterFromVestBeginDate(fromDate);
            EnterToVestBeginDate(toDate);
            SelectPerformanceModel(PerformanceAwardType.Multiplier);
            EnterPerformanceFactor(performance);
            return ViewRecordsAndProcess(awardNumber);
        }

        public EquityTransactionsList VestWithDeferralBanking(string awardNumber)
        {
            SelectEventType(PerformanceEventType.VestWithDeferral);
            SelectPerformanceModel(PerformanceAwardType.Banking);
            EnterFromVestBeginDate(DateTime.Today.AddYears(-50));
            EnterToVestBeginDate(DateTime.Today.AddYears(50));
            return ViewRecordsAndProcess(awardNumber);
        }

        public EquityTransactionsList VestWithDeferralMultiplier(string awardNumber, decimal performance)
        {
            SelectEventType(PerformanceEventType.VestWithDeferral);
            SelectPerformanceModel(PerformanceAwardType.Multiplier);
            EnterFromVestBeginDate(DateTime.Today.AddYears(-50));
            EnterToVestBeginDate(DateTime.Today.AddYears(50));
            EnterPerformanceFactor(performance);
            return ViewRecordsAndProcess(awardNumber);
        }

        public EquityTransactionsList CpsuPayoutWithReleaseBanking(string awardNumber)
        {
            SelectEventType(PerformanceEventType.CpsuPayoutWithRelease);
            SelectPerformanceModel(PerformanceAwardType.Banking);
            EnterFromVestBeginDate(DateTime.Now.AddYears(-15));
            EnterToVestBeginDate(DateTime.Now.AddYears(15));
            return ViewRecordsAndProcess(awardNumber);
        }

        public EquityTransactionsList CpsuPayoutWithReleaseMultiplier(string awardNumber, decimal performance)
        {
            SelectEventType(PerformanceEventType.CpsuPayoutWithRelease);
            SelectPerformanceModel(PerformanceAwardType.Multiplier);
            EnterFromVestBeginDate(DateTime.Now.AddYears(-15));
            EnterToVestBeginDate(DateTime.Now.AddYears(15));
            EnterPerformanceFactor(performance);
            return ViewRecordsAndProcess(awardNumber);
        }

        public EquityTransactionsList DeferredRelease(string awardNumber)
        {
            SelectEventType(PerformanceEventType.DeferredRelease);
            return ViewRecordsAndProcess(awardNumber);
        }
    }
}
