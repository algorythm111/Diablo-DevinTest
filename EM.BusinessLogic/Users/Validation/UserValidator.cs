using FluentValidation;

namespace EM.BusinessLogic.Users.Validation
{
    public class UserValidator : AbstractValidator<User>
    {

        public UserValidator()
        {
            RuleFor(a => a.FirstName).NotEmpty().When(a => a.Id > 0);
            RuleFor(a => a.LastName).NotEmpty().When(a => a.Id > 0);
        }

        
    }
}