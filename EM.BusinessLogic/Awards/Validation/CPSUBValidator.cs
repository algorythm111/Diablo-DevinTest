using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class CPSUBValidator : PerformanceRestrictedAwardValidator<CPSUB>
    {
        public CPSUBValidator(IAwardValidationRepository repo) : base(repo)
        {
            
        }
    }
}
