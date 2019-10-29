namespace EM.BusinessLogic.Companies
{
    public class ParticipantPortalConfiguration 
    {
        public ParticipantPortalConfiguration()
        {
            LegacyPortalOptions = new LegacyPortalOptions();
            ParticipantPortalSettings = new ParticipantPortalSettings();
            DashboardSettings = new DashboardSettings();
            OtherSettings = new OtherSettings();
            TabsSettings = new TabsSettings();
            StatementsSettings = new StatementsSettings();
            PortfolioPageSettings = new PortfolioPageSettings();
            EsppColumnsSettings = new EsppColumnsSettings();
        }

        public byte[] CompanyLogo { get; set; }
        public string DisplayLine1 { get; set; }
        public string DisplayLine2 { get; set; }
        public string DisplayLine3 { get; set; }

        public string ParticipantPortalMessage { get; set; }
        
        public LegacyPortalOptions LegacyPortalOptions { get; set; }
        public ParticipantPortalSettings ParticipantPortalSettings { get; set; }
        public DashboardSettings DashboardSettings { get; set; }
        public OtherSettings OtherSettings { get; set; }
        public TabsSettings TabsSettings { get; set; }
        public StatementsSettings StatementsSettings { get; set; }
        public PortfolioColumnsSettings PortfolioColumnsSettings { get; set; }
        public PortfolioPageSettings PortfolioPageSettings { get; set; }
        public EsppColumnsSettings EsppColumnsSettings { get; set; }


        public string ParticipantPortalLabels { get; set; }

        public string BoxAPIKey { get; set; }


        // WUT WITH THIS?
        //public string ParticipantPortalSecurityPriceChoice { get; set; }
        //public MarketPrice? MarketPrice { get; set; }

        //public int SecurityID { get; set; }

    }

}
