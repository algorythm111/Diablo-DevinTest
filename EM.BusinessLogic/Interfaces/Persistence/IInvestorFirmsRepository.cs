using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.InvestorView;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IInvestorFirmsRepository
    {
        Task<IList<InvestorFirmCompanyLink>> GetLinkedFirmsAsync(int companyId, CancellationToken token);
    }
}