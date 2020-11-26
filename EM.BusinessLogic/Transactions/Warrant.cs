using System;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Transactions
{
    public class Warrant : BaseEntity
    {
        public Decimal WarrantNumber { get; set; }
        public WarrantStatus? WarrantStatus { get; set; }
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
        public string OwnerName { get; set; }
        public EquityHolder EquityHolder { get; set; }

        [Transaction]
        public ISaveResult Save(ITransactionRepository repo, int companyId, int roleId, int userId)
        {
            var result = Validate();
            if (result.IsValid)
            {
                if (Id == 0)
                {
                    return repo.SaveWarrant(companyId, this, true, roleId, userId);
                }
                return repo.SaveWarrant(companyId, this, false, roleId, userId);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Transaction]
        public ISaveResult Exercise(ITransactionRepository repo, int companyId, int roleId, int userId)
        {
            var result = Validate();
            if (result.IsValid)
            {
                return repo.ExerciseWarrant(companyId, this, roleId, userId);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Trace]
        private ValidationResult Validate()
        {
            var validator = new WarrantValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
