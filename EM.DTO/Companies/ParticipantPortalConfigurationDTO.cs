using System.Collections.Generic;

namespace EM.DTO.Companies
{
    public class ParticipantPortalConfigurationDTO
    {
        public byte[] CompanyLogo { get; set; }
        public string DisplayLine1 { get; set; }
        public string DisplayLine2 { get; set; }
        public string DisplayLine3 { get; set; }

        public string ParticipantPortalMessage { get; set; }

        public LegacyPortalOptionsDTO LegacyPortalOptions { get; set; }
        public ParticipantPortalSettingsDTO ParticipantPortalSettings { get; set; }
        public DashboardSettingsDTO DashboardSettings { get; set; }
        public OtherSettingsDTO OtherSettings { get; set; }
        public TabsSettingsDTO TabsSettings { get; set; }
        public StatementsSettingsDTO StatementsSettings { get; set; }
        public PortfolioColumnsSettingsDTO PortfolioColumnsSettings { get; set; }
        public PortfolioPageSettingsDTO PortfolioPageSettings { get; set; }
        public EsppColumnsSettingsDTO EsppColumnsSettings { get; set; }

        public string ParticipantPortalLabels { get; set; }
        
        public string BoxAPIKey { get; set; }
    }
}
