using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Lookup.Validation
{
    public class LookupCategoryValueDomainValidator : AbstractValidator<LookupCategoryValueDomain>
    {
        public LookupCategoryValueDomainValidator(ILookupValidationRepository repo, int companyId)
        {
            RuleFor(x => x.Id)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .MustAsync((id, ct) => repo.IsValidLookupCategoryAsync(id, companyId, ct))
                .WithMessage("The specified Lookup Category is invalid or does not exist.");

            RuleFor(x => x.Value).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Description).MaximumLength(100);
            RuleFor(x => x)
                .MustAsync((x, ct) => repo.IsUniqueLookupAsync(x.LookupValueId, x.Value, x.Description, x.Id, companyId, ct))
                .WithMessage("Enter unique value and description.");
        }
    }
}
