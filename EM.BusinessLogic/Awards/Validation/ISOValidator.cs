using System;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards.Validation
{
    public class ISOValidator : StockOptionValidator<ISO>
    {
        public ISOValidator(IAwardValidationRepository repo) : base(repo)
        {
            RuleFor(x => x).Must(x => IsEmployee(repo, x)).WithMessage("ISO cannot be granted to a non-employee");
            // specific for cancel/replace grant
            RuleFor(x => x)
                .Must(x => ValidateNewOptionExpirationDate(repo, x))
                .When(x => x.Id == 0 && x.GrantIdModified > 0)
                .WithMessage("Expiration date must be after the grant date.");
        }

        [Trace]
        private bool IsEmployee(IAwardValidationRepository repo, StockOption option)
        {
            repo.LoadEquityHolder(option.EquityHolder.Id, option.CompanyId, option.GrantDate);
            return repo.IsEmployee();
        }

        [Trace]
        private bool ValidateNewOptionExpirationDate(IAwardValidationRepository repo, StockOption model)
        {
            return repo.ValidateNewOptionExpirationDate(model.OptionExpirationDate, model.GrantDate);
        }
    }
}
