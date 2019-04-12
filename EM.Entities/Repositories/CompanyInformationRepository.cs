using EM.BusinessLogic.Interfaces.Persistence;

namespace EM.Entities.Repositories
{
    public class CompanyInformationRepository : SessionInfoRepository, ICompanyInformationRepository
    {
        public CompanyInformationRepository(IOracleContext dbContext) : base(dbContext)
        {
        }
    }
}