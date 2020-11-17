using System.Collections.Generic;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Lookup.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Lookup
{
    public class LookupExchangeRateChanges : BaseEntity
    {
        public string State { get; set; }
        public List<LookupExchangeRateChangesChangeset> Data { get; set; }

        [Transaction]
        public ISaveResult Save(ILookupRepository lookupRepository,
            ILookupValidationRepository lookupValidationRepository, int companyId, int userId)
        {
            var result = Validate(lookupValidationRepository, companyId);
            if (IsValid)
            {
                return lookupRepository.SaveExchangeRates(this, companyId, userId);
            }

            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        [Transaction]
        public ValidationResult Validate(ILookupValidationRepository lookupValidationRepository, int companyId)
        {
            var validator = new LookupExchangeRateChangesValidator(lookupValidationRepository, companyId);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}