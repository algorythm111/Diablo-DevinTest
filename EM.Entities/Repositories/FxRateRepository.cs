using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.FxRates;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.FxRates;
using EM.Entities.Results;
using EM.Entities.Views;
using EM.Utilities.Extensions;
using FluentValidation;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;


namespace EM.Entities.Repositories
{
    /// <summary>
    /// Implementation of fx rate override.
    /// </summary>
    public class FxRateRepository : SessionInfoRepository, IFxRateRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<FxRateRepository>();
        public FxRateRepository(IOracleContext dbContext) : base(dbContext)
        {

        }

        #region Public Method

        /// <summary>
        /// Fetching the Fx rate(s) along with override(s).
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="currencies"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortDescending"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<(IList<FxRateViewResult>, int)> GetExchangeRates(int companyId,
            IEnumerable<string> currencies, int pageSize,
            int page, Dictionary<string, List<string>> filters,
            string sortColumn, bool sortDescending)
        {
            if (currencies is null)
                return (Enumerable.Empty<FxRateViewResult>().ToList(), 0);

            var currenciesList = currencies.ToList();
            var predicate = PredicateBuilder.True<V_EMS_FX_RATE>();

            //hard coding to the company id qa-lego team 1
            //company id = 0 is for baseline data
            predicate = predicate.And(x => x.COMPANYID == companyId || x.COMPANYID == 0);
            predicate = predicate.And(x =>
                currenciesList.Contains(x.CURRENCYCODE) || currenciesList.Contains(x.TARGETCURRENCYCODE));

            var filterPredicate = BuildFilterPredicate(filters);
            predicate = predicate.And(filterPredicate);
            var rates = context.VEmsFxRates
                                                        .AsExpandable()
                                                        .Where(predicate)
                                                        .Select(rate => new FxRateViewResult
                                                        {
                                                            Id = rate.FXRATEID,
                                                            CompanyId = rate.COMPANYID,
                                                            AsOfDate = rate.ASOFDATE,
                                                            CurrencyCode = rate.CURRENCYCODE,
                                                            TargetCurrencyCode = rate.TARGETCURRENCYCODE,
                                                            OpenRate = rate.OPENRATE,
                                                            CloseRate = rate.CLOSERATE,
                                                            HighRate = rate.HIGHRATE,
                                                            LowRate = rate.LOWRATE,
                                                            AverageRate = rate.AVERAGERATE,
                                                            SpecialRate = rate.SPECIALRATE,
                                                            IsOverrideRate = rate.ISOVERRIDERATE.Equals("Y", StringComparison.OrdinalIgnoreCase)
                                                        })
                                                        .Sort(GetPriceSort(sortColumn), sortDescending);

            if (!sortColumn.Equals("CurrencyCode", StringComparison.OrdinalIgnoreCase) ||
                !sortColumn.Equals("TargetCurrencyCode", StringComparison.OrdinalIgnoreCase))
            {
                rates = rates
                .OrderBy(o => o.CurrencyCode)
                .ThenBy(o => o.TargetCurrencyCode);
            }
            var materializedRates = await rates.Skip(pageSize * (page - 1)).Take(pageSize).ToListAsync();

            return (materializedRates, rates.Count());
        }

        /// <summary>
        /// Create a new Fx override rate
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="companyId"></param>
        /// <param name="newFxRate"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<ISaveResult> CreateOverrideRateAsync(int userId, int roleId, int companyId,
            FxRateToCreate newFxRate)
        {
            var result = new SaveResult();
            try
            {
                var overrideRate = await FetchOverrideRateAsync(companyId, newFxRate);
                if (overrideRate != null)
                {
                    result.Errors.Add("Override rate is already exists.");
                    return result;
                }
                var entity = CreateNewEntity(userId, roleId, companyId, newFxRate);
                context.EMS_FXRATE_OVERRIDES.Add(entity);
                result.RecordsChanged += await context.SaveChangesAsync();
            }
            catch (ValidationException validationException)
            {
                result.Errors.Add(validationException.Message);
                Log.Error(validationException, "There was an error saving the Fx override rate(s).");
                return result;
            }
            catch (Exception ex)
            {
                result.Errors.Add("There was an issue saving the Fx override rate(s).");
                Log.Error(ex, "There was an error saving the Fx override rate(s).");
                return result;
            }
            return result;
        }

        /// <summary>
        /// Update Fx override rate.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="companyId"></param>
        /// <param name="updatedCurrencyRate"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<ISaveResult> UpdateOverrideRateAsync(int userId, int roleId, int companyId,
            FxRateToUpdate updatedCurrencyRate)
        {
            var result = new SaveResult();
            try
            {
                var overrideRates = await GetOverrideRates(companyId, new decimal[] { updatedCurrencyRate.Id });
                if (!overrideRates.Any())
                {
                    result.Errors.Add("Could not find the Fx override rate(s) to delete.");
                    return result;
                }
                var updateRate = overrideRates.First();
                updateRate.HIGHRATE = updatedCurrencyRate.HighRate;
                updateRate.LOWRATE = updatedCurrencyRate.LowRate;
                updateRate.AVERAGERATE = updatedCurrencyRate.AverageRate;
                updateRate.OPENRATE = updatedCurrencyRate.OpeningRate;
                updateRate.CLOSERATE = updatedCurrencyRate.ClosingRate;
                updateRate.SPECIALRATE = updatedCurrencyRate.SpecialRate;
                updateRate.LASTMODUSERID = userId;
                updateRate.LASTMODROLEID = roleId;
                updateRate.LASTMODDATETIME = DateTime.Now;

                result.RecordsChanged += await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                result.Errors.Add("There was an issue saving the Fx override rate(s).");
                Log.Error(ex, "There was an error saving the Fx override rate(s).");
                return result;
            }
            return result;
        }

        /// <summary>
        /// Delete Fx override rate(s).
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="rateIds"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<ISaveResult> DeleteOverrideRatesAsync(int companyId, decimal[] rateIds)
        {
            var result = new SaveResult();
            try
            {
                var overrideRates = await GetOverrideRates(companyId, rateIds);
                if (!overrideRates.Any())
                {
                    result.Errors.Add("Could not find the Fx override rate(s) to delete.");
                    return result;
                }

                context.EMS_FXRATE_OVERRIDES.RemoveRange(overrideRates);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting Fx override rate(s) with id {rateIds}", string.Join(",", rateIds));
                result.Errors.Add("There was an error deleting Fx override rate(s).");
                return result;
            }
            return result;
        }

        #endregion

        #region Private Method

        [Trace]
        private static string GetPriceSort(string sortCol)
        {
            switch (sortCol)
            {
                case "asOfDate":
                    return "AsOfDate";
                case "currencyCode":
                    return "CurrencyCode";
                case "targetCurrencyCode":
                    return "TargetCurrencyCode";
                case "highRate":
                    return "HighRate";
                case "lowRate":
                    return "LowRate";
                case "averageRate":
                    return "AverageRate";
                case "openRate":
                    return "OpenRate";
                case "closeRate":
                    return "CloseRate";
                case "specialRate":
                    return "SpecialRate";
                default:
                    return "AsOfDate";
            }
        }

        [Trace]
        private static Expression<Func<V_EMS_FX_RATE, bool>> BuildFilterPredicate(IReadOnlyDictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<V_EMS_FX_RATE>();

            if (filters.ContainsKey("asOfDate") && filters["asOfDate"].Count == 2)
            {
                var startDate = filters["asOfDate"][0].ToDateTime();
                var endDate = filters["asOfDate"][1].ToDateTime();

                predicate = predicate.And(x => x.ASOFDATE >= startDate && x.ASOFDATE <= endDate);
            }
            if (filters.ContainsKey("highRate") && filters["highRate"].Count > 0)
            {
                if (decimal.TryParse(filters["highRate"].FirstOrDefault(), out var price))
                    predicate = predicate.And(x => x.HIGHRATE == price);

            }
            if (filters.ContainsKey("lowRate") && filters["lowRate"].Count > 0)
            {
                if (decimal.TryParse(filters["lowRate"].FirstOrDefault(), out var price))
                    predicate = predicate.And(x => x.LOWRATE == price);
            }
            if (filters.ContainsKey("averageRate") && filters["averageRate"].Count > 0)
            {
                if (decimal.TryParse(filters["averageRate"].FirstOrDefault(), out var price))
                    predicate = predicate.And(x => x.AVERAGERATE == price);

            }
            if (filters.ContainsKey("openRate") && filters["openRate"].Count > 0)
            {
                if (decimal.TryParse(filters["openRate"].FirstOrDefault(), out var price))
                    predicate = predicate.And(x => x.OPENRATE == price);
            }
            if (filters.ContainsKey("closeRate") && filters["closeRate"].Count > 0)
            {
                if (decimal.TryParse(filters["closeRate"].FirstOrDefault(), out var price))
                    predicate = predicate.And(x => x.CLOSERATE == price);
            }
            if (filters.ContainsKey("specialRate") && filters["specialRate"].Count > 0)
            {
                if (decimal.TryParse(filters["specialRate"].FirstOrDefault(), out var price))
                    predicate = predicate.And(x => x.SPECIALRATE == price);
            }
            if (filters.ContainsKey("currencyCode") && filters["currencyCode"].Count > 0)
            {
                var currencyCode = filters["currencyCode"].FirstOrDefault();
                predicate = predicate.And(x => x.CURRENCYCODE == currencyCode);
            }
            if (filters.ContainsKey("targetCurrencyCode") && filters["targetCurrencyCode"].Count > 0)
            {
                var targetCurrencyCode = filters["targetCurrencyCode"].FirstOrDefault();
                predicate = predicate.And(x => x.TARGETCURRENCYCODE == targetCurrencyCode);
            }
            return predicate;
        }

        [Trace]
        private async Task<EMS_FXRATE_OVERRIDE> FetchOverrideRateAsync(decimal companyId, FxRateToCreate fxRate)
        {
            var predicate = PredicateBuilder.True<EMS_FXRATE_OVERRIDE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.CURRENCYCODE == fxRate.FromCurrency);
            predicate = predicate.And(x => x.TARGETCURRENCYCODE == fxRate.ToCurrency);
            predicate = predicate.And(x => x.ASOFDATE == fxRate.AsOfDate);
            var overrideRate = await context.EMS_FXRATE_OVERRIDES.AsExpandable().FirstOrDefaultAsync(predicate);
            return overrideRate;
        }

        [Trace]
        private static EMS_FXRATE_OVERRIDE CreateNewEntity(int userId, int roleId, int companyId,
            FxRateToCreate newFxRate)
        {
            return new EMS_FXRATE_OVERRIDE
            {
                ASOFDATE = newFxRate.AsOfDate,
                CURRENCYCODE = newFxRate.FromCurrency,
                TARGETCURRENCYCODE = newFxRate.ToCurrency,
                OPENRATE = newFxRate.OpeningRate,
                CLOSERATE = newFxRate.ClosingRate,
                HIGHRATE = newFxRate.HighRate,
                LOWRATE = newFxRate.LowRate,
                AVERAGERATE = newFxRate.AverageRate,
                SPECIALRATE = newFxRate.SpecialRate,
                COMPANYID = companyId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                LASTMODROLEID = roleId,
            };
        }

        [Trace]
        private async Task<IList<EMS_FXRATE_OVERRIDE>> GetOverrideRates(int companyId, decimal[] rateIds)
        {
            var predicate = PredicateBuilder.True<EMS_FXRATE_OVERRIDE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => rateIds.Contains(x.FXRATEOVERRIDEID));
            var overrideRates = await context.EMS_FXRATE_OVERRIDES.AsExpandable().Where(predicate).ToListAsync();
            return overrideRates;
        }

        #endregion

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
