using EM.BusinessLogic.FxRates;
using EM.BusinessLogic.Interfaces.Results;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IFxRateRepository
    {
        Task<ISaveResult> CreateOverrideRateAsync(decimal userId, decimal roleId, decimal companyId, FxRateCreateRequest newFxRate);
        Task<ISaveResult> UpdateOverrideRateAsync(decimal userId, decimal roleId, decimal companyId, FxRateUpdateRequest updatedCurrencyRate);
        Task<ISaveResult> DeleteOverrideRatesAsync(decimal companyId, decimal[] rateIds);
    }
}
