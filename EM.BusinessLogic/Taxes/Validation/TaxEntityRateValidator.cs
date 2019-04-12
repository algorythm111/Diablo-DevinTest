using FluentValidation;

namespace EM.BusinessLogic.Taxes.Validation
{
    public class TaxEntityRateValidator : AbstractValidator<TaxEntityRate>
    {
        public TaxEntityRateValidator()
        {
            RuleFor(x => x.AsOfDate).NotEmpty();
            RuleFor(x => x.TaxEntityId).NotEmpty();
            RuleFor(x => x.StatutoryTaxRate).NotNull();
        }
    }
}
