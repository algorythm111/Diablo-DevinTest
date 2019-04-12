using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Company
{
    public class CompanyBrokers : BaseEmPage<CompanyBrokers>
    {
        private const string PATH = "/em/Settings/Company/Index";
        private const string FRAGMENT = "/BrokerList";

        #region Elements
#pragma warning disable 649

        // Broker List
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.companySvc.removeSelectedBrokers()']")]
        private IWebElement removeSelectedBrokers;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addNewBrokerTable()']")]
        private IWebElement addNewBrokerTable;


        [FindsBy(How = How.Id)]
        private IWebElement brokerAddition;

        [FindsBy(How = How.Id)]
        private IWebElement brokerSelected;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addBrokerToCompany()']")]
        private IWebElement addSelectedBroker;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.companySvc.removeSelectedBrokers()']")]
        private IWebElement removeSelected;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addNewBrokerTable()']")]
        private IWebElement addBroker;

        [FindsBy(How = How.CssSelector, Using = "div.form table.table-condensed.table-striped.table-bordered [ng-repeat-start='broker in ctrl.companySvc.options.companybrokers']")]
        private IList<IWebElement> brokers;


        // FIX Exercise Settings
        [FindsBy(How = How.Id)]
        private IWebElement companyAttestation;

        [FindsBy(How = How.Id)]
        private IWebElement allowElectionSDSFixOrdersWhenExchClosed;

        [FindsBy(How = How.Id)]
        private IWebElement exerciseDateNonSaleMarketClosedRule;

        [FindsBy(How = How.Id)]
        private IWebElement sale_RequireSOAReleaseForSettlement;

        [FindsBy(How = How.Id)]
        private IWebElement nonSale_RequireSOAReleaseForSettlement;

        [FindsBy(How = How.Id)]
        private IWebElement sale_MinTransactionSpreadAmt;

        [FindsBy(How = How.Id)]
        private IWebElement nonSale_MinTransactionSpreadAmt;

        [FindsBy(How = How.Id)]
        private IWebElement sale_MinSaleProceedsAmt;


        // Company Transaction Details(settings managed by Broker)
        [FindsBy(How = How.Id)]
        private IWebElement brokerCompanies;

        [FindsBy(How = How.Id)]
        private IWebElement maxValueAllowedSoldSharesFIX;

        [FindsBy(How = How.Id)]
        private IWebElement dwacRequestTiming;

        [FindsBy(How = How.Id)]
        private IWebElement dwacNumber;

        [FindsBy(How = How.Id)]
        private IWebElement dwacEligible;

        [FindsBy(How = How.Id)]
        private IWebElement minCommissionAmount;

        [FindsBy(How = How.Id)]
        private IWebElement maxCommissionAmount;

        [FindsBy(How = How.Id)]
        private IWebElement calculateSFCSection31FCC;

        [FindsBy(How = How.Id)]
        private IWebElement gtcOrdersSupported;

        [FindsBy(How = How.Id)]
        private IWebElement gtcOrderDays;

        [FindsBy(How = How.Id)]
        private IWebElement gtcOrderMonths;

        [FindsBy(How = How.Id)]
        private IWebElement dayLimitOrdersSupported;

        [FindsBy(How = How.Id)]
        private IWebElement chargeForSameDaySale;

        [FindsBy(How = How.Id)]
        private IWebElement chargeForNonSameDaySale;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        public CompanyActions Actions { get; }

        public CompanyBrokers(IWebDriver driver)
            : this(driver, null) { }

        public CompanyBrokers(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Actions = new CompanyActions(driver);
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
            this.ElementDisplayed(brokerCompanies);
            EnsureSpinnerInactive();
            return true;
        }

        // Broker List
        public bool RemoveSelectedDisplayed => removeSelectedBrokers.IsDisplayed();
        public bool AddBrokerDisplayed => addNewBrokerTable.IsDisplayed();

        public IReadOnlyList<BrokerRecord> Brokers => brokers.Select(e => new BrokerRecord(e)).ToList().AsReadOnly();

        public CompanyBrokers SelectBroker(string value)
        {
            brokerSelected.Set(value);
            return this;
        }

        public string SelectedBroker => brokerSelected.Value();

        public CompanyBrokers AddRecordClick()
        {
            addBroker.ClickOnceReady();
            brokerAddition.WaitDisplayed();
            return this;
        }

        public CompanyBrokers RemoveSelected()
        {
            removeSelected.Click();
            return this;
        }

        public CompanyBrokers AddBroker()
        {
            addSelectedBroker.Click();
            return new CompanyBrokers(driver).Load();
        }

        public CompanyBrokers AddBroker(string value)
        {
            AddRecordClick();
            SelectBroker(value);
            return AddBroker();
        }

        public CompanyBrokers EnterSaleMinTransactionSpreadAmt(string value)
        {
            sale_MinTransactionSpreadAmt.Set(value);
            return this;
        }

        public CompanyBrokers EnterNonSaleMinTransactionSpreadAmt(string value)
        {
            nonSale_MinTransactionSpreadAmt.Set(value);
            return this;
        }

        public CompanyBrokers EnterSaleMinSaleProceedsAmt(string value)
        {
            sale_MinSaleProceedsAmt.Set(value);
            return this;
        }

        public CompanyBrokers EnterSaleMinTransactionSpreadAmt(decimal value) => EnterSaleMinTransactionSpreadAmt(value.ToString());
        public CompanyBrokers EnterNonSaleMinTransactionSpreadAmt(decimal value) => EnterNonSaleMinTransactionSpreadAmt(value.ToString());
        public CompanyBrokers EnterSaleMinSaleProceedsAmt(decimal value) => EnterSaleMinSaleProceedsAmt(value.ToString());

        public class BrokerRecord : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.Name, Using = "brokerId")]
            private IWebElement brokerSelect;

            [FindsBy(How = How.CssSelector, Using = ".vertical-align-middle.ng-binding")]
            private IWebElement brokerName;

            [FindsBy(How = How.Name, Using = "dbns-defaultNon16")]
            private IWebElement defaultNon16Sec;

            [FindsBy(How = How.Name, Using = "dbs-default16")]
            private IWebElement default16Sec;

            [FindsBy(How = How.Name, Using = "fbns-fixNon16")]
            private IWebElement fixNon16Sec;

            [FindsBy(How = How.Name, Using = "fbs-fix16")]
            private IWebElement fix16Sec;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='broker.nonSection16FAFacilitatesSDS']")]
            private IWebElement sdsNon16Sec;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='broker.section16FAFacilitatesSDS']")]
            private IWebElement sds16Sec;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='broker.nonSection16FAFacilitatesNonSDS']")]
            private IWebElement nonSdsNon16Sec;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='broker.section16FAFacilitatesNonSDS']")]
            private IWebElement nonSds16Sec;

#pragma warning restore 649
            #endregion

            private readonly IWebElement container;

            public BrokerRecord(IWebElement container)
                : base(container)
            {
                this.container = container;
            }

            public string BrokerName => brokerName.Text;
            public CheckboxElement Checkbox => new CheckboxElement(brokerSelect);
            public CheckboxElement DefaultBrokerNon16Sec => new CheckboxElement(defaultNon16Sec);
            public CheckboxElement DefaultBroker16Sec => new CheckboxElement(default16Sec);
            public CheckboxElement FixTransactionBrokerNon16Sec => new CheckboxElement(fixNon16Sec);
            public CheckboxElement FixTransactionBroker16Sec => new CheckboxElement(fix16Sec);
            public CheckboxElement FaSdsNon16Sec => new CheckboxElement(sdsNon16Sec);
            public CheckboxElement FaSds16Sec => new CheckboxElement(sds16Sec);
            public CheckboxElement FaNonSdsNon16Sec => new CheckboxElement(nonSdsNon16Sec);
            public CheckboxElement FaNonSds16Sec => new CheckboxElement(nonSds16Sec);


            public bool BrokerSelected { get { return brokerSelect.Selected; } set { if (value) new RadioButton(brokerSelect).Select(); else new RadioButton(brokerSelect).Deselect(); } }
            public bool DefaultNon16Sec { get { return defaultNon16Sec.Selected; } set { if (value) new RadioButton(defaultNon16Sec).Select(); else new RadioButton(defaultNon16Sec).Deselect(); } }
            public bool Default16Sec { get { return default16Sec.Selected; } set { if (value) new RadioButton(default16Sec).Select(); else new RadioButton(default16Sec).Deselect(); } }
            public bool FixNon16Sec { get { return fixNon16Sec.Selected; } set { if (value) new RadioButton(fixNon16Sec).Select(); else new RadioButton(fixNon16Sec).Deselect(); } }
            public bool Fix16Sec { get { return fix16Sec.Selected; } set { if (value) new RadioButton(fix16Sec).Select(); else new RadioButton(fix16Sec).Deselect(); } }
            public bool SdsNon16Sec { get { return sdsNon16Sec.Selected; } set { if (value) new RadioButton(sdsNon16Sec).Select(); else new RadioButton(sdsNon16Sec).Deselect(); } }
            public bool Sds16Sec { get { return sds16Sec.Selected; } set { if (value) new RadioButton(sds16Sec).Select(); else new RadioButton(sds16Sec).Deselect(); } }
            public bool NonSdsNon16Sec { get { return nonSdsNon16Sec.Selected; } set { if (value) new RadioButton(nonSdsNon16Sec).Select(); else new RadioButton(nonSdsNon16Sec).Deselect(); } }
            public bool NonSds16Sec { get { return nonSds16Sec.Selected; } set { if (value) new RadioButton(nonSds16Sec).Select(); else new RadioButton(nonSds16Sec).Deselect(); } }
        }

        // FIX Exercise Settings
        public SelectElement ExerciseDateNonSaleMarketClosedRule => new SelectElement(exerciseDateNonSaleMarketClosedRule);
        public CheckboxElement CompanyAttestation => new CheckboxElement(companyAttestation);
        public CheckboxElement AllowElectionSDSFixOrdersWhenExchClosed => new CheckboxElement(allowElectionSDSFixOrdersWhenExchClosed);
        public CheckboxElement SaleRequireSOAReleaseForSettlement => new CheckboxElement(sale_RequireSOAReleaseForSettlement);
        public CheckboxElement NonSaleRequireSOAReleaseForSettlement => new CheckboxElement(nonSale_RequireSOAReleaseForSettlement);
        public string SaleMinTransactionSpreadAmt => sale_MinTransactionSpreadAmt.Value();
        public string NonSaleMinTransactionSpreadAmt => nonSale_MinTransactionSpreadAmt.Value();
        public string SaleMinSaleProceedsAmt => sale_MinSaleProceedsAmt.Value();
        public decimal SaleMinTransactionSpreadAmtAsDecimal => decimal.Parse(SaleMinTransactionSpreadAmt);
        public decimal NonSaleMinTransactionSpreadAmtAsDecimal => decimal.Parse(NonSaleMinTransactionSpreadAmt);
        public decimal SaleMinSaleProceedsAmtAsDecimal => decimal.Parse(SaleMinSaleProceedsAmt);

        // Company Transaction Details (settings managed by Broker)
        public CompanyBrokers SelectBrokerCompany(string value)
        {
            brokerCompanies.Set(value);
            return this;
        }
        public string BrokerCompany => brokerCompanies.Value();
        public string MaxValueAllowedSoldSharesFIX => maxValueAllowedSoldSharesFIX.Value();
        public string DwacRequestTiming => dwacRequestTiming.Value();
        public string DwacNumber => dwacNumber.Value();
        public bool DwacEligible => dwacEligible.Selected;
        public string MinCommissionAmount => minCommissionAmount.Value();
        public string MaxCommissionAmount => maxCommissionAmount.Value();
        public bool CalculateSFCSection31FCC => calculateSFCSection31FCC.Selected;
        public bool GtcOrdersSupported => gtcOrdersSupported.Selected;
        public string GtcOrderDays => gtcOrderDays.Value();
        public string GtcOrderMonths => gtcOrderMonths.Value();
        public bool DayLimitOrdersSupported => dayLimitOrdersSupported.Selected;
        public bool ChargeForSameDaySale => chargeForSameDaySale.Selected;
        public bool ChargeForNonSameDaySale => chargeForNonSameDaySale.Selected;
    }
}
