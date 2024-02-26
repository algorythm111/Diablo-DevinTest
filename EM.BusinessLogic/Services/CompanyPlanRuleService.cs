using EM.BusinessLogic.Companies.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Validation;
using EM.DTO.Companies;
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

        public CompanyPlanRuleService(ICompanyPlanRuleRepository companyPlanRuleRepository, ICompanyRuleValidationRepository companyRuleValidationRepository)
        {
            _companyPlanRuleRepository = companyPlanRuleRepository;
            _companyRuleValidationRepository = companyRuleValidationRepository;
        }

        public ISaveResult CreateRule(CompanyRuleDTO CompanyRuleDTO, int userId)
        {
            CompanyRuleValidator validator = new CompanyRuleValidator(_companyRuleValidationRepository);
            FluentValidation.Results.ValidationResult result = validator.Validate(CompanyRuleDTO);
            if (result.IsValid)
            {
                return _companyPlanRuleRepository.CreateRule(CompanyRuleDTO, userId);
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

        public ISaveResult UpdateRule(CompanyRuleDTO CompanyRuleDTO, int userId)
        {
            CompanyRuleValidator validator = new CompanyRuleValidator(_companyRuleValidationRepository);
            FluentValidation.Results.ValidationResult result = validator.Validate(CompanyRuleDTO);
            if (result.IsValid)
            {
                return _companyPlanRuleRepository.UpdateRule(CompanyRuleDTO, userId);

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

    }
}
