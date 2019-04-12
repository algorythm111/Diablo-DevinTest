using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace EM.BusinessLogic.CapControls
{
    public class InvestorDataObject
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
