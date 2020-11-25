using System;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Taxes.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Taxes
{
    public class TaxEntityRate : BaseEntity
    {
        public int TaxEntityId { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal StatutoryTaxRate { get; set; }
        public bool TaxDeductionAllowed { get; set; }
        public bool NOLPosition { get; set; }
        public int LastModUserId { get; set; }

        [Transaction]
        public ISaveResult Create(IAccountingRepository accountingRepository)
        {
            if (IsValid)
            {
                return accountingRepository.CreateTaxEntityRate(this);
            }
            var result = Validate();
            if (result.IsValid)
            {
                return Create(accountingRepository);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Transaction]
        public ISaveResult Update(IAccountingRepository accountingRepository)
        {
            if (IsValid)
            {
                return accountingRepository.SaveTaxEntityRate(this);
            }
            var result = Validate();
            if (result.IsValid)
            {
                return Update(accountingRepository);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Trace]
        private ValidationResult Validate()
        {
            var validator = new TaxEntityRateValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
