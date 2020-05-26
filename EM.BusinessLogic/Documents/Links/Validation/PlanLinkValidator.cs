using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class PlanLinkValidator : LinkBaseValidator<PlanLink>
    {
        public PlanLinkValidator()
        {
            RuleFor(x => x.StockOptionPlanId).GreaterThan(0);
        }
    }
}
