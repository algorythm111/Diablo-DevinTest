using EM.BusinessLogic.Enums;

namespace EM.BusinessLogic.Companies
{
    public class FixSettings
    {
        public string FixTickerSymbol { get; set; }
        public ParticipantTaxLocation ParticipantTaxLocation { get; set; }
        public bool AutomaticDBIApprovalFlag { get; set; }

        public FixSettings()
        {
            
        }

        public FixSettings(string fixTickerSymbol, ParticipantTaxLocation participantTaxLocation, bool automaticDBIApprovalFlag)
        {
            FixTickerSymbol = fixTickerSymbol;
            ParticipantTaxLocation = participantTaxLocation;
            AutomaticDBIApprovalFlag = automaticDBIApprovalFlag;
        }
    }
}
