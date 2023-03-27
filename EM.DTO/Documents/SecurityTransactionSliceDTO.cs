using EM.DTO.Equityholders;
using EM.DTO.Securities;
using System;

namespace EM.DTO.Documents
{
    public class SecurityTransactionSliceDTO
    {
        public int Id { get; set; }
        public string CertificateNumber { get; set; }
        public DateTime? IssueDate { get; set; }
        public decimal SharePrice { get; set; }
        public decimal SharesIssued { get; set; }
        public string IssueStatus { get; set; }
        public string IssueType { get; set; }
        public SecurityDTO Security { get; set; }
        public EquityHolderDTO RegisteredOwner { get; set; }
        public int? PackageId { get; set; }
        public string PackageName { get; set; }
    }
}
