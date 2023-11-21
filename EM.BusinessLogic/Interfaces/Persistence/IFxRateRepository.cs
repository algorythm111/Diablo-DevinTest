using System;
using System.Threading.Tasks;
using System.Threading;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IFxRateRepository
    {
        Task<decimal?> GetLastKnownRate(string fromCurrency, string toCurrency, DateTime date, int companyId, CancellationToken cancellationToken = default);
    }
}
