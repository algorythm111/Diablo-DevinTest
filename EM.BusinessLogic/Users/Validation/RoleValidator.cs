using FluentValidation;

namespace EM.BusinessLogic.Users.Validation
{
    public class RoleValidator : AbstractValidator<Role>
    {
        public RoleValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Id).GreaterThan(0);
        }

    }
}
