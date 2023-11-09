using EM.BusinessLogic.FxRates;
using EM.BusinessLogic.FxRates.Validation.ChainOfResponsibility;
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
        public async Task<IList<FxRateViewResult>> GetExchangeRates(decimal companyId, IEnumerable<string> currencies, DateTime startDate, DateTime endDate)
        {
            if (currencies is null)
                return Enumerable.Empty<FxRateViewResult>().ToList();

            var currenciesList = currencies.ToList();
            var predicate = PredicateBuilder.True<VEmsFxRate>();

            //hard coding to the company id qa-lego team 1
            //company id = 0 is for baseline data
            predicate = predicate.And(x => x.CompanyId == companyId || x.CompanyId == 0);
            predicate = predicate.And(x =>
                currenciesList.Contains(x.CurrencyCode) || currenciesList.Contains(x.TargetCurrencyCode));

            var rates = await context.VEmsFxRates
                                                        .AsExpandable()
                                                        .Where(predicate)
                                                        .Select(rate => new FxRateViewResult
                                                        {
                                                            Id = rate.FxRateId,
                                                            CompanyId = rate.CompanyId,
                                                            AsOfDate = rate.AsOfDate,
                                                            CurrencyCode = rate.CurrencyCode,
                                                            TargetCurrencyCode = rate.TargetCurrencyCode,
                                                            OpenRate = rate.OpenRate,
                                                            CloseRate = rate.CloseRate,
                                                            HighRate = rate.HighRate,
                                                            LowRate = rate.LowRate,
                                                            AverageRate = rate.AverageRate,
                                                            SpecialRate = rate.SpecialRate,
                                                            IsOverrideRate = rate.IsOverrideRate.Equals("Y", StringComparison.OrdinalIgnoreCase)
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
        public async Task<ISaveResult> CreateOverrideRateAsync(decimal userId, decimal roleId, decimal companyId, FxRateToCreate newFxRate)
        {
            var result = new SaveResult();
            try
            {
                //ValidateCreateOverrideRate(newFxRate);
                var overrideRate = await FetchOverrideRateAsync(companyId, newFxRate);
                if (overrideRate != null)
                {
                    result.Errors.Add("Override rate is already exists.");
                    return result;
                }
                var entity = CreateNewEntity(userId, roleId, companyId, newFxRate);
                context.EmsFxRateOverrides.Add(entity);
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
        public async Task<ISaveResult> UpdateOverrideRateAsync(decimal userId, decimal roleId, decimal companyId, FxRateToUpdate updatedCurrencyRate)
        {
            var result = new SaveResult();
            try
            {
                if (companyId != updatedCurrencyRate.CompanyId)
                {
                    result.Errors.Add("Request tampered.");
                    return result;
                }
                //ValidateOverrideRate(updatedCurrencyRate);
                var overrideRates = await GetOverrideRates(companyId, new decimal[] { updatedCurrencyRate.Id });
                if (!overrideRates.Any())
                {
                    result.Errors.Add("Could not find the Fx override rate(s) to delete.");
                    return result;
                }
                var updateRate = overrideRates.First();
                updateRate.HighRate = updatedCurrencyRate.HighRate;
                updateRate.LowRate = updatedCurrencyRate.LowRate;
                updateRate.AverageRate = updatedCurrencyRate.AverageRate;
                updateRate.OpenRate = updatedCurrencyRate.OpeningRate;
                updateRate.CloseRate = updatedCurrencyRate.ClosingRate;
                updateRate.SpecialRate = updatedCurrencyRate.SpecialRate;
                updateRate.LastModUserId = userId;
                updateRate.LastModRoleId = roleId;
                updateRate.LastModDateTime = DateTime.Now;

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
        public async Task<ISaveResult> DeleteOverrideRatesAsync(decimal companyId, decimal[] rateIds)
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

                context.EmsFxRateOverrides.RemoveRange(overrideRates);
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

        //[Trace]
        //private static void ValidateCreateOverrideRate(FxRateToCreate fxRate)
        //{
        //    var fxOverrideRateHandler = new CurrencyCodeHandler();
        //    fxOverrideRateHandler
        //        .SetSuccessor(new HighRateHandler())
        //        .SetSuccessor(new LowRateHandler());

        //    fxOverrideRateHandler.Handle(fxRate);
        //}

        //[Trace]
        //private static void ValidateOverrideRate(FxRateToUpdate fxRate)
        //{
        //    var fxRateCreate = new FxRateToCreate
        //    {
        //        HighRate = fxRate.HighRate,
        //        LowRate = fxRate.LowRate,
        //        AverageRate = fxRate.AverageRate,
        //        OpeningRate = fxRate.OpeningRate,
        //        ClosingRate = fxRate.ClosingRate,
        //        SpecialRate = fxRate.SpecialRate
        //    };
        //    var fxOverrideRateHandler = new HighRateHandler();
        //    fxOverrideRateHandler
        //        .SetSuccessor(new LowRateHandler());

        //    fxOverrideRateHandler.Handle(fxRateCreate);
        //}

        [Trace]
        private async Task<EmsFxRateOverride> FetchOverrideRateAsync(decimal companyId, FxRateToCreate fxRate)
        {
            var predicate = PredicateBuilder.True<EmsFxRateOverride>();
            predicate = predicate.And(x => x.CompanyId == companyId);
            predicate = predicate.And(x => x.CurrencyCode == fxRate.FromCurrency);
            predicate = predicate.And(x => x.TargetCurrencyCode == fxRate.ToCurrency);
            predicate = predicate.And(x => x.AsOfDate == fxRate.AsOfDate);
            var overrideRates = await context.EmsFxRateOverrides.AsExpandable().FirstOrDefaultAsync(predicate);
            return overrideRates;
        }


        [Trace]
        private EmsFxRateOverride CreateNewEntity(decimal userId, decimal roleId, decimal companyId, FxRateToCreate newFxRate)
        {
            var key = context.Database.SqlQuery<decimal>("SELECT SEQ_EMS_FXRATE_OVERRIDE.NEXTVAL FROM DUAL").FirstOrDefault();//.ToInt();
            return new EmsFxRateOverride
            {
                FxRateOverrideId = key,
                AsOfDate = newFxRate.AsOfDate,
                CurrencyCode = newFxRate.FromCurrency,
                TargetCurrencyCode = newFxRate.ToCurrency,
                OpenRate = newFxRate.OpeningRate,
                CloseRate = newFxRate.ClosingRate,
                HighRate = newFxRate.HighRate,
                LowRate = newFxRate.LowRate,
                AverageRate = newFxRate.AverageRate,
                SpecialRate = newFxRate.SpecialRate,
                CompanyId = companyId,
                LastModDateTime = DateTime.Now,
                LastModUserId = userId,
                LastModRoleId = roleId,
            };
        }

        [Trace]
        private async Task<IList<EmsFxRateOverride>> GetOverrideRates(decimal companyId, decimal[] rateIds)
        {
            var predicate = PredicateBuilder.True<EmsFxRateOverride>();
            predicate = predicate.And(x => x.CompanyId == companyId);
            predicate = predicate.And(x => rateIds.Contains(x.FxRateOverrideId));
            var overrideRates = await context.EmsFxRateOverrides.AsExpandable().Where(predicate).ToListAsync();
            return overrideRates;
        }

        #endregion
    }
}

