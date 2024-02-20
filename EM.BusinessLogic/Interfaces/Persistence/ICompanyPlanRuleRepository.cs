using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICompanyPlanRuleRepository
    {
        List<CompanyRule> GetRules(int companyID);

        /// <summary>
        ///  Delete Company level plan's rule.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="ruleIds"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteCompanyLevelPlanRuleAsync(int companyId, Guid[] ruleIds);
    }
}
