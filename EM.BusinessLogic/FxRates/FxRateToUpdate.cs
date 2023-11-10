using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.FxRates.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation;
using FluentValidation.Results;
using NewRelic.Api.Agent;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FxRates
{
    public class FxRateToUpdate : FxRateBase
    {
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }

        public async Task<ISaveResult> UpdateAsync(IFxRateRepository repo, decimal companyId, decimal userId, decimal roleId)
        {
            var validationResult = Validate();
            if (validationResult.IsValid)
            {
                return await repo.UpdateOverrideRateAsync(userId, roleId, companyId, this);
            }
            var errorFactor = new ResultErrorFactory();
            return errorFactor.GetErrorResult(validationResult);
        }

        [Transaction]
        private ValidationResult Validate()
        {
            var validator = new FxRateToUpdateValidator();
            return validator.Validate(this);
        }
    }
}