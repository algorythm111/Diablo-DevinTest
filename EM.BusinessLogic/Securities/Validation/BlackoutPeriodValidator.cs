using FluentValidation;

namespace EM.BusinessLogic.Securities.Validation
{
    class BlackoutPeriodValidator : AbstractValidator<BlackoutPeriod>
    {
        public BlackoutPeriodValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.BlackoutStart).NotEmpty();
            RuleFor(x => x.BlackoutEnd).NotEmpty();
            RuleFor(x => x.BlackoutAssignment).SetValidator(new BlackoutAssignmentValidator());
            RuleFor(x => x.BlackoutMethods).NotEmpty(); 
        }
    }
}
