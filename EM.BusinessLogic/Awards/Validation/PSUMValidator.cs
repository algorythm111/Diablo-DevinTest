using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PSUMValidator : PerformanceRestrictedAwardValidator<PSUM>
    {
        public PSUMValidator(IAwardValidationRepository repo) : base(repo)
        {
            
        }
    }
}
