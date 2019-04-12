using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.PerformanceCycles
{
    public class PerformanceCyclesDetails : BaseEmPage<PerformanceCyclesDetails>
    {
        private const string PATH = "/em/Settings/Utilities/Index";
        protected static string PerfCyclesDetails(int? number) => $"/PerformanceCycles/Details/{number}";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement cycleScheduleDetailName;

        [FindsBy(How = How.Id)]
        private IWebElement performanceDetailModel;

        [FindsBy(How = How.Id)]
        private IWebElement perfcycleMeasurementDetail;

        [FindsBy(How = How.XPath, Using = "//*[contains(@id, 'appliesToPlans')]")]
        private IList<IWebElement> appliesToPlans;

        [FindsBy(How = How.CssSelector, Using = "[ng-repeat='segment in ctrl.convertedCycleSegments track by $index']")]
        private IList<IWebElement> segments;

#pragma warning restore 649
        #endregion

        protected ILoadableComponent parentPage;
        protected int? number;

        public PerformanceCyclesDetails(IWebDriver driver)
            : this(driver, null, null) { }

        public PerformanceCyclesDetails(IWebDriver driver, ILoadableComponent parentPage, int? number)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            this.number = number;
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (!driver.CurrentPathEqualsTo(PATH))
            {
                UnableToLoadMessage = "[PerformanceCyclesDetails] Path does not match";
                return false;
            }

            if (!driver.CurrentFragmentContains(PerfCyclesDetails(number)))
            {
                UnableToLoadMessage = "[PerformanceCyclesDetails] Invalid fragment";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[PerformanceCyclesDetails] Spinner is displayed";
                return false;
            }
            log.Debug("[PerformanceCyclesDetails] Loaded");
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, PerfCyclesDetails(number));
            }
        }


        public string CycleScheduleName => cycleScheduleDetailName.Value();
        public string PerformanceDetailModel => performanceDetailModel.Value();
        public string PerfcycleMeasurementDetail => perfcycleMeasurementDetail.Value();

        public IReadOnlyList<string> AppliesToPlans => appliesToPlans.Select(e => e.Value()).ToList().AsReadOnly();

        public IReadOnlyList<Segment> Segments => segments.Select(e => new Segment(e)).ToList().AsReadOnly();

        public class Segment : BaseComponent
        {

            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.XPath, Using = "//*[contains(@name, 'cycleNumber')]")]
            private IWebElement cycleNumber;

            [FindsBy(How = How.XPath, Using = "//*[contains(@name, 'metricNumber')]")]
            private IWebElement metricNumber;

            [FindsBy(How = How.XPath, Using = "//*[contains(@name, 'timePeriod')]")]
            private IWebElement timePeriod;

            [FindsBy(How = How.XPath, Using = "//*[contains(@name, 'grantedShares')]")]
            private IWebElement grantedShares;

            [FindsBy(How = How.XPath, Using = "//*[contains(@name, 'metricName')]")]
            private IWebElement metricName;

            [FindsBy(How = How.XPath, Using = "//*[contains(@name, 'segmentShares')]")]
            private IWebElement segmentShares;

            [FindsBy(How = How.XPath, Using = "//*[contains(@name, 'minFactor')]")]
            private IWebElement minFactor;

            [FindsBy(How = How.XPath, Using = "//*[contains(@name, 'maxFactor')]")]
            private IWebElement maxFactor;

#pragma warning restore 649
            #endregion

            public Segment(IWebElement container)
                : base(container)
            {
            }

            public string CycleNumber => cycleNumber.Value();
            public int CycleNumberAsInt => int.Parse(CycleNumber);
            public string MetricNumber => metricNumber.Value();
            public int MetricNumberAsInt => int.Parse(MetricNumber);
            public string TimePeriod => timePeriod.Value();
            public string GrantedShares => grantedShares.Value();
            public decimal GrantedSharesAsDecimal => decimal.Parse(GrantedShares);
            public string MetricName => metricName.Value();
            public string SegmentShares => segmentShares.Value();
            public decimal SegmentSharesAsDecimal => decimal.Parse(SegmentShares);
            public string MinFactor => minFactor.Value();
            public decimal MinFactorAsDecimal => decimal.Parse(MinFactor);
            public string MaxFactor => maxFactor.Value();
            public decimal MaxFactorAsDecimal => decimal.Parse(MaxFactor);

            public Segment EnterMinFactor(string value)
            {
                minFactor.Set(value);
                return this;
            }

            public Segment EnterMinFactor(decimal value)
            {
                return EnterMinFactor(value.ToString());
            }

            public Segment EnterMaxFactor(string value)
            {
                maxFactor.Set(value);
                return this;
            }
            public Segment EnterMaxFactor(decimal value)
            {
                return EnterMaxFactor(value.ToString());
            }
        }
    }
}
