using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class PlanValidator : LinkBaseValidator<Plan>
    {
        public PlanValidator()
        {
            RuleFor(x => x.StockOptionPlanId).GreaterThan(0);
        }
    }
}
