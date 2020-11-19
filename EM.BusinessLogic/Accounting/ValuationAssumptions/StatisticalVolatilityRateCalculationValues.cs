using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Accounting.ValuationAssumptions
{
    public class StatisticalVolatilityRateCalculationValues : BaseEntity
    {
        public DateTime? AsOfDate { get; set; }
        public DateTime? BeginDate { get; set; }
        public List<DateTime> BlackOutDates { get; set; }
        public int SecurityId { get; set; }
        public int YearsBeforeAsOfDate { get; set; }


        [Transaction]
        public ICalculationResult Calculate(IAccountingRepository accountingRepository)
        {
            if (IsValid)
            {
                return accountingRepository.CalculateStatisticalVolatilityRate(this);
            }
            var result = Validate();
            if (IsValid)
            {
                return Calculate(accountingRepository);
            }

            throw new Exception("Unable to save due to validation errors: " + string.Join(",", result.Errors.Select(x => x.ErrorMessage).ToList()));
        }

        [Trace]
        private ValidationResult Validate()
        {
            var validator = new StatisticalVolatilityRateCalculationValuesValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

    }
}
