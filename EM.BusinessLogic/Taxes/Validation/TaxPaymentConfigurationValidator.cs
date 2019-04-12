using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Taxes.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Taxes.Validation
{
    public class TaxPaymentConfigurationValidator : AbstractValidator<TaxPaymentConfiguration>
    {
        private const string NoDefaultForNonBlackout = "Blackout tax payment default is selected, and the non-blackout tax payment default is missing";
        private const string NoBlackoutDefaultForSTC = "Blackout tax payment default required when default tax payment is Sell to Cover";

        public TaxPaymentConfigurationValidator()
        {
            RuleFor(x => x.TaxEvent).NotNull();


            RuleFor(x => x.DefaultTaxPaymentMethod).NotNull().When(x => x.DefaultTaxPaymentMethodDuringBlackout != TaxPaymentMethod.Undefined).WithMessage(NoDefaultForNonBlackout);
            RuleFor(x => x.DefaultTaxPaymentMethod).NotEqual(TaxPaymentMethod.Undefined).When(x => x.DefaultTaxPaymentMethodDuringBlackout != TaxPaymentMethod.Undefined).WithMessage(NoDefaultForNonBlackout);
            

            //only apply this rule when the plan security has no blackouts.
            RuleFor(x => x.DefaultTaxPaymentMethodDuringBlackout).NotNull()
                            .When(x => x.DefaultTaxPaymentMethod == TaxPaymentMethod.SellToCover)
                            .WithMessage(NoBlackoutDefaultForSTC);

            RuleFor(x => x.DefaultTaxPaymentMethodDuringBlackout).NotEqual(TaxPaymentMethod.Undefined)
                            .When(x => x.DefaultTaxPaymentMethod == TaxPaymentMethod.SellToCover)
                            .WithMessage(NoBlackoutDefaultForSTC);
        } 
    }
}
