using EM.BusinessLogic.Interfaces.Validation;
using EM.DTO.Plans;
using FluentValidation;
using NewRelic.Api.Agent;
using System;

namespace EM.BusinessLogic.Plans.Validation
{
    public class PlanRuleValidator : AbstractValidator<PlanRuleDTO>
    {
        public PlanRuleValidator(IPlanRuleValidationRepository repo)
        {
            RuleFor(x => x.RuleUId).NotEmpty();
            RuleFor(x => x.StockOptionPlanId).NotEmpty();
            RuleFor(x => x.Priority).NotEmpty();
            RuleFor(x => x).Must(x => IsPriorityUnique(repo, x.RuleUId, x.StockOptionPlanId, x.Priority)).WithMessage("Please add unique priority to rule.");
        }

        [Transaction]
        public bool IsPriorityUnique(IPlanRuleValidationRepository repo, Guid ruleUId, int stockOptionPlanId, int priority)
        {
            return !repo.IsPriorityUnique(ruleUId, stockOptionPlanId, priority);
        }
    }
}
