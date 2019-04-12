using EM.BusinessLogic.Interfaces.Validation;

namespace EM.Entities.Repositories.Validation
{
    public class CompanyValidationRepository : SessionInfoRepository, ICompanyValidationRepository
    {
        public CompanyValidationRepository(IOracleContext dbContext) : base(dbContext)
        {
        }
    }
}
