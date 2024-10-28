using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards.Validation
{
    public class SSARValidator : StockOptionValidator<SSAR>
    {
        public SSARValidator(IAwardValidationRepository repo) : base(repo)
        {
            // specific for cancel/replace grant
            RuleFor(x => x)
                .Must(x => ValidateNewOptionExpirationDate(repo, x))
                .When(x => x.Id == 0 && x.GrantIdModified > 0)
                .WithMessage("Expiration date must be after the grant date.");
        }

        [Trace]
        private bool ValidateNewOptionExpirationDate(IAwardValidationRepository repo, StockOption model)
        {
            return repo.ValidateNewOptionExpirationDate(model.OptionExpirationDate, model.GrantDate);
        }

    }
}
