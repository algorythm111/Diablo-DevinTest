using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.FxRates.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;
using System;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FxRates
{
    public class FxRateToCreate : FxRateBase
    {
        public DateTime AsOfDate { get; set; }

        public string FromCurrency { get; set; }

        public string ToCurrency { get; set; }

        public async Task<ISaveResult> SaveAsync(IFxRateRepository repo, decimal companyId, decimal userId, decimal roleId)
        {
            var validationResult = Validate();
            if (validationResult.IsValid)
            {
                return await repo.CreateOverrideRateAsync(userId, roleId, companyId, this);
            }
            var errorFactor = new ResultErrorFactory();
            return errorFactor.GetErrorResult(validationResult);
        }

        [Transaction]
        private ValidationResult Validate()
        {
            var validator = new FxRateCreateValidator();
            return validator.Validate(this);
        }
    }
}
