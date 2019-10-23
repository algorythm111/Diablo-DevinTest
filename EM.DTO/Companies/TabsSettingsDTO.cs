using System;

namespace EM.DTO.Companies
{
    public class TabsSettingsDTO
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
    }
}
