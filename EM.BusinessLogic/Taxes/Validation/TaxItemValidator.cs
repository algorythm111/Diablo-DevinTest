using System.Linq;
using EM.BusinessLogic.Taxes.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Taxes.Validation
{
    public class TaxItemValidator : AbstractValidator<TaxItem>
    {
        public TaxItemValidator()
        {
            RuleFor(x => x.Name).MaximumLength(200).NotEmpty();
            RuleFor(x => x.Code).MaximumLength(25).NotEmpty();
            RuleFor(x => x.IsFICAMedicare).Equal(false)
                .When(x => x.TaxItemRates.Any(r => r.RateOrAmountCode == TaxItemType.Amount))
                .WithMessage("Amount tax type is not allowed for FICA Medicare tax items");

            When(x => x.ApplyTo == TaxAddressApplication.TaxGroup, () =>
            {
                RuleFor(x => x.TaxGroups).NotEmpty();
                RuleFor(x => x.Country).Empty();
                RuleFor(x => x.StateOrProvince).Empty();
                RuleFor(x => x.District).Empty();
                RuleFor(x => x.City).Empty();
            }).Otherwise(() =>
            {
                RuleFor(x => x.TaxGroups).Empty();
                RuleFor(x => x.Country).NotEmpty();
            });
        }
    }
}
