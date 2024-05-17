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
    public class DividendRate : BaseEntity
    {
        public int SecurityId { get; set; }
        public DateTime AsOfDate { get; set; }
        public string SecurityName { get; set; }
        public string AccountingStandard { get; set; }

        /// <summary>
        /// Divident rate as a percentage. 5% would be entered as 5.0 and NOT 0.05.
        /// </summary>
        public decimal Rate { get; set; }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new DividendRateValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        [Transaction]
        public ISaveResult Save(IAccountingRepository accountingRepository, bool createNew)
        {
            if (IsValid)
            {
                return accountingRepository.SaveDividendRate(this, createNew);
            }
            var result = Validate();
            if (IsValid)
            {
                var saveResult = Save(accountingRepository, createNew);
                return saveResult;
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }
    }
}
