using FluentValidation;

namespace EM.BusinessLogic.Users.Validation
{
    public class UserAccountValidator : AbstractValidator<UserAccount>
    {

        public UserAccountValidator()
        {
            RuleFor(ua => ua.Id).NotEmpty();
        }

        
    }
}
