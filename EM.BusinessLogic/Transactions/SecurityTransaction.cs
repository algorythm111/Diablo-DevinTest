using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Transactions
{
    public class SecurityTransaction : BaseEntity
    {
        public int AwardId { get; set; }       
        public int EquityholderId { get; set; }
        public Security Security { get; set; }
        public int CompanyId { get; set; }
        public decimal SharesIssued { get; set; }
        public decimal SharePrice { get; set; }
        public decimal SharesFromTreasury { get; set; }
        public decimal TreasuryStockCostBasis { get; set; }
        public string Comment { get; set; }
        public int? CertificateLocationLookupId { get; set; }
        public string CertificateLocation { get; set; }
        public IssueStatus IssueStatus { get; set; }
        public IssueType IssueType { get; set; }
        public decimal? CertificateNumber { get; set; }
        public DateTime? IssueDate { get; set; }
        public EquityHolder RegisteredOwner { get; set; }
        public DateTime? CancellationDate { get; set; }
        public bool DeleteFlag { get; set; }
        public List<SecurityTransfer> TransferDetails { get; set; }
        public string TickerSymbol { get; set; }

        public SecurityTransaction()
        {
            TransferDetails = new List<SecurityTransfer>();
        }

        [Trace]
        public ISaveResult Save(ITransactionRepository transRepo, int companyId, ITransactionValidationRepository valRepo)
        {
            if (IsValid)
            {
                if (Id == 0)
                {
                    var saveResult = transRepo.CreateSecurityIssuance(CompanyId, this);
                    if (!saveResult.Successful) return saveResult;

                    Id = saveResult.CreatedIds.First();
                    return saveResult;
                }

                // persist their updated data
                var updateResult = transRepo.UpdateSecurityIssuance(CompanyId, this);

                return updateResult;
            }
            if (CompanyId == 0) CompanyId = companyId;

            var result = Validate(valRepo);
            if (result.IsValid)
            {
                return Save(transRepo, companyId, valRepo);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Trace]
        public ValidationResult Validate(ITransactionValidationRepository valRepo)
        {
            var validator = new SecurityTransactionValidator(valRepo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

    }
}
