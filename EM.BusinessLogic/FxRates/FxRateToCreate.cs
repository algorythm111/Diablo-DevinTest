using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.FxRates.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using Datadog.Trace.Annotations;
using System;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FxRates
{
    public class FxRateToCreate : FxRateBase
    {
        public async Task<ISaveResult> SaveAsync(IFxRateRepository repo, int companyId, int userId, int roleId)
        {
            var validationResult = Validate();
            if (validationResult.IsValid)
            {
                return await repo.CreateOverrideRateAsync(userId, roleId, companyId, this);
            }
            var errorFactor = new ResultErrorFactory();
            return errorFactor.GetErrorResult(validationResult);
        }

        [Trace]
        private ValidationResult Validate()
        {
            var validator = new FxRateCreateValidator();
            return validator.Validate(this);
        }
    }
}
