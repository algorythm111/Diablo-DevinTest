using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class RSPValidator : RestrictedAwardValidator<RSP>
    {
        public RSPValidator(IAwardValidationRepository repo) : base(repo)
        {
            
        }
    }
}
