using EM.BusinessLogic.Interfaces.Validation;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Validation
{
    public class MaskEntitiesValidationRepository : SessionInfoRepository
    {
        public MaskEntitiesValidationRepository(IOracleContext dbContext) : base(dbContext)
        {
        }
        [Transaction]
        public bool IsDuplicateName(string maskName, int companyId, int maskId)
        {
            return context.EMS_PARTICIPANT_MASK_ENTITY.Any(x => x.COMPANYID == companyId && x.MASKNAME == maskName.Trim() && (x.MASKID == null || x.MASKID != maskId) && x.ISDELETED != "Y");
        }
    }
}
