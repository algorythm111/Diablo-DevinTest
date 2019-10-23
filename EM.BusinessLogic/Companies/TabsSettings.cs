using System;

namespace EM.BusinessLogic.Companies
{
    public class TabsSettings
    {
        public bool ShowDashboardTab { get; set; }
        public bool ShowPortfolioTab { get; set; }
        public bool ShowTransactionsTab { get; set; }
        public DateTime TransactionsStartDate { get; set; }

        public bool ShowSharesIssuedTab { get; set; }
        public bool ShowESPPTab { get; set; }
        public bool ShowDocumentsTab { get; set; }

        public string DashboardTabText { get; set; }
        public string PortfolioTabText { get; set; }
        public string TransactionsTabText { get; set; }
        public string SharesOwnedTabText { get; set; }
        public string ESPPTabText { get; set; }
        public string DocumentsTabText { get; set; }

        public TabsSettings()
        { }

        public TabsSettings(bool showDashboardTab, bool showPortfolioTab, bool showTransactionsTab, bool showSharesIssuedTab, bool showESPPTab, bool showDocumentsTab,
                            string dashboardTabText, string portfolioTabText, string transactionsTabText, string sharesOwnedTabText, string eSPPTabText, string documentsTabText,
                            DateTime transactionsStartDate)
        {
            ShowDashboardTab = showDashboardTab;
            ShowPortfolioTab = showPortfolioTab;
            ShowTransactionsTab = showTransactionsTab;
            ShowSharesIssuedTab = showSharesIssuedTab;
            ShowESPPTab = showESPPTab;
            ShowDocumentsTab = showDocumentsTab;

            DashboardTabText = dashboardTabText;
            PortfolioTabText = portfolioTabText;
            TransactionsTabText = transactionsTabText;
            SharesOwnedTabText = sharesOwnedTabText;
            ESPPTabText = eSPPTabText;
            DocumentsTabText = documentsTabText;
            TransactionsStartDate = transactionsStartDate;
        }
    }
}