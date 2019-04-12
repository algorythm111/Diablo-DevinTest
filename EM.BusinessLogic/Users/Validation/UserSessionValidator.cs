using FluentValidation;

namespace EM.BusinessLogic.Users.Validation
{
    public class UserSessionValidator : AbstractValidator<UserSession>
    {

        public UserSessionValidator()
        {
            RuleFor(session => session.SUID).NotEmpty();
            RuleFor(session => session.LoginId).NotEmpty();
        }

        
    }
}
