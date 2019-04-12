using EM.BusinessLogic.Common.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.PerformanceCycles
{
    public class NewPerformanceCycle : BaseEmPage<NewPerformanceCycle>
    {
        const string PATH = "/em/Settings/Utilities/Index";
        const string FRAGMENT = "/PerformanceCycles/NewPerfcycle";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement plans;

        [FindsBy(How = How.Id)]
        IWebElement scheduleName;

        [FindsBy(How = How.Id)]
        IWebElement cycleMeasurement;

        [FindsBy(How = How.Id)]
        IWebElement perfcycleStartDate;

        [FindsBy(How = How.Id)]
        IWebElement perfcycleStartDateInput;

        [FindsBy(How = How.Id)]
        IWebElement quantity;

        [FindsBy(How = How.Id)]
        IWebElement cycleUnit;

        [FindsBy(How = How.Id)]
        IWebElement cyclePercentage;

        [FindsBy(How = How.CssSelector, Using = "button[ng-click='ctrl.addCycles()']")]
        IWebElement addCycles;

        [FindsBy(How = How.Id)]
        IWebElement metricName;

        [FindsBy(How = How.Id)]
        IWebElement metricPercentage;

        [FindsBy(How = How.Id)]
        IWebElement minFactor;

        [FindsBy(How = How.Id)]
        IWebElement maxFactor;

        [FindsBy(How = How.CssSelector, Using = "button[ng-click='ctrl.addMetric()']")]
        IWebElement addMetric;

#pragma warning restore 649
        #endregion

        ILoadableComponent parentPage;

        public NewPerformanceCycle(IWebDriver driver) : this(driver, null) { }

        public NewPerformanceCycle(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[NewPerformanceCycle] Spinner is displayed";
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

        public string ScheduleName => scheduleName.Value();
        public string MinFactor => minFactor.Value();
        public string MaxFactor => maxFactor.Value();
        public string Quantity => quantity.Value();
        public string StartDate => perfcycleStartDateInput.Value();
        public string CyclePercentage => cyclePercentage.Value();
        public string CycleUnit => cycleUnit.Value();
        public string MetricName => metricName.Value();
        public string MetricPercentage => metricPercentage.Value();
        public CheckboxElement CycleMeasurement => new CheckboxElement(cycleMeasurement);
        public CheckboxElement PerfcycleStartDate => new CheckboxElement(perfcycleStartDate);


        public NewPerformanceCycle EnterScheduleName(string value)
        {
            scheduleName.Set(value);
            return this;
        }

        public NewPerformanceCycle EnterMinFactor(string value)
        {
            minFactor.Set(value);
            return this;
        }

        public NewPerformanceCycle EnterMinFactor(decimal value)
        {
            return EnterMinFactor(value.ToString());
        }

        public NewPerformanceCycle EnterMaxFactor(string value)
        {
            maxFactor.Set(value);
            return this;
        }

        public NewPerformanceCycle EnterMaxFactor(decimal value)
        {
            return EnterMaxFactor(value.ToString());
        }

        public NewPerformanceCycle EnterQuantity(string value)
        {
            quantity.Set(value);
            return this;
        }

        public NewPerformanceCycle EnterQuantity(int value)
        {
            return EnterQuantity(value.ToString());
        }

        public NewPerformanceCycle EnterStartDate(string value)
        {
            perfcycleStartDateInput.Set(value);
            return this;
        }

        public NewPerformanceCycle EnterStartDate(DateTime value)
        {
            return EnterStartDate(DiabloHelper.Date(value));
        }

        public NewPerformanceCycle EnterCyclePercentage(string value)
        {
            cyclePercentage.Set(value);
            return this;
        }

        public NewPerformanceCycle EnterCyclePercentage(decimal value)
        {
            return EnterCyclePercentage(value.ToString());
        }

        public NewPerformanceCycle SelectCycleUnit(string value)
        {
            cycleUnit.Set(value);
            return this;
        }

        public NewPerformanceCycle SelectCycleUnit(CommonDateType value)
        {
            switch (value)
            {
                case CommonDateType.Days: return SelectCycleUnit("Day(s)");
                case CommonDateType.Months: return SelectCycleUnit("Month(s)");
                case CommonDateType.Quarters: return SelectCycleUnit("Quarter(s)");
                case CommonDateType.Years: return SelectCycleUnit("Year(s)");
                default: throw new InvalidOperationException();
            }
        }

        public NewPerformanceCycle EnterMetricName(string value)
        {
            metricName.Set(value);
            return this;
        }

        public NewPerformanceCycle EnterMetricPercentage(string value)
        {
            metricPercentage.Set(value);
            return this;
        }

        public NewPerformanceCycle EnterMetricPercentage(decimal value)
        {
            return EnterMetricPercentage(value.ToString());
        }


        public NewPerformanceCycle SelectPlan(params string[] values)
        {
            new MultiSelectPopup(plans).Load().SelectByText(values);
            scheduleName.ClickOnceReady();
            return this;
        }

        public NewPerformanceCycle AddSegment()
        {
            addCycles.Click();
            return this;
        }

        public NewPerformanceCycle AddSegment(int quantity, CommonDateType unit, decimal percentage)
        {
            EnterQuantity(quantity);
            SelectCycleUnit(unit);
            EnterCyclePercentage(percentage);
            return AddSegment();
        }

        /// <summary>
        /// Adds a new Performance Cycle Segment to the Schedule
        /// </summary>
        /// <param name="quantity"></param>
        /// <param name="unit"></param>
        /// <param name="percentage"></param>
        public NewPerformanceCycle AddSegment(string quantity, string unit, string percentage)
        {
            EnterQuantity(quantity);
            SelectCycleUnit(unit);
            EnterCyclePercentage(percentage);
            return AddSegment();
        }

        public NewPerformanceCycle AddMetric()
        {
            addMetric.Click();
            return this;
        }

        public NewPerformanceCycle AddMetric(string metricName, decimal parcentage, decimal minFactor, decimal maxFactor)
        {
            EnterMetricName(metricName);
            EnterMetricPercentage(parcentage);
            EnterMinFactor(minFactor);
            EnterMaxFactor(maxFactor);
            return AddMetric();
        }

        /// <summary>
        /// Adds a set of new Performance Metric Parameters to the schedule
        /// </summary>
        /// <param name="name">Performance Metric name</param>
        /// <param name="percentage">Performance Metric percentage shares</param>
        /// <param name="min">Minimum performance factor</param>
        /// <param name="max">Maximum performance factor</param>
        public NewPerformanceCycle AddMetric(string name, string percentage, string min, string max)
        {
            EnterMetricName(name);
            EnterMetricPercentage(percentage);
            EnterMinFactor(min);
            EnterMaxFactor(max);
            return AddMetric();
        }

        public NewPerformanceCycle SetCycleStartDate(string strDate)
        {
            PerfcycleStartDate.Select();
            EnterStartDate(strDate);
            return this;
        }
    }
}
