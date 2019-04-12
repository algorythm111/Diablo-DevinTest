using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Details
{
    public class ExerciseOrderDetails : BaseEmPage<ExerciseOrderDetails>
    {
        private readonly string PATH = "/em/Administration/Transactions/Index";
        private readonly string FRAGMENT_START = "/Transactions/TransactionDetails/";
        private readonly string FRAGMENT_END = "/Order";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[is-open='ctrl.brokerageFirmInformation.open']")]
        private IWebElement brokerageFirmInformation;

        [FindsBy(How = How.CssSelector, Using = "[is-open='ctrl.saleInformation.open']")]
        private IWebElement saleInformation;

        [FindsBy(How = How.Id)]
        private IWebElement settlementDate;

        [FindsBy(How = How.Id)]
        private IWebElement releaseForSettlement;

        [FindsBy(How = How.Id)]
        private IWebElement brokerFees;

        [FindsBy(How = How.Id)]
        private IWebElement distributionMethodShares;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        private readonly int id;
        private readonly string fragment;
        public TransactionDetailsActions<ExerciseOrderDetails> Actions { get; }

        public ExerciseOrderDetails(IWebDriver driver)
                : this(driver, 0, null)
        {
        }

        public ExerciseOrderDetails(IWebDriver driver, int id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.id = id;

            if (id > 0)
            {
                this.fragment = $"{FRAGMENT_START}{id}{FRAGMENT_END}";
            }

            Actions = new TransactionDetailsActions<ExerciseOrderDetails>(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentContains(FRAGMENT_START);
            this.FragmentContains(FRAGMENT_END);
            this.ElementDisplayed(brokerageFirmInformation);
            this.ElementDisplayed(saleInformation);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ExerciseOrderDetails] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && fragment != null)
            {
                parentPage.Load();
                driver.Open(PATH, fragment);
            }
        }

        public string SettlementDate => settlementDate.Value();
        public DateTime SettlementDateAsDateTime => DiabloHelper.ParseDate(SettlementDate);
        public bool SettlementDateReadOnly => settlementDate.IsReadOnly();

        public CheckboxElement ReleaseForSettlement => new CheckboxElement(releaseForSettlement);

        public ExerciseOrderDetails EnterSettlementDate(DateTime value)
        {
            settlementDate.Set(DiabloHelper.Date(value));
            return this;
        }

        public string BrokerFee => brokerFees.Value();
        public decimal BrokerFeeAsDecimal => decimal.Parse(BrokerFee);
        public ExerciseOrderDetails EnterBrokerFee(decimal value) => EnterBrokerFee(value.ToString());
        public ExerciseOrderDetails EnterBrokerFee(string value)
        {
            brokerFees.Set(value);
            return this;
        }

        public decimal DistributionMethodShares => decimal.Parse(distributionMethodShares.Value());
    }
}
