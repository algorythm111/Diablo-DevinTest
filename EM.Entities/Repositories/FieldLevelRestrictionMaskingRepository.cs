using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.ParticipantAttribute;
using LinqKit;
using EM.BusinessLogic.Interfaces.Results;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EM.Entities.FieldLevelRestriction;
using System.Data.Entity;
using EM.Entities.Companies;
using System;
using EM.DTO.FieldLevelRestriction;
using EM.Entities.Results;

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

        [Transaction]
        public ISaveResult CreateEntity(MaskEntitiesDTO MaskEntitiesDTO, int userId)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    var MaskEntitiesDTOdb = new EMS_PARTICIPANT_MASK_ENTITY();
                    MaskEntitiesDTOdb.ISDELETED = "N";
                    MapRulesToEntity(MaskEntitiesDTO, userId, MaskEntitiesDTOdb);
                    context.EMS_PARTICIPANT_MASK_ENTITY.Add(MaskEntitiesDTOdb);
                    result.RecordsChanged = context.SaveChanges();
                    result.CreatedIds = new List<int> { MaskEntitiesDTOdb.MASKID };

                        context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error creating company rule");
                    result.Errors.Add("Error creating company rule");
                    trans.Rollback();
                    return result;
                }

                result.RecordsChanged += context.SaveChanges();
                trans.Commit();
            }
            return result;
        }

        private void MapRulesToEntity(MaskEntitiesDTO maskEntitiesDTO, int userId, EMS_PARTICIPANT_MASK_ENTITY maskEntitiesDTOdb)
        {
            maskEntitiesDTOdb.MASKID = maskEntitiesDTO.MaskId;
            maskEntitiesDTOdb.MASKNAME = maskEntitiesDTO.MaskName;
            maskEntitiesDTOdb.COMPANYID = maskEntitiesDTO.CompanyId;
            maskEntitiesDTOdb.ISDELETED = maskEntitiesDTO.IsDeleted;
            maskEntitiesDTOdb.LASTMODUSERID = maskEntitiesDTO.LastModUserId;
            maskEntitiesDTOdb.LASTMODDATETIME = maskEntitiesDTO.LastModDateTime;
        }
    }
}
