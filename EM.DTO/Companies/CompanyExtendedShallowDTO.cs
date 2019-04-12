namespace EM.DTO.Companies
{
    public class CompanyExtendedShallowDTO : BaseDto
    {
        public string CUSIP { get; set; }
        public string DTCIdentifier { get; set; }
        public ExecutiveCompDisclosureInfoDTO ExecutiveCompDisclosureInfo { get; set; }
        public int Id { get; set; }
        public int ParticipantPortalChoice { get; set; }
        public ParticipantPortalConfigurationDTO ParticipantPortalConfiguration { get; set; }
    }
}
