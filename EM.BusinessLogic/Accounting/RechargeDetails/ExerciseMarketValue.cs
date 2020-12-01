
using System;
using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.ESPP.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Accounting.RechargeDetails
{
    public class ExerciseMarketValue
    {
        public int ExerciseMarketValueId { get; set; }
        public string CountryCode { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public decimal? MarketValue { get; set; }
        public string Description { get; set; }

        [Transaction]
        public ISaveResult Save(int companyId, IAccountingRepository repo)
        {
            var validationResult = Validate();
            if (validationResult.IsValid)
            {
                return repo.SaveExerciseMarketValue(this, companyId);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new ExerciseMarketValueValidator();
            var validationResult = validator.Validate(this);
            return validationResult;
        }

    }
}
