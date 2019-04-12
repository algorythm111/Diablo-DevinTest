using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class RSUValidator : RestrictedAwardValidator<RSU>
    {
        public RSUValidator(IAwardValidationRepository repo) : base(repo)
        {
            
        }
    }
}
