using EM.BusinessLogic.Awards.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Awards
{
    public class StockOptionCancellation : BaseCancellation
    {
        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new StockOptionCancellationValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
