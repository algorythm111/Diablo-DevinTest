using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class TransactionsTabBar : TabBar
    {
        private const string EquityTransactionsTab = "Equity Transactions";
        private const string SecurityTransactionsTab = "Security Transactions";
        private const string WarrantsTab = "Warrants";
        private const string DividendsTab = "Dividends and DEUs";
        private const string BankingCycleEventsTab = "Banking Cycle Events";
        private const string pnqVestingEventsTab = "PNQ Vesting Events";
        private const string CapControls = "Cap Table Analytics";
        private const string longShares = "Long Shares";

        /// <summary>
        /// Tab bar on Securities Details page
        /// </summary>
        /// <param name="driver"></param>
        public TransactionsTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool EquityTransactionsDisplayed => IsDisplayedByUiSref("Transactions.EquityTransactions");
        public bool SecurityTransactionsDisplayed => IsDisplayedByUiSref("Transactions.SecurityTransactions");
        public bool WarrantsDisplayed => IsDisplayedByUiSref("Transactions.Warrants.List");
        public bool DividendsDisplayed => IsDisplayedByUiSref("Transactions.Dividends");
        public bool BankingCycleEventsDisplayed => IsDisplayedByUiSref("Transactions.BankingCycleEvents");
        public bool LongSharesDisplayed => IsDisplayedByUiSref("Transactions.LongShares");


        public EquityTransactionsList OpenEquityTransactions()
        {
            ClickTabByText(EquityTransactionsTab);
            return new EquityTransactionsList(driver, null).Load();
        }

        public SecurityTransactionsList OpenSecurityTransactions()
        {
            ClickTabByText(SecurityTransactionsTab);
            return new SecurityTransactionsList(driver, null).Load();
        }

        public Warrants OpenWarrants()
        {
            ClickTabByText(WarrantsTab);
            return new Warrants(driver, null).Load();
        }

        public DividendsAndDeusSummary OpenDividendsAndDeus()
        {
            ClickTabByText(DividendsTab);
            return new DividendsAndDeusSummary(driver).Load();
        }

        public BankingCycleEvents OpenBankingCycleEvents()
        {
            ClickTabByText(BankingCycleEventsTab);
            return new BankingCycleEvents(driver, null).Load();
        }

        public PnqVestingEvents OpenPnqVestingEvents()
        {
            ClickTabByText(pnqVestingEventsTab);
            return new PnqVestingEvents(driver).Load();
        }

        public LongShares OpenLongShares()
        {
            ClickTabByText(longShares);
            return new LongShares(driver).Load();
        }
    }
}
