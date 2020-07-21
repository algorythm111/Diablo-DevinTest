using EM.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace EM.Services.Providers.CurrencyRates
{
    /// <summary>
    /// Interface for Currency FX Rates Provider that works with FX Rates Service.
    /// </summary>
    public interface ICurrencyRatesProvider
    {
        /// <summary>
        /// Base Currency. USD
        /// </summary>
        string BaseCurrencyCode { get; }
        /// <summary>
        /// Allow retrieve available currencies from FX Rates service
        /// </summary>
        /// <returns></returns>
        IEnumerable<Currency> GetAvailableCurrencies();
        /// <summary>
        /// Allow retrieve currency rate by date range from FX Rates Service.
        /// </summary>
        /// <param name="currency"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns>CurrencyRateResponse</returns>
        Task<CurrencyRateResponse> GetCurrencyRateByDateRange(Currency currency, DateTime startDate, DateTime endDate);
    }
}