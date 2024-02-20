using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICompanyPlanRuleRepository
    {
        /// <summary>
        ///  Delete Company level plan's rule.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="ruleIds"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteCompanyLevelPlanRuleAsync(int companyId, Guid[] ruleIds);
    }
}
