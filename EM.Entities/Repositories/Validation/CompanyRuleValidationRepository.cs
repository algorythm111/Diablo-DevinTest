using System;
using System.Linq;
using EM.BusinessLogic.Interfaces.Validation;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories.Validation
{
    public class CompanyRuleValidationRepository : SessionInfoRepository, ICompanyRuleValidationRepository
    {
        public CompanyRuleValidationRepository(IOracleContext oracleContext) : base(oracleContext)
        {

        }

        [Trace]
        public bool IsDuplicateName(string ruleId, int companyId, long ruleUId)
        {
            return context.BS__EMS_COMPANY_RULE.Any(x => x.COMPANYID == companyId && x.RULEID == ruleId.Trim() && (x.RULEUID < 0 || x.RULEUID != ruleUId));
        }
    }
}
