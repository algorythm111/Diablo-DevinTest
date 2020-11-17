using System;
using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Accounting.ValuationAssumptions
{
    public class FiscalPeriod : BaseEntity
    { 
        public int CompanyId { get; set; }
        public string FiscalPeriodCode { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public FiscalPeriodFrequency FiscalPeriodFrequency { get; set; }

        [Transaction]
        public ISaveResult Save(IAccountingRepository accountingRepository)
        {
            if (IsValid)
            {
                if (Id == 0)
                {
                    return accountingRepository.SaveFiscalPeriod(this, CompanyId, true);
                }
                return accountingRepository.SaveFiscalPeriod(this, CompanyId, false);
            }

            var result = Validate();
            if (result.IsValid)
            {
                return Save(accountingRepository);
            }

            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new FiscalPeriodValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
