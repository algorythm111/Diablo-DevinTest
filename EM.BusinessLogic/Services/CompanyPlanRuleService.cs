using EM.BusinessLogic.Companies.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans.Validation;
using EM.DTO.Awards;
using EM.DTO.Companies;
using EM.DTO.Plans;
using FluentValidation;
using NewRelic.Api.Agent;
using Oracle.ManagedDataAccess.Client;
using Superpower.Model;
using System;
using System.Collections.Generic;
using System.Data;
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
            FluentValidation.Results.ValidationResult result = validator.Validate(companyRuleDTO);
            if (result.IsValid)
            {
                return await _companyPlanRuleRepository.UpdateRule(companyRuleDTO, userId);

            }
            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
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
            var isSuccess = true;
            bool isonlyRecal = savePlanRuleDTO.IsToRecalculate;
            StringBuilder errors = new StringBuilder();

            var updateTasks = new List<Task<ISaveResult>>();
            var removeTasks = new List<Task<ISaveResult>>();
            var newRules = new List<PlanRuleDTO>();

            if (savePlanRuleDTO.UpdatedRules != null && savePlanRuleDTO.UpdatedRules.Count > 0)
            {
                isonlyRecal = false;
                planId = planId != 0 ? planId : savePlanRuleDTO.UpdatedRules.FirstOrDefault().StockOptionPlanId;
                updateTasks.Add(_companyPlanRuleRepository.UpdateGrantRule(savePlanRuleDTO.UpdatedRules, companyId, userId, true));
            }

            if (savePlanRuleDTO.RemovedRules != null && savePlanRuleDTO.RemovedRules.Count > 0)
            {
                isonlyRecal = false;
                planId = planId != 0 ? planId : savePlanRuleDTO.RemovedRules.FirstOrDefault().StockOptionPlanId;
                removeTasks.Add(_companyPlanRuleRepository.UpdateGrantRule(savePlanRuleDTO.RemovedRules, companyId, userId, false));
            }

            if (savePlanRuleDTO.NewRules != null && savePlanRuleDTO.NewRules.Count > 0)
            {
                isonlyRecal = false;
                planId = planId != 0 ? planId : savePlanRuleDTO.NewRules.FirstOrDefault().StockOptionPlanId;
                newRules.AddRange(savePlanRuleDTO.NewRules);
            }

            var updateResults = await Task.WhenAll(updateTasks);
            var removeResults = await Task.WhenAll(removeTasks);
            var addResult = await _companyPlanRuleRepository.AddRule(newRules, userId);

            foreach (var result in updateResults)
            {
                isSuccess = isSuccess && result.Errors.Count == 0;
                if (result.Errors.Count > 0) errors.Append(result.Errors);
            }

            foreach (var result in removeResults)
            {
                isSuccess = isSuccess && result.Errors.Count == 0;
                if (result.Errors.Count > 0) errors.Append(result.Errors);
            }

            isSuccess = isSuccess && addResult.Errors.Count == 0;
            if (addResult.Errors.Count > 0) errors.Append(addResult.Errors);

            if (planId != 0 && isSuccess)
            {
                if (isonlyRecal)
                {
                    await _companyPlanRuleRepository.ReCalculateAll(companyId, planId);
                }
                return await _companyPlanRuleRepository.InitiateRuleEngine(planId, companyId, userId);
            }
            else
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(new List<string>() { NoRulesToUpdate });
            }
        }

        public async Task<ISaveResult> RecalculateCompanyRules(int companyId, int userId, Guid[] ruleUids)
        {
            return await _companyPlanRuleRepository.RecalculateCompanyRules(companyId, userId, ruleUids);
        }
        public async Task<ISaveResult> SavePlanRule(SavePlanRuleDTO savePlanRuleDTO, int companyId, int userId)
        {
            var isSuccess = true;
            StringBuilder errors = new StringBuilder();

            var updateTasks = new List<Task<ISaveResult>>();
            var removeTasks = new List<Task<ISaveResult>>();
            var newRules = new List<PlanRuleDTO>();

            if (savePlanRuleDTO.UpdatedRules != null && savePlanRuleDTO.UpdatedRules.Count > 0)
            {
                foreach (var rule in savePlanRuleDTO.UpdatedRules)
                {
                    updateTasks.Add(_companyPlanRuleRepository.UpdatePriority(rule, userId));
                }
            }

            if (savePlanRuleDTO.RemovedRules != null && savePlanRuleDTO.RemovedRules.Count > 0)
            {
                foreach (var rule in savePlanRuleDTO.RemovedRules)
                {
                    removeTasks.Add(_companyPlanRuleRepository.RemoveRule(rule, userId));
                }
            }

            if (savePlanRuleDTO.NewRules != null && savePlanRuleDTO.NewRules.Count > 0)
            {
                newRules.AddRange(savePlanRuleDTO.NewRules);
            }

            var updateResults = await Task.WhenAll(updateTasks);
            var removeResults = await Task.WhenAll(removeTasks);
            var addResult = await _companyPlanRuleRepository.AddRule(newRules, userId);

            foreach (var result in updateResults)
            {
                isSuccess = isSuccess && result.Errors.Count == 0;
                if (result.Errors.Count > 0) errors.Append(result.Errors);
            }

            foreach (var result in removeResults)
            {
                isSuccess = isSuccess && result.Errors.Count == 0;
                if (result.Errors.Count > 0) errors.Append(result.Errors);
            }

            isSuccess = isSuccess && addResult.Errors.Count == 0;
            if (addResult.Errors.Count > 0) errors.Append(addResult.Errors);

            if (!isSuccess)
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(new List<string>() { errors.ToString() });
            }
            else
            {
                return null;
            }
        }
        [Transaction]
        public async Task<ISaveResult> SetGrantRetirementEligibilityAsync(List<int> grantIds, int planId, bool isAward, int companyId, int userId)
        {
            return await _companyPlanRuleRepository.SetGrantRetirementEligibilityAsync(grantIds, planId, isAward, companyId, userId);
        }

        [Transaction]
        public GrantRERecalRuleMappingDTO GetCalculatedGrantREDate(int planId, int grantOrAwardId, bool isAward, bool isTaxRe)
        {
            if (planId > 0 && grantOrAwardId > 0)
            {
                GrantRERecalRuleMappingDTO grantRERecalRule = new GrantRERecalRuleMappingDTO();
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
