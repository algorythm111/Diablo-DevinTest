using System.Linq;
using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Interfaces.Validation;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories.Validation
{
    public class AnalyticsValidationRepository : SessionInfoRepository, IAnalyticsValidationRepository
    {
        public AnalyticsValidationRepository(IOracleContext oracleContext)
            : base(oracleContext)
        {
        }

        [Trace]
        public bool IsUniqueCarveOutName(ManagementCarveOut carveOut)
        {
            return !context.EMS_CARVE_OUTS
                .Any(x => x.COMPANYID == carveOut.CompanyId
                    && x.CARVEOUTNAME == carveOut.CarveOutName.Trim()
                    && x.CARVEOUTID != carveOut.Id
                );
        }
    }
}
