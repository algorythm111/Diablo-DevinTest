using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class RSAValidator : RestrictedAwardValidator<RSA>
    {
        public RSAValidator(IAwardValidationRepository repo) : base(repo)
        {
            
        }
    }
}
