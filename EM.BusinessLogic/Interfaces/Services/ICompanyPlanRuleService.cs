using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Awards;
using EM.DTO.Companies;
using EM.DTO.Plans;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface ICompanyPlanRuleService
    {
        List<CompanyRuleDTO> GetRules(int companyID);
        CompanyRuleDTO GetRule(long ruleUID);
        Task<ISaveResult> UpdateRule(CompanyRuleDTO CompanyRuleDTO, int userId);
        ISaveResult<long> CreateRule(CompanyRuleDTO CompanyRuleDTO, int userId);
        List<CompanyRuleGrantTypeMappingDTO> GetGrantTypes();
        List<PlanRuleDTO> GetPlanRules(int planId);

        /// <summary>
        ///  Delete Company level plan's rule.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteCompanyLevelPlanRuleAsync(int companyId, int userId, long ruleId);
        Task<ISaveResult> SavePlanRule(SavePlanRuleDTO savePlanRuleDTO, int companyId, int userId);
        Task<ISaveResult> SetGrantRetirementEligibilityAsync(List<int> grantIds, int planId, bool isAward, int companyId, int userId);
        Task<ISaveResult> SavePlanRuleAndRecalculate(SavePlanRuleDTO savePlanRuleDTO, int companyId, int userId);
        Task<ISaveResult> RecalculateCompanyRules(int companyId, int userId, long[] ruleUids);
        GrantRetirementEligibilityRecalRuleMappingDTO GetCalculatedGrantREDate(int planId, int grantOrAwardId, bool isAward, bool isTaxRe);
    }
}
