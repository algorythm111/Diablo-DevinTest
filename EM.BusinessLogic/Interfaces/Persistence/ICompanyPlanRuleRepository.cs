using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Companies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICompanyPlanRuleRepository
    {
        List<CompanyRuleGrantTypeMappingDTO> GetGrantTypes();
        List<CompanyRuleDTO> GetRules(int companyID);
        CompanyRuleDTO GetRule(Guid ruleUID);
        ISaveResult UpdateRule(CompanyRuleDTO CompanyRuleDTO, int userId);
        ISaveResult CreateRule(CompanyRuleDTO CompanyRuleDTO, int userId);
    }
}
