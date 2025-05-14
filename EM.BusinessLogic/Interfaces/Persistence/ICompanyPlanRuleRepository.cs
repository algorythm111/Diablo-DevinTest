using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Plans;
using EM.DTO.Awards;
using EM.DTO.Companies;
using EM.DTO.Plans;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICompanyPlanRuleRepository
    {
        List<CompanyRuleGrantTypeMappingDTO> GetGrantTypes();
        List<CompanyRuleDTO> GetRules(int companyID);
        CompanyRuleDTO GetRule(long ruleUID);
        Task<ISaveResult> UpdateRule(CompanyRuleDTO CompanyRuleDTO, int userId);
        ISaveResult<long> CreateRule(CompanyRuleDTO CompanyRuleDTO, int userId);
        Task<ISaveResult> UpdatePriority(PlanRuleDTO planRuleDTO, int userId);
        Task<ISaveResult> RemoveRule(PlanRuleDTO planRuleDTO, int userId);
        /// <summary>
        ///  Delete Company level plan's rule.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteCompanyLevelPlanRuleAsync(int companyId, int userId, long ruleId);

        /// <summary>
        /// Get the company level plan's rule(s).
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        Task<(long, string)> GetCompanyLevelPlanRuleAsync(int companyId, long ruleId);
        PlanSettingDTO GetPlanRules(int planId);
        Task<ISaveResult> AddRule(List<PlanRuleDTO> newRules, int userId);
        Task<ISaveResult> UpdateGrantRule(List<PlanRuleDTO> planDtos, int companyId, int userId, bool isupdate = false);
        Task<ISaveResult> InitiateRuleEngine(int planId, int companyId, int userId);
        Task<ISaveResult> RecalculateCompanyRules(int companyId, int userId, long[] ruleUids);
        Task<ISaveResult> SetGrantRetirementEligibilityAsync(List<int> grantIds, int planId, bool isAward, int companyId, int userId);
        Task ReCalculateAll(int companyId, int stockOptionPlanId);
        Tuple<DateTime?, long?> GetCalculatedGrantREDate(int planId, int grantOrAwardId, bool isAward, bool isTaxRe);
        string GetRuleId(long RuleUid);
        Task<IList<string>> GetRERuleByParticipantAttributeId(decimal ParticipantAttributeId);
        Task<Tuple<bool, StringBuilder>> SavePlanRuleAndRecalculate(
            List<PlanRuleDTO> updateRules,
            List<PlanRuleDTO> removeRules,
            List<PlanRuleDTO> newRules,
            int companyId,
            int userId,
            StringBuilder errors);

        /// <summary>
        /// Saves a share setting of a plan
        /// </summary>
        /// <param name="planRetirementEligibilitySetting"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task <ISaveResult> SaveShareSettings(PlanRetirementEligibilitySetting planRetirementEligibilitySetting, long companyId, long userId);
    }
}
