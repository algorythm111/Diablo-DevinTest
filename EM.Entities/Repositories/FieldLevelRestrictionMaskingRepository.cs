using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.ParticipantAttribute;
using LinqKit;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EM.Entities.FieldLevelRestriction;
using System.Data.Entity;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with field level restriction database operation.
    /// </summary>
    public class FieldLevelRestrictionMaskingRepository : SessionInfoRepository, IFieldLevelRestrictionMaskingRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<FxRateRepository>();

        public FieldLevelRestrictionMaskingRepository(IOracleContext dbContext) : base(dbContext)
        {

        }
        /// <inheritdoc cref="IFieldLevelRestrictionMaskingRepository.GetAllMaskingEntitiesAsync"/>
        [Transaction]
        public async Task<IList<MaskEntitiesResult>> GetAllMaskingEntitiesAsync(int companyId)
        {
            var entities = await context.EMS_PARTICIPANT_MASK_ENTITY
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.COMPANYID == companyId)
                .Select(x => new MaskEntitiesResult
                {
                    MaskId = x.MASKID,
                    MaskName = x.MASKNAME,
                    CompanyId = x.COMPANYID,
                    IsDeleted = x.ISDELETED,
                    LastModUserId = x.LASTMODUSERID,
                    LastModDateTime = x.LASTMODDATETIME,
                })
                .OrderBy(x => x.MaskName)
                .ToListAsync();
            return entities;
        }
    }
}
