using System;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.FxRates;
using LinqKit;
using NewRelic.Api.Agent;
using Serilog;

namespace EM.Entities.Repositories
{
    public class FxRateRepository : SessionInfoRepository, IFxRateRepository
    {
        private static readonly ILogger Log = Serilog.Log.ForContext<FxRateRepository>();

        public FxRateRepository(IOracleContext databaseContext) : base(databaseContext)
        {

        }

        [Transaction]
        public async Task<decimal?> GetLastKnownRate(string fromCurrency, string toCurrency, DateTime date, int companyId, CancellationToken cancellationToken = default)
        {
            fromCurrency = fromCurrency.ToUpperInvariant();
            toCurrency = toCurrency.ToUpperInvariant();

            IQueryable<ExchangeRateBasis> rateBasisQuery = context.BS__EMS_COMPANIES
                .Where(x => x.COMPANYID == companyId)
                .Select(x => x.EXCHANGERATEBASIS);
            ExchangeRateBasis basis = await rateBasisQuery.FirstOrDefaultAsync(cancellationToken);

            var baseRateSelector = BaseRateSelector(basis);
            var overrideRateSelector = OverrideRateSelector(basis);

            var overrideRateQuery = context.EMS_FXRATE_OVERRIDES.AsExpandable()
                .Where(x => x.COMPANYID == companyId
                         && x.ASOFDATE <= date.Date
                         && x.TARGETCURRENCYCODE.ToUpper() == toCurrency
                         && x.CURRENCYCODE.ToUpper() == fromCurrency)
                .Select(x => new { x.ASOFDATE, Rate = overrideRateSelector.Invoke(x), isOverride = true });

            var baseRateQuery = context.EMS_FXRATES.AsExpandable()
                .Where(x => x.ASOFDATE <= date.Date
                         && x.TARGETCURRENCYCODE.ToUpper() == toCurrency
                         && x.CURRENCYCODE.ToUpper() == fromCurrency)
                .Select(x => new { x.ASOFDATE, Rate = baseRateSelector.Invoke(x), isOverride = false });

            var result = await overrideRateQuery.Union(baseRateQuery)
                .OrderByDescending(x => x.ASOFDATE)
                .Where(x => x.Rate.HasValue)
                .FirstOrDefaultAsync(cancellationToken);

            if (result == null)
            {
                Log.Warning("Last known exchange rate {FromCurrency}/{ToCurrency} as of {AsOfDate} is not available.",
                    fromCurrency, toCurrency, date);
                return default;
            }

            Log.Debug("{IsOverride} exchange rate {FromCurrency}/{ToCurrency}={Rate} as of {AsOfDate}, requested {Date} for company {CompanyId}",
                result.isOverride ? "Override" : "Base", fromCurrency, toCurrency, result.Rate, result.ASOFDATE, date, companyId);

            return result.Rate;
        }

        [Trace]
        private Expression<Func<EMS_FXRATE, decimal?>> BaseRateSelector(ExchangeRateBasis basis)
        {
            return x => basis == ExchangeRateBasis.Low ? x.LOWRATE :
                        basis == ExchangeRateBasis.High ? x.HIGHRATE :
                        basis == ExchangeRateBasis.Close ? x.CLOSERATE :
                        basis == ExchangeRateBasis.Average ? x.AVERAGERATE :
                        default;
        }

        [Trace]
        private Expression<Func<EMS_FXRATE_OVERRIDE, decimal?>> OverrideRateSelector(ExchangeRateBasis basis)
        {
            return x => basis == ExchangeRateBasis.Low ? x.LOWRATE :
                        basis == ExchangeRateBasis.High ? x.HIGHRATE :
                        basis == ExchangeRateBasis.Close ? x.CLOSERATE :
                        basis == ExchangeRateBasis.Average ? x.AVERAGERATE :
                        basis == ExchangeRateBasis.Special ? x.SPECIALRATE :
                        default;
        }
    }
}
