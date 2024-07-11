using EM.BusinessLogic.Companies.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Validation;
using EM.DTO.Awards;
using EM.DTO.Companies;
using EM.DTO.Plans;
using FluentValidation;
using NewRelic.Api.Agent;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    public class CompanyPlanRuleService : ICompanyPlanRuleService
    {
        private const string RuleNotFound = "Could not find the rule to delete.";
        private const string RuleCanNotBeDeleted = "Rule cannot be deleted.";
        private const string RuleAssociatedWithPlan = "Rule is linked to plan : {0} ";
        private const string NoRulesToUpdate = "No Change in rules and priorities detected to save.";

        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<FileManagerService>();
        private readonly ICompanyPlanRuleRepository _companyPlanRuleRepository;
        private readonly ICompanyRuleValidationRepository _companyRuleValidationRepository;

        public CompanyPlanRuleService(ICompanyPlanRuleRepository companyPlanRuleRepository, ICompanyRuleValidationRepository companyRuleValidationRepository)
        {
            _companyPlanRuleRepository = companyPlanRuleRepository;
            _companyRuleValidationRepository = companyRuleValidationRepository;
        }

        public ISaveResult<Guid> CreateRule(CompanyRuleDTO companyRuleDTO, int userId)
        {
            CompanyRuleValidator validator = new CompanyRuleValidator(_companyRuleValidationRepository);
            validator.ValidateAndThrow(companyRuleDTO);
            return _companyPlanRuleRepository.CreateRule(companyRuleDTO, userId);
        }

        public CompanyRuleDTO GetRule(Guid ruleUID)
        {
            if (ruleUID != null)
            {
                return _companyPlanRuleRepository.GetRule(ruleUID);
            }
            return null;
        }

        public List<CompanyRuleDTO> GetRules(int companyID)
        {
            return _companyPlanRuleRepository.GetRules(companyID);
        }

        public List<CompanyRuleGrantTypeMappingDTO> GetGrantTypes()
        {
            return _companyPlanRuleRepository.GetGrantTypes();
        }

        public async Task<ISaveResult> UpdateRule(CompanyRuleDTO companyRuleDTO, int userId)
        {
            CompanyRuleValidator validator = new CompanyRuleValidator(_companyRuleValidationRepository);
            await validator.ValidateAndThrowAsync(companyRuleDTO);
            return await _companyPlanRuleRepository.UpdateRule(companyRuleDTO, userId);
        }

        /// <inheritdoc cref="ICompanyPlanRuleService.DeleteCompanyLevelPlanRuleAsync"/>
        [Transaction]
        public async Task<ISaveResult> DeleteCompanyLevelPlanRuleAsync(int companyId, int userId, Guid ruleId)
        {
            var errResult = new ResultErrorFactory();
            var (id, planName) = await _companyPlanRuleRepository.GetCompanyLevelPlanRuleAsync(companyId, ruleId);
            if (id == Guid.Empty)
            {
                return errResult.GetErrorResult(new[] { RuleNotFound });
            }
            if (!string.IsNullOrWhiteSpace(planName))
            {
                return errResult.GetErrorResult(new[] { RuleCanNotBeDeleted, string.Format(RuleAssociatedWithPlan, planName) });
            }

            return await _companyPlanRuleRepository.DeleteCompanyLevelPlanRuleAsync(companyId, userId, ruleId);
        }

        public List<PlanRuleDTO> GetPlanRules(int planId)
        {
            return _companyPlanRuleRepository.GetPlanRules(planId);
        }

        public async Task<ISaveResult> SavePlanRuleAndRecalculate(SavePlanRuleDTO savePlanRuleDTO, int companyId, int userId)
        {
            int planId = savePlanRuleDTO.StockOptionPlanId != 0 ? savePlanRuleDTO.StockOptionPlanId : 0;
            bool isOnlyRecal = savePlanRuleDTO.IsToRecalculate;
            StringBuilder errors = new StringBuilder();

            var isSuccess = await ProcessRules(savePlanRuleDTO, companyId, userId, errors);

            if (!isSuccess)
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(new List<string> { errors.ToString() });
            }

            if (planId != 0 && isSuccess)
            {
                if (isOnlyRecal)
                {
                    await _companyPlanRuleRepository.ReCalculateAll(companyId, planId);
                }
                return await _companyPlanRuleRepository.InitiateRuleEngine(planId, companyId, userId);
            }
            else
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(new List<string> { NoRulesToUpdate });
            }
        }

        public async Task<ISaveResult> RecalculateCompanyRules(int companyId, int userId, Guid[] ruleUids)
        {
            return await _companyPlanRuleRepository.RecalculateCompanyRules(companyId, userId, ruleUids);
        }

        public async Task<ISaveResult> SavePlanRule(SavePlanRuleDTO savePlanRuleDTO, int companyId, int userId)
        {
            StringBuilder errors = new StringBuilder();
            var isSuccess = await ProcessRules(savePlanRuleDTO, companyId, userId, errors);

            if (!isSuccess)
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(new List<string> { errors.ToString() });
            }

            return null;
        }

        private async Task<bool> ProcessRules(SavePlanRuleDTO savePlanRuleDTO, int companyId, int userId, StringBuilder errors)
        {
            var isSuccess = true;
            var updateRules = new List<PlanRuleDTO>();
            var removeRules = new List<PlanRuleDTO>();
            var newRules = new List<PlanRuleDTO>();

            if (savePlanRuleDTO.UpdatedRules != null && savePlanRuleDTO.UpdatedRules.Count > 0)
            {
                updateRules.AddRange(savePlanRuleDTO.UpdatedRules);
            }

            if (savePlanRuleDTO.RemovedRules != null && savePlanRuleDTO.RemovedRules.Count > 0)
            {
                removeRules.AddRange(savePlanRuleDTO.RemovedRules);
            }

            if (savePlanRuleDTO.NewRules != null && savePlanRuleDTO.NewRules.Count > 0)
            {
                newRules.AddRange(savePlanRuleDTO.NewRules);
            }

            var transactionResult = await _companyPlanRuleRepository.SavePlanRuleAndRecalculate(updateRules, removeRules, newRules, companyId, userId, errors);
            isSuccess = transactionResult.Item1;

            return isSuccess;
        }

        [Transaction]
        public async Task<ISaveResult> SetGrantRetirementEligibilityAsync(List<int> grantIds, int planId, bool isAward, int companyId, int userId)
        {
            return await _companyPlanRuleRepository.SetGrantRetirementEligibilityAsync(grantIds, planId, isAward, companyId, userId);
        }

        [Transaction]
        public GrantRetirementEligibilityRecalRuleMappingDTO GetCalculatedGrantREDate(int planId, int grantOrAwardId, bool isAward, bool isTaxRe)
        {
            if (planId > 0 && grantOrAwardId > 0)
            {
                GrantRetirementEligibilityRecalRuleMappingDTO grantRERecalRule = new GrantRetirementEligibilityRecalRuleMappingDTO();
                var caldate =  _companyPlanRuleRepository.GetCalculatedGrantREDate(planId, grantOrAwardId, isAward, isTaxRe);
                if(caldate != null && caldate.Item1 != null && caldate.Item2 != null)
                {
                    grantRERecalRule.ReCalculatedDate = caldate.Item1.Value;
                    grantRERecalRule.RuleUId = caldate.Item2.Value;
                    grantRERecalRule.RuleName =  _companyPlanRuleRepository.GetRuleId(caldate.Item2.Value);
                }
                return grantRERecalRule;

            }
            else return null;
        }
    }
}
