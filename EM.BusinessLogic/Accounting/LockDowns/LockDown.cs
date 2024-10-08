using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;
using System;

namespace EM.BusinessLogic.Accounting.LockDowns
{
    public class LockDown : BaseEntity
    {
        public string Name { get; set; }
        public DateTime AsOfDate { get; set; }
        public string CreatedBy { get; set; }

        public int CompanyId { get; set; }

        [Transaction]
        public ISaveResult Save(IAccountingRepository accountingRepository)
        {
            var result = Validate(accountingRepository);
            if (result.IsValid)
            {
                return accountingRepository.CreateLockdown(this);
            }
            else
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(result);
            }
        }

        [Transaction]
        private ValidationResult Validate(IAccountingRepository accountingRepository)
        {
            var validator = new LockdownValidator(accountingRepository);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
