using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Transactions.Enums;
using System;

namespace EM.BusinessLogic.Documents
{
    public class SecurityTransactionSlice : BaseEntity
    {
        public string CertificateNumber { get; set; }
        public IssueType IssueType { get; set; }
        public DateTime? IssueDate { get; set; }
        public decimal SharePrice { get; set; }
        public decimal SharesIssued { get; set; }
        public IssueStatus IssueStatus { get; set; }
        public int? PackageId { get; set; }
        public string PackageName { get; set; }

        public Security Security { get; set; }
        public EquityHolder RegisteredOwner { get; set; }

    }
}
