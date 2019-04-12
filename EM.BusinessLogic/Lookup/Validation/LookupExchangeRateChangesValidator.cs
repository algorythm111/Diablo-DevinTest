using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Lookup.Validation
{
    public class LookupExchangeRateChangesValidator : AbstractValidator<LookupExchangeRateChanges>
    {
        public LookupExchangeRateChangesValidator(ILookupValidationRepository lookupValidationRepository, int companyId)
        {
            RuleFor(x => x)
                .Must(x => lookupValidationRepository.IsNotDuplicateExchangeRate(x.State, x.Data, companyId))
                .WithMessage("Exchange Rate already exists for this week. Choose a date in a different week.");
        }
    }
}