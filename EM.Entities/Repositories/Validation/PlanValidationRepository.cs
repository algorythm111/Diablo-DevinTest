using EM.BusinessLogic.Interfaces.Validation;

namespace EM.Entities.Repositories.Validation
{
    public class PlanValidationRepository : SessionInfoRepository, IPlanValidationRepository
    {
        public PlanValidationRepository(IOracleContext dbContext) : base(dbContext)
        {
        }
    }
}
