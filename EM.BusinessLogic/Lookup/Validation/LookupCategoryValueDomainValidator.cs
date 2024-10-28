using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Lookup.Validation
{
    public class LookupCategoryValueDomainValidator : AbstractValidator<LookupCategoryValueDomain>
    {
        public LookupCategoryValueDomainValidator(ILookupValidationRepository repo, int companyId)
        {
            RuleFor(x => x.Id).NotNull().GreaterThan(0);
            RuleFor(x => x.Value).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Description).MaximumLength(100);
            RuleFor(x => x)
                .Must(x => repo.IsNotDuplicate(x.LookupValueId, x.Value, x.Description, x.Id, companyId))
                .WithMessage("Enter unique value and description");
        }
    }
}
