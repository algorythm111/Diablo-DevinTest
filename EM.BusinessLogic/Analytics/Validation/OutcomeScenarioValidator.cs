using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Analytics.Validation
{
    public class OutcomeScenarioValidator : AbstractValidator<OutcomeScenario>
    {
        public OutcomeScenarioValidator()
        {
            RuleFor(x => x.Name.Length).LessThanOrEqualTo(55)
                .WithMessage("\"Scenario Name\" length 55 chars");

            RuleFor(x => x.ExitDate).NotNull()
                .WithMessage("\"Exit Date\" is required");

            RuleFor(x => x.EnterpriseValue).InclusiveBetween(0, 999999999999.99M)
                .WithMessage("\"Enterprise Value\" must be positive and less than $999,999,999,999.99");

            RuleFor(x => x.InvestorBuyInValue)
                .GreaterThanOrEqualTo(0)
                .When(s => s.ScenarioType == Enums.OutcomeScenarioType.PIU)
                .WithMessage("\"Investor Bu-In Value\" must be positive");

            RuleFor(x => -1 * x.EnterpriseValue).LessThanOrEqualTo(x => x.TotalScenarioAdjustments)
                .WithMessage("The negative amount of the Total Adjustments should not be greater than the positive amount of the \"Enterprise Value\"");
        }
    }
}
