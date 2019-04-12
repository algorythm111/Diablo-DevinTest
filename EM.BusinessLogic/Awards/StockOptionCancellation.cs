using EM.BusinessLogic.Awards.Validation;
using FluentValidation.Results;

namespace EM.BusinessLogic.Awards
{
    public class StockOptionCancellation : BaseCancellation
    {

        public ValidationResult Validate()
        {
            var validator = new StockOptionCancellationValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
