using EM.BusinessLogic.Awards.Validation;
using FluentValidation.Results;

namespace EM.BusinessLogic.Awards
{
    public class RestrictedAwardCancellation : BaseCancellation
    {
        public decimal DEUsCancelled { get; set; }
        public decimal DEUsCashCancelled { get; set; }

        public ValidationResult Validate()
        {
            var validator = new RestrictedAwardCancellationValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
