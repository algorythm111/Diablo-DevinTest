using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class CRSUValidator : RestrictedAwardValidator<CRSU>
    {
        public CRSUValidator(IAwardValidationRepository repo) : base(repo)
        {
            
        }
    }
}
