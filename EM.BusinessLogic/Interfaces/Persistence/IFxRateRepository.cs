using EM.BusinessLogic.FxRates;
using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IFxRateRepository
    {
        Task<IList<CurrencyExchangeRateResponse>> GetExchangeRates(decimal companyId, IEnumerable<string> currencies,
            DateTime startDate, DateTime endDate);
        Task<ISaveResult> CreateOverrideRateAsync(decimal userId, decimal roleId, decimal companyId, FxRateCreateRequest newFxRate);
        Task<ISaveResult> UpdateOverrideRateAsync(decimal userId, decimal roleId, decimal companyId, FxRateUpdateRequest updatedCurrencyRate);
        Task<ISaveResult> DeleteOverrideRatesAsync(decimal companyId, decimal[] rateIds);
    }
}
