using EM.BusinessLogic.FxRates.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.FxRates
{
    public class FxRateToUpdate : FxRateBase
    {
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }

        [Transaction]
        public ValidationResult validate()
        {
            var validator = new FxRateToUpdateValidator();
            return validator.Validate(this);
        }
    }
}