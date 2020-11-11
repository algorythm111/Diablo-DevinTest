using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents.Envelopes
{
    public class LinkedSeedCapitalIssuanceEnvelopeDTO : LinkedRecipientEnvelopeDTO
    {
        public string GrantActionSetup { get; set; }
        public string GrantPackageCode { get; set; }
        public DateTime IssueDate { get; set; }
        public string SecurityName { get; set; }
        public decimal DebtIssued { get; set; }
        public string ConversionSecurityName { get; set; }
        public string DebtIdNumber { get; set; }
    }
}
