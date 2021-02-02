using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents.Envelopes
{
    public class LinkedTransactionEnvelopeDTO : LinkedGrantEnvelopeDTO
    {
        public virtual int PackageId { get; set; }
        public virtual int GrantId { get; set; }
        public DateTime? TransactionDate { get; set; }
        public int? TransactionSequenceNumber { get; set; }
        public decimal? TransactionShares { get; set; }
        public string TransactionStatus { get; set; }
        public string TransactionType { get; set; }
        public int TransactionId { get; set; }
    }
}
