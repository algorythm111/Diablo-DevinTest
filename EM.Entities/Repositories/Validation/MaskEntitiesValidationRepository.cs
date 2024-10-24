using EM.BusinessLogic.Interfaces.Validation;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Validation
{
    public class MaskEntitiesValidationRepository : SessionInfoRepository, IMaskEntitiesValidationRepository
    {
        public MaskEntitiesValidationRepository(IOracleContext dbContext) : base(dbContext)
        {
        }
        [Trace]
        public bool IsDuplicateName(string maskName, int companyId)
        {
            return context.EMS_EQUITYHOLDER_MASK_ENTITY.Any(x => x.COMPANYID == companyId && x.MASKNAME.ToUpper() == maskName.Trim().ToUpper() && x.ISDELETED != "Y");
        }
    }
}
