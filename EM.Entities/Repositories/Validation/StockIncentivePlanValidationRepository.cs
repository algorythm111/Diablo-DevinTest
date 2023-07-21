using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Interfaces.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EM.Entities.Repositories.Validation
{
    public class StockIncentivePlanValidationRepository : SessionInfoRepository, IStockIncentivePlanValidationRepository
    {
        public StockIncentivePlanValidationRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        public bool IsDuplicateGrantNumber(string grantNumber, int planId)
        {
            if (string.IsNullOrEmpty(grantNumber) || planId == 0) { 
                return false;
            }

            var rs_award = context.EMS_RS_AWARDS.FirstOrDefault(a => a.STOCKOPTIONPLANID == planId && a.AWARDNUMBER == grantNumber);
            if (rs_award == null)
            {
                return context.BS__EMS_OPTION_GRANTS.FirstOrDefault(a => a.STOCKOPTIONPLANID == planId && a.GRANTNUMBER == grantNumber) != null;
            }
            return true;
        }
    }
}
