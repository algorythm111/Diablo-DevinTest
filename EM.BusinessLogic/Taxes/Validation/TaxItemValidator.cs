using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Taxes.Enums;
using FluentValidation;
using System.Linq;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Taxes.Validation
{
    public class TaxItemValidator : AbstractValidator<TaxItem>
    {
        public TaxItemValidator(ITaxValidationRepository repo)
        {
            RuleFor(x => x.Name).MaximumLength(200).NotEmpty();
            RuleFor(x => x.Code).MaximumLength(25).NotEmpty();
            RuleFor(x => x.Country).NotEmpty();
            RuleFor(x => x).Must(x => IsNameUnique(repo, x.Name, x.companyId)).When(x => x.Id == 0);
            RuleFor(x => x.IsFICAMedicare).Equal(false)
                .When(x => x.TaxItemRates.Any(r => r.RateOrAmountCode == TaxItemType.Amount))
                .WithMessage("Amount tax type is not allowed for FICA Medicare tax items");
        }

        [Trace]
        public bool IsNameUnique(ITaxValidationRepository repo, string name, int companyId)
        {
            return !repo.IsDuplicateName(name, companyId);
        }
    }
}
