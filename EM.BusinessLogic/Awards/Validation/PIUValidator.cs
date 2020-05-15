using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PIUValidator : ProfitInterestValidator<PIU>
    {
        public PIUValidator(IAwardValidationRepository repo) : base(repo)
        {

        }
    }
}
