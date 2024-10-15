using System;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Transactions
{
    public class Repurchase
    {
        public int OriginalSecurityTransactionId { get; set; }
        public DateTime RepurchaseDate { get; set; }
        public decimal SharesToRepurchase { get; set; }
        public decimal RepurchasePrice { get; set; }

        [Trace]
        public ISaveResult ProcessRepurchase(ITransactionRepository repo, int companyId)
        {
            var validationResult = Validate(repo);
            if (validationResult.IsValid)
            {
                return repo.RepurchaseSecurityIssue(companyId, OriginalSecurityTransactionId, RepurchaseDate,
                    SharesToRepurchase, RepurchasePrice);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }

        [Trace]
        private ValidationResult Validate(ITransactionRepository repo)
        {
            var validator = new RepurchaseValidator(repo);
            var result = validator.Validate(this);
            return result;
        }
    }
}
