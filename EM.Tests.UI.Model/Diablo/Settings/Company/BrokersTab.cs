using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Settings.Company
{
    public class CompanyBrokers : UiAccordeon<CompanyBrokers>
    {
        private const string PATH = "/em/Settings/Company/Index";
        private const string FRAGMENT = "/BrokerList";

        public BrokersBrokers brokerList;
        public BrokersFix fixExercise;
        public BrokersCompanyDetails transactionDetails;

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.companySvc.removeSelectedBrokers()']")]
        IWebElement removeSelectedBrokers;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addNewBrokerTable()']")]
        IWebElement addNewBrokerTable;

        [FindsBy(How = How.CssSelector, Using = "[is-open='ctrl.brokerListSection.open']")]
        IWebElement brokerListContainer;

        [FindsBy(How = How.CssSelector, Using = "[is-open='ctrl.fixExerciseSettingsSection.open']")]
        IWebElement fixSettingsContainer;

        [FindsBy(How = How.CssSelector, Using = "[is-open='ctrl.companyTransactionDetailsSection.open']")]
        IWebElement companyTransactionDetailsContainer;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;


        public CompanyBrokers(IWebDriver driver, ILineWriter output) : this(driver, output, null) { }

        public CompanyBrokers(IWebDriver driver, ILineWriter output, ILoadableComponent parentPage) : base(driver, output)
        {
            this.parentPage = parentPage;
            PageFactory.InitElements(driver, this);
            brokerList = new BrokersBrokers(brokerListContainer, output);
            fixExercise = new BrokersFix(fixSettingsContainer, output);
            transactionDetails = new BrokersCompanyDetails(companyTransactionDetailsContainer, output);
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
            output.WriteLine("Current URL: " + driver.Url);

            if (!driver.CurrentPathEqualsTo(PATH))
            {
                UnableToLoadMessage = "[CompanyBrokers] invalid path";
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[CompanyBrokers] invalid fragment";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[CompanyBrokers] spinner is displayed";
                return false;
            }
            return true;
        }

        public bool RemoveSelectedDisplayed => removeSelectedBrokers.IsDisplayed();
        public bool AddBrokerDisplayed => addNewBrokerTable.IsDisplayed();
    }
}
