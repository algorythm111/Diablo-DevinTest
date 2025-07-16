using System;
using System.Collections.Generic;
using EM.DTO.Equityholders;
using EM.DTO.Securities;

namespace EM.DTO.Transactions
{
    public class SecurityTransactionDTO
    {
        public int Id { get; set; }
        public int AwardId { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public int EquityholderId { get; set; }
        public int CompanyId { get; set; }
        public SecurityDTO Security { get; set; }
        public decimal SharesIssued { get; set; }
        public decimal SharePrice { get; set; }
        public decimal SharesFromTreasury { get; set; }
        public decimal TreasuryStockCostBasis { get; set; }
        public string Comment { get; set; }
        public string IssueStatus { get; set; } //enum
        public string IssueType { get; set; } //enum
        public decimal? CertificateNumber { get; set; }
        public DateTime? IssueDate { get; set; }
        public EquityHolderDTO RegisteredOwner { get; set; }        
        public DateTime? CancellationDate { get; set; }
        public decimal? CertificateLocationLookupId { get; set; }
        public string CertificateLocation { get; set; }
        public List<SecurityTransferDTO> TransferDetails { get; set; }
        public bool DeleteFlag { get; set; }
        public string TickerSymbol { get; set; }
    }
}
