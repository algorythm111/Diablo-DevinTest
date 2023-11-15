using EM.BusinessLogic.FxRates;
using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    /// <summary>
    /// Expose the contract for working with fx rate override.
    /// </summary>
    public interface IFxRateRepository
    {
        /// <summary>
        /// Fetching the Fx rate(s) along with override(s).
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="currencies"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortDescending"></param>
        /// <returns></returns>
        Task<(IList<FxRateViewResult>, int)> GetExchangeRates(int companyId, IEnumerable<string> currencies,
            DateTime startDate, DateTime endDate, int pageSize, int page,
            Dictionary<string, List<string>> filters, string sortColumn, bool sortDescending);

        /// <summary>
        /// Create a new Fx override rate
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="companyId"></param>
        /// <param name="newFxRate"></param>
        /// <returns></returns>
        Task<ISaveResult> CreateOverrideRateAsync(int userId, int roleId, int companyId, FxRateToCreate newFxRate);

        /// <summary>
        /// Update Fx override rate.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="companyId"></param>
        /// <param name="updatedCurrencyRate"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateOverrideRateAsync(int userId, int roleId, int companyId,
            FxRateToUpdate updatedCurrencyRate);

        /// <summary>
        /// Delete Fx override rate(s).
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="rateIds"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteOverrideRatesAsync(int companyId, decimal[] rateIds);

        Task<decimal?> GetLastKnownRate(string fromCurrency, string toCurrency, DateTime date, int companyId, CancellationToken cancellationToken = default);
    }
}
