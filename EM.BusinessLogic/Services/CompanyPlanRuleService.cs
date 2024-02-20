using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;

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

    }
}
