using System;
using System.Data;
using System.Linq;
using EM.BusinessLogic.Interfaces.Validation;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories.Validation
{
    public class PlanRuleValidationRepository : SessionInfoRepository, IPlanRuleValidationRepository
    {
        public PlanRuleValidationRepository(IOracleContext oracleContext) : base(oracleContext)
        {
            
        }

        [Transaction]
        public bool IsPriorityUnique(Guid ruleUId, int stockOptionPlanId, int priority)
        {
            return context.BS__EMS_Plan_Company_Rule.FirstOrDefault(x => x.STOCKOPTIONPLANID == stockOptionPlanId && x.PRIORITYOFRULE == priority && (x.RULEUID == Guid.Empty || x.RULEUID != ruleUId) && x.ISDELETED != "Y") != null;
        }
    }
}
