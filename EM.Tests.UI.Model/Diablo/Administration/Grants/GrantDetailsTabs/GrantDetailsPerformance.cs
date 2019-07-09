using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;
using static EM.Tests.UI.Model.Diablo.SharedPages.UiGrid;
using System.Collections.Generic;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class GrantDetailsPerformance : BaseEmPage<GrantDetailsPerformance>
    {
        const string PATH_START = "/em/Administration/Grants/Detail/";
        const string PATH_REGEXP = "/em/Administration/Grants/Detail/[A-Z]{3,5}/[\\d]+";
        const string FRAGMENT = "/PerformanceEarning";

        public UiGrid CycleSegments { get; }
        public UiGrid MetricSegments { get; }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[options='ctrl.cycleGridOptionsWithDEU'], [options='ctrl.cycleGridOptionsWithoutDEU']")]
        IWebElement cycleSegmentsContainer;

        [FindsBy(How = How.CssSelector, Using = "[options='ctrl.metricGridOptionsWithDEU'], [options='ctrl.metricGridOptionsWithoutDEU']")]
        IWebElement metricSegmentsContainer;

        [FindsBy(How = How.Id)]
        IWebElement performanceScheduleName;

        [FindsBy(How = How.Id)]
        IWebElement minPerfFactor;

        [FindsBy(How = How.Id)]
        IWebElement maxPerfFactor;

        [FindsBy(How = How.Id)]
        IWebElement targetSharesGranted;

        [FindsBy(How = How.Id)]
        IWebElement cancelledPerfSharesEarningless;

        [FindsBy(How = How.Id)]
        IWebElement incrementalSharesBanked;

        [FindsBy(How = How.Id)]
        IWebElement actualSharesEarned;

        [FindsBy(How = How.Id)]
        IWebElement targetSharesDEU;

        [FindsBy(How = How.Id)]
        IWebElement cancelledSharesDEU;

        [FindsBy(How = How.Id)]
        IWebElement incrementalSharesDEU;

        [FindsBy(How = How.Id)]
        IWebElement actualSharesDEU;

#pragma warning restore 649
        #endregion

        readonly string type;
        readonly string id;
        readonly ILoadableComponent parentPage;
        readonly string path;

        public GrantDetailsPerformance(IWebDriver driver)
            : this(driver, null, null, null) { }

        public GrantDetailsPerformance(IWebDriver driver, string type, string id, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.type = type;
            this.id = id;
            this.parentPage = parentPage;

            if (id != null && type != null)
            {
                path = $"{PATH_START}{type}/{id}";
            }

            CycleSegments = new UiGrid(driver, cycleSegmentsContainer);
            MetricSegments = new UiGrid(driver, metricSegmentsContainer);
        }

        public GrantDetailsPerformance(IWebDriver driver, AwardType type, int id, ILoadableComponent parentPage)
            : this(driver, type.GetDescription(), id.ToString(), parentPage)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (path != null) this.PathEqual(path);
            else this.PathMatch(PATH_REGEXP);

            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(performanceScheduleName);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[GrantDetailsPerformance] Spinner is displayed";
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

        public GrantDetailsPerformance EnterMinPerfFactor(string value)
        {
            minPerfFactor.Set(value);
            return this;
        }

        public GrantDetailsPerformance EnterMinPerfFactor(decimal value)
        {
            return EnterMinPerfFactor(value.ToString());
        }

        public GrantDetailsPerformance EnterMaxPerfFactor(string value)
        {
            maxPerfFactor.Set(value);
            return this;
        }

        public GrantDetailsPerformance EnterMaxPerfFactor(decimal value)
        {
            return EnterMaxPerfFactor(value.ToString());
        }

        public string PerformanceScheduleName => performanceScheduleName.Value();
        public string MinPerfFactor => minPerfFactor.Value();
        public string MaxPerfFactor => maxPerfFactor.Value();
        public string TargetSharesGranted => targetSharesGranted.Value();

        [Obsolete]
        public int TargetSharesGrantedAsInt => int.Parse(TargetSharesGranted);
        public decimal TargetSharesGrantedAsDecimal => decimal.Parse(TargetSharesGranted);
        public string CancelledShares => cancelledPerfSharesEarningless.Value();

        [Obsolete]
        public int CancelledSharesAsInt => int.Parse(CancelledShares);
        public decimal CancelledSharesAsDecimal => decimal.Parse(CancelledShares);
        public string IncrementalShares => incrementalSharesBanked.Value();

        [Obsolete]
        public int IncrementalSharesAsInt => int.Parse(IncrementalShares);
        public decimal IncrementalSharesAsDecimal => decimal.Parse(IncrementalShares);
        public string ActualSharesEarned => actualSharesEarned.Value();

        [Obsolete]
        public int ActualSharesEarnedAsInt => int.Parse(ActualSharesEarned);
        public decimal ActualSharesEarnedAsDecimal => decimal.Parse(ActualSharesEarned);
        public string GrantedDEU => targetSharesDEU.Value();
        public string CancelledDEU => cancelledSharesDEU.Value();
        public string IncrementalDEU => incrementalSharesDEU.Value();
        public string ActualDEU => actualSharesDEU.Value();

        public IList<PerformanceCycleSegmentRow> CycleSegmentRows => CycleSegments.GetRows((h, e) => new PerformanceCycleSegmentRow(h, e));
        public IList<PerformanceMetricSegmentRow> MetricSegmentRows => MetricSegments.GetRows((h, e) => new PerformanceMetricSegmentRow(h, e));

        public class PerformanceCycleSegmentRow : UiGridRow
        {
            [GridField("Cycle Number")]
            public decimal? CycleNumber { get; set; }
            [GridField("Cycle Begin Date")]
            public DateTime? CycleBeginDate { get; set; }
            [GridField("Cycle End Date")]
            public DateTime? CycleEndDate { get; set; }
            [GridField("Vesting Date")]
            public DateTime? VestingDate { get; set; }
            [GridField("Cycle Length")]
            public string CycleLength { get; set; }
            [GridField("% of Granted Shares")]
            public decimal? PercentOfGrantedShares { get; set; }
            [GridField("Cycle Target Shares")]
            public decimal? CycleTargetShares { get; set; }
            [GridField("Cycle Shares Cancelled")]
            public decimal? CycleSharesCancelled { get; set; }
            [GridField("Cycle Incremental Shares")]
            public decimal? CycleIncrementalShares { get; set; }
            [GridField("Banked Shares For Cycle")]
            public decimal? BankedSharesForCycle { get; set; }
            [GridField("Cycle Target DEUs")]
            public decimal? CycleTargetDeus { get; set; }
            [GridField("Cycle DEUs Cancelled")]
            public decimal? CycleDeusCancelled { get; set; }
            [GridField("Cycle Incremental DEUs")]
            public decimal? CycleIncrementalDeus { get; set; }
            [GridField("Banked DEUs for Cycle")]
            public decimal? BankedDeusForCycle { get; set; }
            [GridField("Accounting Effective Date")]
            public DateTime? AccountingEffectiveDate { get; set; }

            public PerformanceCycleSegmentRow(IEnumerable<string> headers, IWebElement element)
                : base(headers, element)
            { }

            public ConfirmDialog ClickExpectingDialog()
            {
                ClickRow();
                return new ConfirmDialog(((IWebElement)context).GetDriver()).Load();
            }

            public AccountingEffectiveDateModal ClickAndConfirm()
            {
                ClickExpectingDialog().ClickOk();
                return new AccountingEffectiveDateModal(((IWebElement)context).GetDriver()).Load();
            }
        }

        public class PerformanceMetricSegmentRow : UiGridRow
        {
            [GridField("Cycle Number")]
            public decimal? CycleNumber { get; set; }
            [GridField("Metric Number")]
            public decimal? MetricNumber { get; set; }
            [GridField("Metric Name")]
            public string MetricName { get; set; }
            [GridField("% of Cycles Segment Shares")]
            public decimal? PercentOfCyclesSegmentShares { get; set; }
            [GridField("Min. Perf. Factor")]
            public decimal? MinPerfFactor { get; set; }
            [GridField("Max. Perf. Factor")]
            public decimal? MaxPerfFactor { get; set; }
            [GridField("Metric Target Shares")]
            public decimal? MetricTargetShares { get; set; }
            [GridField("Metric Cancelled Shares")]
            public decimal? MetricCancelledShares { get; set; }
            [GridField("Metric Incremental Shares")]
            public decimal? MetricIncrementalShares { get; set; }
            [GridField("Actual Perf. Factor")]
            public decimal? ActualPerfFactor { get; set; }
            [GridField("Metric Target DEUs")]
            public decimal? MetricTargetDeus { get; set; }
            [GridField("Metric Cancelled DEUs")]
            public decimal? MetricCancelledDeus { get; set; }
            [GridField("Metric Incremental DEUs")]
            public decimal? MetricIncrementalDeus { get; set; }
            [GridField("Date Processed (blank = not processed)")]
            public DateTime? DateProcessed { get; set; }

            public PerformanceMetricSegmentRow(IEnumerable<string> headers, IWebElement element)
                : base(headers, element)
            { }
        }
    }
}