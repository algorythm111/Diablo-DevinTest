using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Companies;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Services
{
    public class CompanyPlanRuleService : ICompanyPlanRuleService
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<FileManagerService>();
        private readonly ICompanyPlanRuleRepository _companyPlanRuleRepository;

        public CompanyPlanRuleService(ICompanyPlanRuleRepository companyPlanRuleRepository)
        {
            _companyPlanRuleRepository = companyPlanRuleRepository;
        }

        public ISaveResult CreateRule(CompanyRuleDTO CompanyRuleDTO, int userId)
        {
            return _companyPlanRuleRepository.CreateRule(CompanyRuleDTO,userId);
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

        public ISaveResult UpdateRule(CompanyRuleDTO CompanyRuleDTO, int userId)
        {
            return _companyPlanRuleRepository.UpdateRule(CompanyRuleDTO, userId);
        }
    }
}
