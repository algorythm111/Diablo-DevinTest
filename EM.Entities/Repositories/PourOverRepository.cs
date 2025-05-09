using Datadog.Trace.Annotations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces.PourOver;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.PourOver;
using EM.Entities.GrantAttribute;
using EM.Entities.PourOver;
using EM.Entities.Results;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class PourOverRepository : SessionInfoRepository, IPourOverRepository
    {
        private const string invalidPourOver = "Invalid plan pour over definition.";
        public PourOverRepository(IOracleContext dbContext) : base(dbContext)
        {

        }

        /// <inheritdoc cref="IPourOverRepository.GetPourOverActivityTypes"/>
        [Trace]
        public async Task<IList<PourOverActivityTypeResult>> GetPourOverActivityTypes()
        {
            var result = await context.EMS_PLAN_POUR_OVER_ACTIVITY_TYPE.Select(x => new PourOverActivityTypeResult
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

                int recordsChanged = await context.SaveChangesAsync();
                transaction.Commit();
                return new SaveResult(recordsChanged, (int)entity.Id);
            }
        }

        [Trace]
        private static EMS_PLAN_POUR_OVER CreateNewEntity(int userId, int companyId,
          PourOverToCreate newPourOver)
        {
            return new EMS_PLAN_POUR_OVER
            {
                EffectiveDate = newPourOver.EffectiveDate,
                IsPourOver = newPourOver.IsPourOver,
                ActivityTypeId = newPourOver.ActivityTypeId,
                SourcePlanId = newPourOver.SourcePlanId,
                TargetPlanId = newPourOver.TargetPlanId,
                SharesTransfered = newPourOver.SharesTransfered,
                CompanyId = companyId,
                LastModUserId = userId,
                LastModDateTime = DateTime.UtcNow,
            };
        }
    }
}
