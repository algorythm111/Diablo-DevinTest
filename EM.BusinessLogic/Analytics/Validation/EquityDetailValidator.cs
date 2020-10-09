using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class EquityDetailValidator : AbstractValidator<ManagementCarveOutDetail>
    {
        public EquityDetailValidator(ManagementCarveOutSecurity managementCarveOutSecurity)
        {
            RuleFor(x => x.StartValue).InclusiveBetween(0, 999999999)
                .WithMessage("StartEquity must be greater than 0 and less than 999,999,999");

            RuleFor(x => x.EndValue).GreaterThan(x => x.StartValue)
                .WithMessage("EndEquity must be greater then StartEquity");

            RuleFor(x => x.Range).GreaterThan(0);

            RuleFor(x => x.Range).LessThanOrEqualTo(100)
                .When(x => managementCarveOutSecurity.PayoutBasis == PayoutBasis.EnterpriseValue && managementCarveOutSecurity.CarveOutBasis == CarveOutBasis.VariableRates);
        }
    }
}
