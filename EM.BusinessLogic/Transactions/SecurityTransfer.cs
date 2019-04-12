using System;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions.Validation;
using FluentValidation.Results;

namespace EM.BusinessLogic.Transactions
{
    public class SecurityTransfer
    {
        public int OriginalSecurityTransactionId { get; set; }
        public DateTime? TransferDate { get; set; }
        public decimal SharesTransferred { get; set; }
        public int TargetEquityholderId { get; set; }
        public string EquityholderName { get; set; }
        public string CertificateNumber { get; set; }
        public decimal SecurityIssueId { get; set; }

    }
}
