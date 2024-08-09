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
    /// <summary>
    /// Aggregrate root to work with volatility rates
    /// </summary>
    public class VolatilityRate : BaseEntity
    {
        public DateTime EffectiveDate { get; set; }
        public bool AllExpectedTerms { get; set; }
        public decimal? ExpectedTerm { get; set; }
        public decimal Rate { get; set; }
        public decimal? StatisticalVolatilityRate { get; set; }
        public decimal SecurityId { get; set; }
        public string SecurityName { get; set; }
        public string AccountingStandard { get; set; }

        [Transaction]
        public ISaveResult Save(IAccountingRepository accountingRepository)
        {
            var result = Validate();
            if (IsValid)
                    return accountingRepository.SaveVolatilityRate(this, Id == 0);

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new VolatilityRateValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }

}
