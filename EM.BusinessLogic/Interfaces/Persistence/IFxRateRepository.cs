using EM.BusinessLogic.FxRates;
using EM.BusinessLogic.Interfaces.Results;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IFxRateRepository
    {
        Task<ISaveResult> CreateOverrideRateAsync(decimal userId, decimal companyId, FxRateCreateRequest newFxRate);
        Task<ISaveResult> DeleteOverrideRatesAsync(decimal companyId, decimal[] rateIds);
    }
}
