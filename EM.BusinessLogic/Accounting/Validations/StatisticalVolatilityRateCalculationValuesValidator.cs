using EM.BusinessLogic.Accounting.ValuationAssumptions;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    class StatisticalVolatilityRateCalculationValuesValidator : AbstractValidator<StatisticalVolatilityRateCalculationValues>
    {
        public StatisticalVolatilityRateCalculationValuesValidator()
        {
            RuleFor(x => x.SecurityId).NotEmpty();
        }
    }
}
