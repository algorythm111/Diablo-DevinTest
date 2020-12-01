using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class ManagementCarveOutDetailValidator : AbstractValidator<ManagementCarveOutDetail>
    {
        public ManagementCarveOutDetailValidator(ManagementCarveOut managementCarveOut)
        {
            RuleFor(x => x.StartValue).InclusiveBetween(0, 999999999)
                .WithMessage("StartValue must be not less than 0 and not greater than 999,999,999");

            RuleFor(x => x.EndValue).GreaterThan(x => x.StartValue).LessThanOrEqualTo(999999999)
                .WithMessage("EndValue must be greater then StartValue and not greater than 999,999,999");

            RuleFor(x => x.Range).GreaterThan(0);

            RuleFor(x => x.Range).LessThanOrEqualTo(100)
                .When(x => managementCarveOut.PayoutBasis == PayoutBasis.EnterpriseValue && managementCarveOut.CarveOutBasis == CarveOutBasis.VariableRates);
        }
    }
}
