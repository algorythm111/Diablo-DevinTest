using EM.BusinessLogic.Companies.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Validation;
using EM.DTO.Companies;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Services
{
    public class CompanyPlanRuleService : ICompanyPlanRuleService
    {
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
            if(result.IsValid)
            {
                return _companyPlanRuleRepository.CreateRule(CompanyRuleDTO, userId);
            }
            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        public CompanyRuleDTO GetRule(Guid ruleUID)
        {
            if(ruleUID != null) 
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
    }
}
