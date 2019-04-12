using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PSUBValidator : PerformanceRestrictedAwardValidator<PSUB>
    {
        public PSUBValidator(IAwardValidationRepository repo) : base(repo)
        {
            
        }
    }
}
