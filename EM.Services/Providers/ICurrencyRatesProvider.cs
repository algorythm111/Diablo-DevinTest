using EM.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace EM.Services.Providers
{
    public class CurrencyRateResponse
    {
        public IEnumerable<CurrencyRate> Rates { get; set; }
        public Exception Error { get; set; }
    }

    public interface ICurrencyRatesProvider
    {
        Task<IEnumerable<Currency>> GetAvailableCurrencies();
        Task<CurrencyRateResponse> GetCurrencyRateByDateRange(Currency currency, DateTime startDate, DateTime endDate);
    }
}