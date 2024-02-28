using System;
using System.Linq;
using EM.BusinessLogic.Interfaces.Validation;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories.Validation
{
    public class CompanyRuleValidationRepository : SessionInfoRepository, ICompanyRuleValidationRepository
    {
        public CompanyRuleValidationRepository(IOracleContext oracleContext) : base(oracleContext)
        {
            
        }

        [Transaction]
        public bool IsDuplicateName(string ruleId, int companyId, Guid ruleUId)
        {
            return context.BS__EMS_Company_Rule.FirstOrDefault(x => x.COMPANYID == companyId && x.RULEID == ruleId.Trim() && (x.RULEUID == Guid.Empty || x.RULEUID != ruleUId) && x.ISDELETED != "Y") != null;
        }
    }
}
