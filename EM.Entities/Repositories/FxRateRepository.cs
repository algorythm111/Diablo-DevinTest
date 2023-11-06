using EM.BusinessLogic.FxRates;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.FxRates;
using EM.Entities.Results;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Data.Entity;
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
        public async Task<bool> CheckIfOverrideRatesExists(decimal companyId, decimal[] rateIds)
        {
            var predicate = PredicateBuilder.True<EmsFxRateOverride>();
            predicate = predicate.And(x => x.CompanyId == companyId && rateIds.Contains(x.FxRateOverrideId));
            return await context.EmsFxRateOverrides.AsExpandable().AnyAsync(predicate);
        }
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
        private EmsFxRateOverride CreateNewEntity(decimal userId, decimal companyId, FxRateCreateRequest newFxRate)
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
                CompanyId = companyId,
                LastModDateTime = DateTime.UtcNow,
                LastModUserId = userId
            };
        }

        [Trace]
        private IQueryable<EmsFxRateOverride> GetOverrideRates(decimal companyId, decimal[] rateIds)
        {
            var predicate = PredicateBuilder.True<EmsFxRateOverride>();
            predicate = predicate.And(x => x.CompanyId == companyId && rateIds.Contains(x.FxRateOverrideId));
            return context.EmsFxRateOverrides.Where(predicate);
        }

        #endregion
        //[Trace]
        //private async Task<bool> QueryFxOverrideRate(Expression<Func<EmsFxRateOverride, bool>> predicate)
        //        {
        //            var entities = await context.EmsFxRateOverrides.AsExpandable().AnyAsync(predicate);
        //                .Select(x => new
        //            {
        //                Id = x.ESPPPLANID,
        //                planName = x.ESPPPLANNAME,
        //                planNumber = x.ESPPPLANNUM,
        //                effectiveDate = x.EFFECTIVEDATE,
        //                expirationDate = x.EXPIRATIONDATE,
        //                offeringDuration = x.OFFERINGDURATION,
        //                offeringUnits = x.OFFERINGUNITS,
        //                reserveShares = x.ESPP_PLAN_RESERVE_SHARES,
        //                fractionRefund = x.FRACTIONREFUND,
        //                overlimitRefund = x.OVERLIMITREFUND
        //    }).ToList();

        //    var translator = new ESPPEnumTranslator();
        //    var plans = new List<ESPPPlan>();
        //            foreach (var entity in entities)
        //            {
        //                var p = new ESPPPlan();
        //    p.Id = entity.Id.ToInt();
        //                p.PlanId = entity.Id.ToInt();
        //                p.PlanNumber = entity.planNumber.ToInt();
        //                p.PlanName = entity.planName;
        //                p.EffectiveDate = entity.effectiveDate?.Date ?? new DateTime();
        //    p.ExpirationDate = entity.expirationDate?.Date ?? new DateTime();
        //    p.OfferingPeriodDurationMonths = entity.offeringDuration.ToInt();
        //                p.OfferingPeriodUnits = entity.offeringUnits;
        //                p.FractionRefund = translator.TranslatePlanPostPurchaseResidualHandling(entity.fractionRefund);
        //                p.OverlimitRefund = translator.TranslatePlanPostPurchaseResidualHandling(entity.overlimitRefund);

        //                // oracle function call
        //                var reserveShares =
        //                    entity.reserveShares.Where(
        //                            x =>
        //                                x.RESERVEDATE ==
        //                                entity.reserveShares.Where(y => y.RESERVEDATE <= DateTime.Now)
        //                                    .OrderByDescending(y => y.RESERVEDATE).Select(y => y.RESERVEDATE)
        //                                    .FirstOrDefault())
        //                        .Select(x => x.RESERVESHARES)
        //                        .FirstOrDefault();
        //    p.ReserveShares = reserveShares.ToDecimal();

        //                plans.Add(p);
        //            }

        //return plans;
        //        }

    }
}
