using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PSSMValidator : PerformanceRestrictedAwardValidator<PSSM>
    {
        public PSSMValidator(IAwardValidationRepository repo) : base(repo)
        {
            
        }
    }
}
