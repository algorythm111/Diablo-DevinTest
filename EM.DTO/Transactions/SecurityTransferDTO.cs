using System;

namespace EM.DTO.Transactions
{
    public class SecurityTransferDTO
    {
        public DateTime TransferDate { get; set; }
        public decimal SharesTransferred { get; set; }
        public int TargetEquityholderId { get; set; }
        public string EquityholderName { get; set; }
        public string CertificateNumber { get; set; }
        public decimal SecurityIssueId { get; set; }
    }
}
