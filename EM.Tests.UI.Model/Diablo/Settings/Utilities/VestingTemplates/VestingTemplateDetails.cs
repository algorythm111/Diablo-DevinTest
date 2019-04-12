using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.VestingTemplates
{
    public class VestingTemplateDetails : BaseEmPage<VestingTemplateDetails>
    {
        private const string PATH = "/em/Settings/Utilities/Index";
        private const string FRAGMENT = "/VestingSchedules/Details/";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-if='!ctrl.templateSvc.isNewTemplate']")] // details
        [FindsBy(How = How.CssSelector, Using = "[ng-if='ctrl.templateSvc.isNewTemplate']")]  // new template
        private IWebElement titleName;

        [FindsBy(How = How.Id)]
        private IWebElement scheduleName;

        [FindsBy(How = How.Id)]
        private IWebElement description;

        [FindsBy(How = How.Id)]
        private IWebElement isDefault;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'vestingTemplateSegments')]")]
        private IList<IWebElement> segmentElements;

        [FindsBy(How = How.Id)]
        private IWebElement totalpercentage;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        private readonly string id;
        private readonly string fragment;

        public VestingTemplateDetailsActions Actions { get; private set; }

        public VestingTemplateDetails(IWebDriver driver)
            : this(driver, null, null) { }

        public VestingTemplateDetails(IWebDriver driver, ILoadableComponent parentPage, string id)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            this.id = id;

            fragment = (id == null) ? FRAGMENT : FRAGMENT + id;

            Actions = new VestingTemplateDetailsActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            FragmentContains(fragment);
            ElementDisplayed(scheduleName);
            ElementDisplayed(titleName);
            EnsureSpinnerInactive();

            if (string.IsNullOrWhiteSpace(TitleName))
            {
                SetUnableToLoadMessageAndThrow("string.IsNullOrWhiteSpace(TitleName)");
            }

            if (!Segments.Any() || !Segments.First().Units.Any() || !Segments.First().Frequencies.Any())
            {
                SetUnableToLoadMessageAndThrow("!Segments.Any() || !Segments.First().Units.Any() || !Segments.First().Frequencies.Any()");
            }

            // DiabloHelper.WaitForPendingRequestsAndDigestCycle(driver, TimeSpan.FromSeconds(10));

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();

                // New Vesting Schedule Page wont load when Details page is opened. 
                // Load Dashboard as a workaround.
                new DashboardPage(driver, parentPage).Load();
                driver.Open(PATH, fragment);
            }
        }

        public bool TemplateNameFlagged => DiabloHelper.IsInvalid(scheduleName);
        public string TitleName => titleName.Value();
        public string TemplateName => scheduleName.Value();
        public string Description => description.Value();
        public string Total => totalpercentage.Value();

        public CheckboxElement UseAsDefault => new CheckboxElement(isDefault);

        public VestingTemplateDetails EnterTemplateName(string value)
        {
            scheduleName.Set(value);
            return this;
        }

        public VestingTemplateDetails EnterDescription(string value)
        {
            description.Set(value);
            return this;
        }

        public VestingTemplateDetails Add(int number, CommonDateType unit, VestFrequency freqency, decimal percentage)
        {
            var segment = Segments.Last();
            segment.EnterNumber(number.ToString());
            segment.SelectUnit(unit);
            segment.SelectFrequency(freqency);
            segment.EnterVestingPercent(percentage.ToString());
            return this;
        }

        public IReadOnlyList<Item> Segments => segmentElements.Select(e => new Item(e)).ToList().AsReadOnly();

        public class Item : BaseComponent
        {

            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'segmentNumber')]")]
            private IWebElement segmentNumber;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'periodicUnits')]")]
            private IWebElement periodicUnits;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'unit')]")]
            private IWebElement unit;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'frequency')]")]
            private IWebElement frequency;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'vestingPercent')]")]
            private IWebElement vestingPercent;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'deleteSegment')]")]
            private IWebElement deleteSegment;

#pragma warning restore 649
            #endregion

            private readonly IWebElement element;

            public Item(IWebElement element)
                : base(element)
            {
                this.element = element;
            }

            public Item Click()
            {
                vestingPercent.Click();
                return this;
            }

            public bool UnitsFlagged => DiabloHelper.IsInvalid(unit);
            public bool FrequencyFlagged => DiabloHelper.IsInvalid(frequency);


            public string SegmentNumber => segmentNumber.Value();

            public string PeriodicUnits => periodicUnits.Value();

            public int PeriodicUnitsAsInt => int.Parse(PeriodicUnits);

            public string Unit => unit.Value();
            public IReadOnlyList<string> Units => unit.Values();
            public CommonDateType UnitAsCommonDateType => Unit.GetValueFromDescription<CommonDateType>();

            public string Frequency => frequency.Value();
            public IReadOnlyList<string> Frequencies => frequency.Values();
            public VestFrequency FrequencyAsVestFrequency => Frequency.GetValueFromDescription<VestFrequency>();

            public string VestingPercent => vestingPercent.Value();

            public int VestingPercentAsInt => int.Parse(VestingPercent);

            public Item EnterNumber(string value)
            {
                periodicUnits.Set(value);
                return this;
            }

            public Item EnterNumber(int value)
            {
                return EnterNumber(value.ToString());
            }

            public Item SelectUnit(string value)
            {
                unit.Set(value);
                return this;
            }

            public Item SelectUnit(CommonDateType value)
            {
                return SelectUnit(value.GetDescription());
            }

            public Item SelectFrequency(string value)
            {
                frequency.Set(value);
                return this;
            }

            public Item SelectFrequency(VestFrequency value)
            {
                return SelectFrequency(value.GetDescription());
            }

            public Item EnterVestingPercent(string value)
            {
                vestingPercent.Set(value);
                return this;
            }

            public void Delete()
            {
                deleteSegment.Click();
            }
        }
    }
}
