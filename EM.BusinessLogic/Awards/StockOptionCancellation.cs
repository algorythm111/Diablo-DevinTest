using EM.BusinessLogic.Awards.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards
{
    public class StockOptionCancellation : BaseCancellation
    {
        [Trace]
        public ValidationResult Validate()
        {
            var validator = new StockOptionCancellationValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
