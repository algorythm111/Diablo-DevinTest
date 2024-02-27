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
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    public class CompanyPlanRuleService : ICompanyPlanRuleService
    {
        private const string RuleNotFound = "Could not find the rule to delete.";
        private const string RuleAssociatedWithPlan = "RE rule is linked to {0} plan.";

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

        public ISaveResult CreateRule(CompanyRuleDTO companyRuleDTO, int userId)
        {
            CompanyRuleValidator validator = new CompanyRuleValidator(_companyRuleValidationRepository);
            FluentValidation.Results.ValidationResult result = validator.Validate(companyRuleDTO);
            if (result.IsValid)
            {
                return _companyPlanRuleRepository.CreateRule(companyRuleDTO, userId);
            }
            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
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

        public ISaveResult UpdateRule(CompanyRuleDTO companyRuleDTO, int userId)
        {
            CompanyRuleValidator validator = new CompanyRuleValidator(_companyRuleValidationRepository);
            FluentValidation.Results.ValidationResult result = validator.Validate(companyRuleDTO);
            if (result.IsValid)
            {
                return _companyPlanRuleRepository.UpdateRule(companyRuleDTO, userId);

            }
            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        /// <summary>
        ///  Delete Company level plan's rule.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<ISaveResult> DeleteCompanyLevelPlanRuleAsync(int companyId, Guid ruleId)
        {
            var errResult = new ResultErrorFactory();
            var (id, planName) = await _companyPlanRuleRepository.GetCompanyLevelPlanRuleAsync(companyId, ruleId);
            if (id == Guid.Empty)
            {
                return errResult.GetErrorResult(new[] { RuleNotFound });
            }
            if (!string.IsNullOrWhiteSpace(planName))
            {
                return errResult.GetErrorResult(new[] { string.Format(RuleAssociatedWithPlan, planName) });
            }

            return await _companyPlanRuleRepository.DeleteCompanyLevelPlanRuleAsync(companyId, ruleId);
        }

        public List<PlanRuleDTO> GetPlanRules(int planId)
        {
            return _companyPlanRuleRepository.GetPlanRules(planId);
        }

        public ISaveResult AddRule(PlanRuleDTO planRuleDTO, int userId)
        {
            PlanRuleValidator validator = new PlanRuleValidator(_planRuleValidationRepository);
            FluentValidation.Results.ValidationResult result = validator.Validate(planRuleDTO);
            if (result.IsValid)
            {
                return _companyPlanRuleRepository.AddRule(planRuleDTO, userId);
            }
            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        public ISaveResult UpdatePriority(PlanRuleDTO planRuleDTO, int userId)
        {
            PlanRuleValidator validator = new PlanRuleValidator(_planRuleValidationRepository);
            FluentValidation.Results.ValidationResult result = validator.Validate(planRuleDTO);
            if (result.IsValid)
            {
                return _companyPlanRuleRepository.UpdatePriority(planRuleDTO, userId);

            }
            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        public ISaveResult RemoveRule(PlanRuleDTO planRuleDTO, int userId)
        {
            return _companyPlanRuleRepository.RemoveRule(planRuleDTO, userId);
        }
    }
}
