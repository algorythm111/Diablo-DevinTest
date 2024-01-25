using System;
using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Accounting.ValuationAssumptions
{
    public class PricingTermExpectedLife : BaseEntity
    {
        public int CompanyId { get; set; }       
        public string ExperienceGroup { get; set; }
        public decimal? VestingYears { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal? ExpectedLife { get; set; }
        public decimal? DaysAfterVest { get; set; }
        public string AccountingStandard { get; set; }

        [Transaction]
        public ISaveResult Save(IAccountingRepository accountingRepository, int userID)
        {
            if (IsValid)
            {
                return accountingRepository.SavePricingTermExpectedLife(this, userID);
            }
            var result = Validate();
            if (IsValid)
            {
                var saveResult = Save(accountingRepository, userID);
                return saveResult;
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new ExpectedLifeValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
