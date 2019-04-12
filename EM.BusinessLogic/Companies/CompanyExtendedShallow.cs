using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Companies
{
    public class CompanyExtendedShallow : BaseEntity
    {
        public string CUSIP { get; set; }
        public string DTCIdentifier { get; set; }
        public ExecutiveCompDisclosureInfo ExecutiveCompDisclosureInfo { get; set; }
        public int ParticipantPortalChoice { get; set; }
        public ParticipantPortalConfiguration ParticipantPortalConfiguration { get; set; }

        public CompanyExtendedShallow()
        {
            ExecutiveCompDisclosureInfo = new ExecutiveCompDisclosureInfo();
            ParticipantPortalConfiguration = new ParticipantPortalConfiguration();
        }
    }
}
