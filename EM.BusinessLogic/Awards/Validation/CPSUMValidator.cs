using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class CPSUMValidator : PerformanceRestrictedAwardValidator<CPSUM>
    {
        public CPSUMValidator(IAwardValidationRepository repo) : base(repo)
        {
            
        }
    }
}
