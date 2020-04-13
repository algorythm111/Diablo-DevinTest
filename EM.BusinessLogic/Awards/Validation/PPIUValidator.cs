using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PPIUValidator : PerformanceProfitInterestValidator<PPIU>
    {
        public PPIUValidator(IAwardValidationRepository repo) : base(repo)
        {

        }
    }
}
