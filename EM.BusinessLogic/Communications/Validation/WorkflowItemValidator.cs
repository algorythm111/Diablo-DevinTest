using FluentValidation;

namespace EM.BusinessLogic.Communications.Validation
{
    public class WorkflowItemValidator : AbstractValidator<WorkflowItem>
    {
        public WorkflowItemValidator()
        {
            RuleFor(x => x.Id).NotNull();
        }
    }
}