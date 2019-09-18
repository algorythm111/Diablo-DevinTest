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
            public decimal? CycleNumber => Cell("Cycle Number").AsDecimal;
            public DateTime? CycleBeginDate => Cell("Cycle Begin Date").AsDate;
            public DateTime? CycleEndDate => Cell("Cycle End Date").AsDate;
            public DateTime? VestingDate => Cell("Vesting Date").AsDate;
            public string CycleLength => Cell("Cycle Length").AsString;
            public decimal? PercentOfGrantedShares => Cell("% of Granted Shares").AsDecimal;
            public decimal? CycleTargetShares => Cell("Cycle Target Shares").AsDecimal;
            public decimal? CycleSharesCancelled => Cell("Cycle Shares Cancelled").AsDecimal;
            public decimal? CycleIncrementalShares => Cell("Cycle Incremental Shares").AsDecimal;
            public decimal? BankedSharesForCycle => Cell("Banked Shares For Cycle").AsDecimal;
            public decimal? CycleTargetDeus => Cell("Cycle Target DEUs").AsDecimal;
            public decimal? CycleDeusCancelled => Cell("Cycle DEUs Cancelled").AsDecimal;
            public decimal? CycleIncrementalDeus => Cell("Cycle Incremental DEUs").AsDecimal;
            public decimal? BankedDeusForCycle => Cell("Banked DEUs for Cycle").AsDecimal;
            public DateTime? AccountingEffectiveDate => Cell("Accounting Effective Date").AsDate;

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
            public decimal? CycleNumber => Cell("Cycle Number").AsDecimal;
            public decimal? MetricNumber => Cell("Metric Number").AsDecimal;
            public string MetricName => Cell("Metric Name").AsString;
            public decimal? PercentOfCyclesSegmentShares => Cell("% of Cycles Segment Shares").AsDecimal;
            public decimal? MinPerfFactor => Cell("Min. Perf. Factor").AsDecimal;
            public decimal? MaxPerfFactor => Cell("Max. Perf. Factor").AsDecimal;
            public decimal? MetricTargetShares => Cell("Metric Target Shares").AsDecimal;
            public decimal? MetricCancelledShares => Cell("Metric Cancelled Shares").AsDecimal;
            public decimal? MetricIncrementalShares => Cell("Metric Incremental Shares").AsDecimal;
            public decimal? ActualPerfFactor => Cell("Actual Perf. Factor").AsDecimal;
            public decimal? MetricTargetDeus => Cell("Metric Target DEUs").AsDecimal;
            public decimal? MetricCancelledDeus => Cell("Metric Cancelled DEUs").AsDecimal;
            public decimal? MetricIncrementalDeus => Cell("Metric Incremental DEUs").AsDecimal;
            public DateTime? DateProcessed => Cell("Date Processed (blank = not processed)").AsDate;

            public PerformanceMetricSegmentRow(IEnumerable<string> headers, IWebElement element)
                : base(headers, element)
            { }
        }
    }
}