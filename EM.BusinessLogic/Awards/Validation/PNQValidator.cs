using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PNQValidator : PerformanceStockOptionValidator<PNQ>
    {
        public PNQValidator(IAwardValidationRepository repo) : base (repo)
        {
            
        }
    }
}
