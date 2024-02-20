using EM.BusinessLogic.Companies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICompanyPlanRuleRepository
    {
        List<CompanyRule> GetRules(int companyID);
    }
}
