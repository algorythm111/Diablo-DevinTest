using EM.BusinessLogic.Companies.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans.Validation;
using EM.DTO.Companies;
using EM.DTO.Plans;
using NewRelic.Api.Agent;
using Superpower.Model;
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
        private readonly IPlanRuleValidationRepository _planRuleValidationRepository;

        public CompanyPlanRuleService(ICompanyPlanRuleRepository companyPlanRuleRepository, ICompanyRuleValidationRepository companyRuleValidationRepository, IPlanRuleValidationRepository planRuleValidationRepository)
        {
            _companyPlanRuleRepository = companyPlanRuleRepository;
            _companyRuleValidationRepository = companyRuleValidationRepository;
            _planRuleValidationRepository = planRuleValidationRepository;
        }

        public ISaveResult<Guid> CreateRule(CompanyRuleDTO companyRuleDTO, int userId)
        {
            CompanyRuleValidator validator = new CompanyRuleValidator(_companyRuleValidationRepository);
            FluentValidation.Results.ValidationResult result = validator.Validate(companyRuleDTO);
            if (result.IsValid)
            {
                return _companyPlanRuleRepository.CreateRule(companyRuleDTO, userId);
            }
            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResultGeneric(result);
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

        private ISaveResult AddRule(List<PlanRuleDTO> planRuleDTO, int userId)
        {
            var errResult = new ResultErrorFactory();
            foreach ( var rule in planRuleDTO)
            {
                PlanRuleValidator validator = new PlanRuleValidator(_planRuleValidationRepository);
                FluentValidation.Results.ValidationResult result = validator.Validate(rule);
                if (!result.IsValid)
                {
                    return errResult.GetErrorResult(result);
                }
            }

            return null;
        }

        private ISaveResult UpdatePriority(List<PlanRuleDTO> planRuleDTO, int userId)
        {
            var errResult = new ResultErrorFactory();
            foreach (var rule in planRuleDTO)
            {
                PlanRuleValidator validator = new PlanRuleValidator(_planRuleValidationRepository);
                FluentValidation.Results.ValidationResult result = validator.Validate(rule);
                if (!result.IsValid)
                {
                    return errResult.GetErrorResult(result);
                }
            }
         
            return null;
        }

        public async Task<ISaveResult> SavePlanRuleAndRecalculate(SavePlanRuleDTO savePlanRuleDTO, int companyId, int userId)
        {
            int planId = 0;
            var isSuccess = true;
            if (savePlanRuleDTO.UpdatedRules != null && savePlanRuleDTO.UpdatedRules.Count > 0)
            {
                planId = savePlanRuleDTO.UpdatedRules.FirstOrDefault().StockOptionPlanId;
                var result = await _companyPlanRuleRepository.UpdateGrantRule(savePlanRuleDTO.UpdatedRules, companyId, userId, true);
                isSuccess = isSuccess && result.Errors.Count == 0;
            }
            if (savePlanRuleDTO.RemovedRules != null && savePlanRuleDTO.RemovedRules.Count > 0)
            {
                planId = savePlanRuleDTO.RemovedRules.FirstOrDefault().StockOptionPlanId;
                var result = await _companyPlanRuleRepository.UpdateGrantRule(savePlanRuleDTO.RemovedRules, companyId, userId, false);
                isSuccess = isSuccess && result.Errors.Count == 0;
            }
            if (savePlanRuleDTO.NewRules != null && savePlanRuleDTO.NewRules.Count > 0)
            {
                planId = savePlanRuleDTO.NewRules.FirstOrDefault().StockOptionPlanId;
                var result = await _companyPlanRuleRepository.AddRule(savePlanRuleDTO.NewRules, userId);
                isSuccess = isSuccess && result.Errors.Count == 0;
            }
            if ((planId != 0 && isSuccess) || savePlanRuleDTO.IsToRecalculate)
            {
                return await _companyPlanRuleRepository.InitiateRuleEngine(planId, companyId, userId, savePlanRuleDTO.IsTriggerReport);
            }
            else
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(new List<string>() { NoRulesToUpdate });
            }
        }

        public async Task<ISaveResult> SavePlanRule(SavePlanRuleDTO savePlanRuleDTO, int companyId, int userId)
        {
            var isSuccess = true;
            StringBuilder errors = new StringBuilder();
            if (savePlanRuleDTO.UpdatedRules != null && savePlanRuleDTO.UpdatedRules.Count > 0)
            {
                foreach (var rule in savePlanRuleDTO.RemovedRules)
                {
                    var result = await _companyPlanRuleRepository.UpdatePriority(rule, userId);
                    isSuccess = isSuccess && result.Errors.Count == 0;
                    if (!isSuccess) { errors.Append(result.Errors); }
                }
            }
            if (savePlanRuleDTO.RemovedRules != null && savePlanRuleDTO.RemovedRules.Count > 0)
            {
                foreach (var rule in savePlanRuleDTO.RemovedRules)
                {
                    var result = await _companyPlanRuleRepository.RemoveRule(rule, userId);
                    isSuccess = isSuccess && result.Errors.Count == 0;
                    if (!isSuccess) { errors.Append(result.Errors); }
                }
            }
            if (savePlanRuleDTO.NewRules != null && savePlanRuleDTO.NewRules.Count > 0)
            {
                var result = await _companyPlanRuleRepository.AddRule(savePlanRuleDTO.NewRules, userId);
                isSuccess = isSuccess && result.Errors.Count == 0;
                if (!isSuccess) { errors.Append(result.Errors); }
            }
            if(!isSuccess)
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(new List<string>() { errors.ToString() });
            }
            else
            {
                return null;
            }
        }
    }
}
