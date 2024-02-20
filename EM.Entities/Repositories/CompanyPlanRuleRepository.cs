using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Interfaces.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class CompanyPlanRuleRepository : SessionInfoRepository, ICompanyPlanRuleRepository
    {
        public CompanyPlanRuleRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        public List<CompanyRule> GetRules(int companyID)
        {
            throw new NotImplementedException();
        }
    }
}
