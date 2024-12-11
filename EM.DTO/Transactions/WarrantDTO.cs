using System;
using EM.DTO.Equityholders;

namespace EM.DTO.Transactions
{
    public class WarrantDTO
    {
        public int Id;
        public decimal WarrantNumber { get; set; }
        public string WarrantStatus { get; set; } //enum
        public int UnderlyingSecurityId { get; set; }
        public string UnderlyingSecurityName { get; set; }
        public decimal? NumberOfShares { get; set; }
        public decimal? SharePrice { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public DateTime? CancellationDate { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public string CertificateNumber { get; set; }
        public string Comment { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.DisplayName)]
        public string OwnerName { get; set; }
        public EquityHolderDTO equityHolder { get; set; }

    }
}
