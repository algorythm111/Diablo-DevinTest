using FluentValidation;

namespace EM.BusinessLogic.Equityholders.Validation
{
    public class EquityHolderGroupValidator : AbstractValidator<EquityHolderGroup>
    {
        public EquityHolderGroupValidator()
        {
            this.RuleFor(g => g.GroupMembers).NotEmpty().WithMessage("Group must contain at least one member");
        }
    }
}
