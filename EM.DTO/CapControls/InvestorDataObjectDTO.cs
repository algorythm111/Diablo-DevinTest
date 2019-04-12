using System;

namespace EM.DTO.CapControls
{
    public class InvestorDataObjectDTO
    {
        public string ClientCompanyId { get; set; }
        public int EquityHolderId { get; set; }
        public string LegalName { get; set; }

        public string InvestorId { get; set; }
        public string InvestorGroup { get; set; }
        public string employee { get; set; }
        public DateTime? TerminationDate { get; set; }
    }
}
