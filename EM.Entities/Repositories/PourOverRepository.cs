using Datadog.Trace.Annotations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.PourOver;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.PourOver;
using EM.DTO.PourOver.Enum;
using EM.Entities.PourOver;
using EM.Entities.Results;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Z.EntityFramework.Plus;

namespace EM.Entities.Repositories
{
    public class PourOverRepository : SessionInfoRepository, IPourOverRepository
    {
        private const string invalidPourOver = "Invalid plan pour over definition.";
        private const string notEnoughReserveShares = "Not enough reserve shares in source plan.";
        public PourOverRepository(IOracleContext dbContext) : base(dbContext)
        {

        }

        /// <inheritdoc cref="IPourOverRepository.GetPourOverActivityTypes"/>
        [Trace]
        public async Task<IList<PourOverActivityTypeResult>> GetPourOverActivityTypes()
        {
            var result = await context.EMS_PLAN_POUR_OVER_ACTIVITY_TYPE
                .AsNoTracking()
                .AsExpandable()
                .Select(x => new PourOverActivityTypeResult
            {
                Id = x.Id,
                ActivityName = x.ActivityTypeName
            }).ToListAsync();
            return result;
        }

        [Trace]
        public async Task<ISaveResult> CreatePlanPourOver(PourOverToCreate pourOverToCreate, int companyId, int userId)
        {
            using (var transaction = context.BeginTransaction())
            {
                if (pourOverToCreate is null)
                    return ResultErrorFactory.GetErrorResult(invalidPourOver);
               
                var result = new SaveResult();
                var entity = CreateNewEntity(userId, companyId, pourOverToCreate);
                context.EMS_PLAN_POUR_OVER.Add(entity);

                if(entity.SharesTransfered > 0)
                {
                    
                    //If it is return shares to the same pool at that time we dont want to deduct the shares from source plan
                    if (pourOverToCreate.SourcePlanId != pourOverToCreate.TargetPlanId)
                    {
                    // Deduct same number of shares from source plan
                        var SourceResShare = context.BS__EMS_PLAN_RESERVE_SHARES
                                            .Where(revshare => revshare.STOCKOPTIONPLANID == pourOverToCreate.SourcePlanId &&
                                            revshare.RESERVEDATE == context.BS__EMS_PLAN_RESERVE_SHARES
                                                .Where(maxdate => maxdate.STOCKOPTIONPLANID == revshare.STOCKOPTIONPLANID && maxdate.RESERVEDATE <= DateTime.UtcNow)
                                                .Max(maxdate => (DateTime?)maxdate.RESERVEDATE))
                                                .FirstOrDefault();

                        // Check Source PlanId has enough shares available for pour over
                        var remainingShareAtSourcePlan = GetCountFromActivityType((int)PlanPourOverActivityTypeEnum.RemainingSharesAvailableForGranting, companyId, pourOverToCreate.SourcePlanId, pourOverToCreate.EffectiveDate);

                        if (SourceResShare != null)
                        {
                            if (remainingShareAtSourcePlan < entity.SharesTransfered)
                            {
                                return ResultErrorFactory.GetErrorResult(notEnoughReserveShares);
                            }
                            SourceResShare.RESERVESHARES -= entity.SharesTransfered;
                        }
                    }
                   
                    // Add number of shares to target plan 
                    var TargetResShare = context.BS__EMS_PLAN_RESERVE_SHARES
                                    .Where(revshare => revshare.STOCKOPTIONPLANID == pourOverToCreate.TargetPlanId &&
                                    revshare.RESERVEDATE == context.BS__EMS_PLAN_RESERVE_SHARES
                                        .Where(maxdate => maxdate.STOCKOPTIONPLANID == revshare.STOCKOPTIONPLANID && maxdate.RESERVEDATE <= DateTime.UtcNow)
                                        .Max(maxdate => (DateTime?)maxdate.RESERVEDATE)) // use nullable to prevent exceptions
                                        .FirstOrDefault();

                    if (TargetResShare != null)
                    {
                        TargetResShare.RESERVESHARES += entity.SharesTransfered;
                    }
                }
               
                int recordsChanged = await context.SaveChangesAsync();
                transaction.Commit();
                return new SaveResult(recordsChanged, (int)entity.Id);
            }
        }

        [Trace]
        public async Task<IList<PourOverResult>> GetPlanPourOver(int companyId, int planId)
        {
            var result = await context.EMS_PLAN_POUR_OVER
                .AsNoTracking()
                .AsExpandable()
                .Where(x => x.CompanyId == companyId && x.SourcePlanId == planId && x.TriggerSource == "USER")
                .Select(x => new PourOverResult
                {
                    Id = x.Id,
                    EffectiveDate = x.EffectiveDate,
                    PourOverTreatment = x.PourOverTreatment,
                    ActivityTypeId = x.ActivityTypeId,
                    ActivityType = x.EMS_PLAN_POUR_OVER_ACTIVITY_TYPE.ActivityTypeName,
                    SourcePlanId = x.SourcePlanId,
                    TargetPlanId = x.TargetPlanId,
                    SourcePlanName = x.BS__EMS_STOCK_OPTION_PLAN_SOURCE.STOCKOPTIONPLANNAME,
                    TargetPlanName = x.BS__EMS_STOCK_OPTION_PLAN_TARGET.STOCKOPTIONPLANNAME,
                }).OrderByDescending(x=>x.EffectiveDate).ToListAsync();
            return result;
        }
        [Trace]
        public async Task<bool> isPlanExpired(decimal planId)
        {
            var res = await context.BS__EMS_STOCK_OPTION_PLANS
                .AsNoTracking()
                .AsExpandable()
                .Where(x => x.STOCKOPTIONPLANID == planId)
                .FirstOrDefaultAsync();

            if (res != null)
            {
                var expirationDate = res.EFFECTIVEDATE.Value.AddYears((int)(res.EXPIRATIONYEARS ?? 0));
                return expirationDate < DateTime.UtcNow;
            }

            return false;
        }
        [Trace]
        public async Task<bool> isDuplicateActivityTypeForSameEffectiveDate(int companyId, decimal sourcePlanId, int activityTypeId, DateTime effectiveDate)
        {
            return await context.EMS_PLAN_POUR_OVER
                .AsNoTracking()
                .AsExpandable()
                .AnyAsync(x => x.CompanyId == companyId && x.SourcePlanId == sourcePlanId &&
                               x.ActivityTypeId == activityTypeId && x.EffectiveDate == effectiveDate);
        }
        [Trace]
        private EMS_PLAN_POUR_OVER CreateNewEntity(int userId, int companyId,
          PourOverToCreate newPourOver)
        {
            return new EMS_PLAN_POUR_OVER
            {
                EffectiveDate = newPourOver.EffectiveDate,
                PourOverTreatment = newPourOver.PourOverTreatment,
                ActivityTypeId = newPourOver.ActivityTypeId,
                SourcePlanId = newPourOver.SourcePlanId,
                TargetPlanId = newPourOver.TargetPlanId,
                SharesTransfered = GetCountFromActivityType(newPourOver.ActivityTypeId, companyId, newPourOver.SourcePlanId, newPourOver.EffectiveDate),
                CompanyId = companyId,
                LastModUserId = userId,
                LastModDateTime = DateTime.UtcNow,
                TriggerSource = "USER"
            };
        }

        public decimal GetCountFromActivityType(int activityTypeId, decimal companyId, decimal planId, DateTime effectiveDate)
        {
            var count = 0m;
            switch (activityTypeId)
            {
                case (int)PlanPourOverActivityTypeEnum.UnvestedCancel:
                    count = context.Database.SqlQuery<decimal>("SELECT PKG_LOGI_POUR_OVER_SHARES.F_GET_UNVESTED_CANCELLED_SHARES(:companyId,:planId,:effectiveDate) RESSHR FROM DUAL", companyId, planId, effectiveDate).FirstOrDefault();
                    return count;
                case (int)PlanPourOverActivityTypeEnum.VestedCancel:
                    count = context.Database.SqlQuery<decimal>("SELECT PKG_LOGI_POUR_OVER_SHARES.F_GET_VESTED_CANCELLED_SHARES(:companyId,:planId,:effectiveDate) RESSHR FROM DUAL", companyId, planId, effectiveDate).FirstOrDefault();
                    return count;
                case (int)PlanPourOverActivityTypeEnum.Expiries:
                    count = context.Database.SqlQuery<decimal>("SELECT PKG_LOGI_POUR_OVER_SHARES.F_GET_EXPIRED_SHARES(:companyId,:planId,:effectiveDate) RESSHR FROM DUAL", companyId, planId, effectiveDate).FirstOrDefault();
                    return count;
                case (int)PlanPourOverActivityTypeEnum.ExercisesReleases:
                    count = context.Database.SqlQuery<decimal>("SELECT PKG_LOGI_POUR_OVER_SHARES.F_GET_EXERCISED_RELEASE_SHARES(:companyId,:planId,:effectiveDate) RESSHR FROM DUAL", companyId, planId, effectiveDate).FirstOrDefault();
                    return count;
                case (int)PlanPourOverActivityTypeEnum.NetWithheldFromExercises:
                    count = context.Database.SqlQuery<decimal>("SELECT PKG_LOGI_POUR_OVER_SHARES.F_GET_NET_WITHHELD_FROM_EXERCISE_SHARES(:companyId,:planId,:effectiveDate) RESSHR FROM DUAL", companyId, planId, effectiveDate).FirstOrDefault();
                    return count;
                case (int)PlanPourOverActivityTypeEnum.StockSwappedFromExercises:
                    count = context.Database.SqlQuery<decimal>("SELECT PKG_LOGI_POUR_OVER_SHARES.F_GET_STOCK_SWAPPED_FROM_EXERCISE_SHARES(:companyId,:planId,:effectiveDate) RESSHR FROM DUAL", companyId, planId, effectiveDate).FirstOrDefault();
                    return count;
                case (int)PlanPourOverActivityTypeEnum.NetWithheldFromReleases:
                    count = context.Database.SqlQuery<decimal>("SELECT PKG_LOGI_POUR_OVER_SHARES.F_GET_NET_WITHHELD_RELEASE_SHARES(:companyId,:planId,:effectiveDate) RESSHR FROM DUAL", companyId, planId, effectiveDate).FirstOrDefault();
                    return count;
                case (int)PlanPourOverActivityTypeEnum.UnvestedRepurchases:
                    count = context.Database.SqlQuery<decimal>("SELECT PKG_LOGI_POUR_OVER_SHARES.F_GET_UNVESTED_REPURCHASE_SHARES(:companyId,:planId,:effectiveDate) RESSHR FROM DUAL", companyId, planId, effectiveDate).FirstOrDefault();
                    return count;
                case (int)PlanPourOverActivityTypeEnum.VestedRepurchases:
                    count = context.Database.SqlQuery<decimal>("SELECT PKG_LOGI_POUR_OVER_SHARES.F_GET_VESTED_REPURCHASE_SHARES(:companyId,:planId,:effectiveDate) RESSHR FROM DUAL", companyId, planId, effectiveDate).FirstOrDefault();
                    return count;
                case (int)PlanPourOverActivityTypeEnum.RemainingSharesAvailableForGranting:
                    count = context.Database.SqlQuery<decimal>("SELECT F_BS__EMS_GET_RESERVE_SHARES(:planId,:grantDate) RESSHR FROM DUAL", planId, effectiveDate).FirstOrDefault();
                    return count;
                default:
                    return 0;
            }
        }
    }
}
