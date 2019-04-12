using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PSSBValidator : PerformanceRestrictedAwardValidator<PSSB>
    {
        public PSSBValidator(IAwardValidationRepository repo) : base(repo)
        {
            
        }
    }
}
