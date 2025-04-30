using FluentValidation;

namespace EM.BusinessLogic.Taxes.Validation
{
    public class TaxEntityValidator : AbstractValidator<TaxEntity>
    {
        public TaxEntityValidator()
        {
            RuleFor(x => x.TaxEntityCode).NotEmpty();
            RuleFor(x => x.TaxEntityDescription).NotEmpty();
            RuleFor(x => x.TaxEntityCode.Length).GreaterThan(0).LessThanOrEqualTo(100);
            RuleFor(x => x.TaxEntityDescription.Length).GreaterThan(0).LessThanOrEqualTo(100);
        }
    }
}
