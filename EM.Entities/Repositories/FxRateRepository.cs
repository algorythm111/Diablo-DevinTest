using EM.BusinessLogic.FxRates;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Extensions;
using EM.Entities.FxRates;
using EM.Entities.Results;
using EM.Entities.Views;
using FluentValidation;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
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
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<IList<FxRateViewResult>> GetExchangeRates(int companyId, IEnumerable<string> currencies,
            DateTime startDate, DateTime endDate)
        {
            if (currencies is null)
                return Enumerable.Empty<FxRateViewResult>().ToList();

            var currenciesList = currencies.ToList();
            var predicate = PredicateBuilder.True<V_EMS_FX_RATE>();

            //hard coding to the company id qa-lego team 1
            //company id = 0 is for baseline data
            predicate = predicate.And(x => x.COMPANYID == companyId || x.COMPANYID == 0);
            predicate = predicate.And(x =>
                currenciesList.Contains(x.CURRENCYCODE) || currenciesList.Contains(x.TARGETCURRENCYCODE));

            var rates = await context.VEmsFxRates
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
                                                        .OrderByDescending(rate => rate.AsOfDate)
                                                        .ThenByDescending(d => d.CurrencyCode)
                                                        .Take(10)
                                                        .ToListAsync();

            return rates;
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
    }
}

