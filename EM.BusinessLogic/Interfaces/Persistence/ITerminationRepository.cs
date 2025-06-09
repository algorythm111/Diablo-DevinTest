using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Termination;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ITerminationRepository
    {
        Task<TerminationRuleOptions> GetTerminationRuleOptionsAsync(int companyId, CancellationToken ct = default);
        Task<ISaveResult> DeleteTerminationRuleAsync(int companyId, int terminationRuleId, int? qualificationIndex, CancellationToken ct = default);
        Task<TerminationRule> GetTerminationRuleAsync(int companyId, int terminationRuleId, CancellationToken ct = default);
        Task<List<TerminationRule>> GetTerminationRulesListAsync(int companyId, CancellationToken ct = default);
        Task<ISaveResult> SaveTerminationRuleAsync(TerminationRule model, int companyId, int userId, CancellationToken ct = default);
    }
}