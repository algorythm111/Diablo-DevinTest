using Datadog.Trace.Annotations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.PourOver;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.PourOver;
using EM.DTO.PourOver.Enum;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.PourOver
{
    public class PourOverService : IPourOverService
    {
        private readonly IPourOverRepository _pourOverRepository;
        private readonly string effectiveError = "Can not create same Activity Type for same Effective date";

        public PourOverService(IPourOverRepository pourOverRepository)
        {
            _pourOverRepository = pourOverRepository;
        }

        /// <inheritdoc cref="IPourOverService.GetPourOverActivityTypes"/>
        [Trace]
        public async Task<IList<PourOverActivityTypeResult>> GetPourOverActivityTypes()
        {
            return await _pourOverRepository.GetPourOverActivityTypes();
        }

        /// <inheritdoc cref="IPourOverService.CreatePlanPourOver"/>
        [Trace]
        public async Task<ISaveResult> CreatePlanPourOver(PourOverToCreate pourOverToCreate, int companyId, int userId)
        {
            if (pourOverToCreate.ActivityTypeId == (int)PlanPourOverActivityTypeEnum.RemainingSharesAvailableForGranting)
            {
                bool isPlanExpired = await _pourOverRepository.isPlanExpired(pourOverToCreate.SourcePlanId);
                if (!isPlanExpired)
                {
                    return ResultErrorFactory.GetErrorResult("Plan is not expired, cannot transfer remaining shares.");
                }
            }

            if (await _pourOverRepository.isDuplicateActivityTypeForSameEffectiveDate(companyId, pourOverToCreate.SourcePlanId, pourOverToCreate.ActivityTypeId, pourOverToCreate.EffectiveDate))
            {
                return ResultErrorFactory.GetErrorResult(effectiveError);
            }
            return await _pourOverRepository.CreatePlanPourOver(pourOverToCreate, companyId, userId);
        }

        /// <inheritdoc cref="IPourOverService.GetPlanPourOver"/>
        [Trace]
        public async Task<IList<PourOverResult>> GetPlanPourOver(int companyId, int planId)
        {
            return await _pourOverRepository.GetPlanPourOver(companyId, planId);
        }
    }
}
