using System.Collections.Generic;
using EM.DTO.Common;

namespace EM.DTO.Companies
{
    public class BasicCompanyDTO
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string DateFormat { get; set; }
        public string ClientCompanyId { get; set; }
        public int ParticipantPortalChoice { get; set; }
        public bool HasBoxApiKey { get; set; }
        public List<string> ConnectorTypes { get; set; }
        public bool LegacyHRPC { get; set; }
        public bool ShowBrokerJurisdiction { get; set; }
        public int DeuPrecision { get; set; }
        public AddressDTO CompanyAddress { get; set; }
        public int ChannelPartnerId { get; set; }
        public string HideEquityholderCode { get; set; }
        public bool IsCapTableAnalyticsCompany { get; set; }
        public bool PubliclyTradedFlag { get; set; }
        public CurrencySettingsDTO CurrencySettings { get; set; }


        public bool ShowChat { get; set; }
        public int NetsuiteInternalId { get; set; }

        public string HideInteractive { get; set; }
        public string HideInteractiveV1 { get; set; }
        public bool EnablePGV { get; set; }
    

        public bool EnableLongShares { get; set; }
        public bool EnableResidualCarryForward { get; set; }
        public bool EsppReleaseDateLabelFlag { get; set; }
        public bool CompLevelGrantNumGenFlag { get; set; }
        public long CompanyLevelNextGrantNumber { get; set; }
        public bool UseAlternateOutstandingTransfers { get; set; }
    }

}
