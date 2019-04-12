using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs
{
    public class PlanDetailsFmv : BaseEmPage<PlanDetailsFmv>
    {
        private const string PATH = "/em/Settings/Plan/Detail";
        private const string FRAGMENT = "/FMV";
        private readonly ILoadableComponent parentPage;
        private readonly int? planId;

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".card-body > div > .col-sm-3:nth-child(1)")]
        private IWebElement optionsSsarHeader1;

        [FindsBy(How = How.CssSelector, Using = ".card-body > div > .col-sm-3:nth-child(2)")]
        private IWebElement optionsSsarHeader2;

        [FindsBy(How = How.CssSelector, Using = ".card-body > div > .col-sm-3:nth-child(3)")]
        private IWebElement optionsSsarHeader3;

        [FindsBy(How = How.CssSelector, Using = ".card-body > div > .col-sm-3:nth-child(4)")]
        private IWebElement optionsSsarHeader4;

        [FindsBy(How = How.CssSelector, Using = ".card-body > div:nth-child(9) > .col-sm-3:nth-child(1)")]
        private IWebElement rsHeader1;

        [FindsBy(How = How.CssSelector, Using = ".card-body > div:nth-child(9) > .col-sm-3:nth-child(2)")]
        private IWebElement rsHeader2;

        [FindsBy(How = How.CssSelector, Using = ".card-body > div:nth-child(9) > .col-sm-3:nth-child(3)")]
        private IWebElement rsHeader3;

        [FindsBy(How = How.CssSelector, Using = ".card-body > div:nth-child(9) > .col-sm-3:nth-child(4)")]
        private IWebElement rsHeader4;

        [FindsBy(How = How.XPath, Using = "//div[contains(@ng-repeat, 'fmv in ctrl.planService.planFMVDefinitions')]")]
        private IList<IWebElement> Records;

        [FindsBy(How = How.Id, Using = "planDetail.useSalePriceToCalcTaxablecompForSellAll")]
        private IWebElement sellAll;

        [FindsBy(How = How.Id, Using = "planDetail.useSalePriceToCalcTaxablecompForSellToCover")]
        private IWebElement sellToCover;

#pragma warning restore 649
        #endregion

        public PlanDetailsActions Actions { get; }

        public PlanDetailsFmv(IWebDriver driver) : this(driver, null, null) { }

        public PlanDetailsFmv(IWebDriver driver, int? planId, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.planId = planId;
            Actions = new PlanDetailsActions(driver);
        }

        private string getPath()
        {
            if (planId == null) return PATH;
            return $"{PATH}/{planId}";
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathContains(PATH);
            FragmentEqual(FRAGMENT);
            EnsureSpinnerInactive();

            if (Records.Count < 1)
            {
                SetUnableToLoadMessageAndThrow("data is not displayed");
            }

            if (planId != null && Id != planId)
            {
                SetUnableToLoadMessageAndThrow("Invalid planId");
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(getPath(), FRAGMENT);
            }
        }

        [Obsolete("Use SellAll")]
        public bool NqsoSellAll
        {
            get { return sellAll.Selected; }
            set
            {
                var b = new RadioButton(sellAll);
                if (value) b.Select();
                else b.Deselect();
            }
        }

        [Obsolete("Use SellToCover")]
        public bool NqsoSellToCover
        {
            get { return sellToCover.Selected; }
            set
            {
                var b = new RadioButton(sellToCover);
                if (value) b.Select();
                else b.Deselect();
            }
        }

        public string OptionsSsarHeader1 => optionsSsarHeader1.Value();
        public string OptionsSsarHeader2 => optionsSsarHeader2.Value();
        public string OptionsSsarHeader3 => optionsSsarHeader3.Value();
        public string OptionsSsarHeader4 => optionsSsarHeader4.Value();
        public string RsHeader1 => rsHeader1.Value();
        public string RsHeader2 => rsHeader2.Value();
        public string RsHeader3 => rsHeader3.Value();
        public string RsHeader4 => rsHeader4.Value();

        public CheckboxElement SellAll => new CheckboxElement(sellAll);
        public CheckboxElement SellToCover => new CheckboxElement(sellToCover);

        public IReadOnlyList<Record> Items => Records.Select(e => new Record(e, driver)).ToList().AsReadOnly();

        public class Record : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "label")]
            private IWebElement label;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='fmv.basis']")]
            private IWebElement basis;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='fmv.priceDay']")]
            private IWebElement priceDay;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='fmv.exchangeClosedRule']")]
            private IWebElement exchangeClosedRule;

#pragma warning restore 649
            #endregion

            private readonly IWebDriver driver;
            private readonly IWebElement container;

            public Record(IWebElement container, IWebDriver driver)
                : base(container)
            {
                this.container = container;
                this.driver = driver;
            }

            private static readonly Regex fairMarketValueCategoryRegex = new Regex(@"(?<=fairMarketValueCategory:\s\')([A-Za-z\s]+)(?=\')");

            public string FairMarketValueCategoryAsString =>
                fairMarketValueCategoryRegex.Match(container.GetAttribute("ng-repeat")).Value;

            public FairMarketValueCategory FairMarketValueCategory =>
                FairMarketValueCategoryAsString.GetValueFromDescription<FairMarketValueCategory>();

            public string Label => label.Value();
            public string Basis => basis.Value();
            public string PriceDay => priceDay.Value();
            public string ExchangeClosedRule => exchangeClosedRule.Value();

            public Record SelectBasis(string value)
            {
                basis.Set(value);
                return this;
            }

            public Record SelectBasis(FMVBasis value)
            {
                return SelectBasis(value.GetDescription());
            }

            public Record SelectPriceDay(string value)
            {
                priceDay.Set(value);
                return this;
            }

            public Record SelectPriceDay(PriceDay value)
            {
                return SelectPriceDay(value.GetDescription());
            }

            public Record SelectExchangeClosedRule(string value)
            {
                exchangeClosedRule.Set(value);
                return this;
            }

            public Record SelectExchangeClosedRule(ExchangeClosedRule value)
            {
                return SelectExchangeClosedRule(value.GetDescription());
            }

            public Record Select(FMVBasis basis, PriceDay priceDay, ExchangeClosedRule exchangeClosedRule)
            {
                SelectBasis(basis);
                SelectPriceDay(priceDay);
                return SelectExchangeClosedRule(exchangeClosedRule);
            }
        }
    }
}
