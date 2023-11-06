using EM.BusinessLogic.FxRates;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.FxRates;
using EM.Entities.Results;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class FxRateRepository : SessionInfoRepository, IFxRateRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<FxRateRepository>();
        public FxRateRepository(IOracleContext dbContext) : base(dbContext)
        {

        }

        #region Public Method

        [Transaction]
        public async Task<ISaveResult> CreateOverrideRateAsync(decimal userId, decimal companyId, FxRateCreateRequest newFxRate)
        {
            var result = new SaveResult();

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    var entity = CreateNewEntity(userId, companyId, newFxRate);
                    context.EmsFxRateOverrides.Add(entity);
                    result.RecordsChanged += await context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    result.Errors.Add("There was an issue saving the Fx override rate(s).");
                    Log.Error(ex, "There was an error saving the Fx override rate(s).");
                    return result;
                }
                return result;
            }
        }

        [Transaction]
        public async Task<ISaveResult> UpdateOverrideRateAsync(decimal userId, decimal companyId, FxRateUpdateRequest updatedCurrencyRate)
        {
            var result = new SaveResult();

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    var overrideRates = GetOverrideRates(companyId, new decimal[] { updatedCurrencyRate.Id }).AsExpandable();
                    if (!overrideRates.Any())
                    {
                        result.Errors.Add("Could not find the Fx override rate(s) to delete.");
                        return result;
                    }
                    var updateRate = overrideRates.First();
                    updateRate.CurrencyCode = updatedCurrencyRate.FromCurrency;
                    updateRate.TargetCurrencyCode = updatedCurrencyRate.ToCurrency;
                    updateRate.HighRate = updatedCurrencyRate.HighRate;
                    updateRate.LowRate = updatedCurrencyRate.LowRate;
                    updateRate.AverageRate = updatedCurrencyRate.AverageRate;
                    updateRate.OpenRate = updatedCurrencyRate.OpeningRate;
                    updateRate.CloseRate = updatedCurrencyRate.ClosingRate;
                    updateRate.SpecialRate = updatedCurrencyRate.SpecialRate;
                    updateRate.LastModUserId = userId;
                    updateRate.LastModDateTime = DateTime.UtcNow;

                    result.RecordsChanged += await context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    result.Errors.Add("There was an issue saving the Fx override rate(s).");
                    Log.Error(ex, "There was an error saving the Fx override rate(s).");
                    return result;
                }
                return result;
            }
        }


        [Transaction]
        public async Task<ISaveResult> DeleteOverrideRatesAsync(decimal companyId, decimal[] rateIds)
        {
            var result = new SaveResult();
            try
            {

                var overrideRates = GetOverrideRates(companyId, rateIds).AsExpandable();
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

        [Trace]
        private static EmsFxRateOverride CreateNewEntity(decimal userId, decimal companyId, FxRateCreateRequest newFxRate)
        {
            return new EmsFxRateOverride
            {
                AsOfDate = newFxRate.AsOfDate,
                CurrencyCode = newFxRate.FromCurrency,
                TargetCurrencyCode = newFxRate.ToCurrency,
                OpenRate = newFxRate.OpeningRate,
                CloseRate = newFxRate.ClosingRate,
                HighRate = newFxRate.HighRate,
                LowRate = newFxRate.LowRate,
                AverageRate = newFxRate.AverageRate,
                SpecialRate = newFxRate.SpecialRate,
                //CompanyId = companyId,
                LastModDateTime = DateTime.UtcNow,
                LastModUserId = userId
            };
        }

        [Trace]
        private IQueryable<EmsFxRateOverride> GetOverrideRates(decimal companyId, decimal[] rateIds)
        {
            var predicate = PredicateBuilder.True<EmsFxRateOverride>();
            predicate = predicate.And(x => rateIds.Contains(x.FXRATEOVERRIDEID));
            return context.EmsFxRateOverrides.Where(predicate);
        }

        #endregion
    }
}
