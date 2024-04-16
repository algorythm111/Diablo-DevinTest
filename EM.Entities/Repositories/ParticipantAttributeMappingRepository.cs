using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ParticipantAttribute;
using EM.Entities.ParticipantAttribute;
using EM.Entities.Results;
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
    /// Defining the contract for working with participant attribute database operation.
    /// </summary>
    public class ParticipantAttributeMappingRepository : SessionInfoRepository, IParticipantAttributeMappingRepository
    {
        public ParticipantAttributeMappingRepository(IOracleContext dbContext) : base(dbContext)
        {

        }

        /// <inheritdoc cref="IParticipantAttributeMappingRepository.GetAllParticipantAttributesLabels"/>
        [Transaction]
        public IList<ParticipantAttributeMappingResult> GetAllParticipantAttributesLabels(int companyId, int equityHolderId)
        {
            var attributes = context.EMS_PARTICIPANT_ATTRIBUTE
                .Where(c => c.COMPANYID == companyId && c.DISABLE == "N")
                .OrderBy(o => o.DISPLAYORDER)
                .Select(s => new ParticipantAttributeMappingResult
                {
                    AttributeId = s.ID,
                    Name = s.ATTRIBUTENAME,
                    Description = s.DESCRIPTION,
                    IsTracked = s.ISTRACKED,
                    Value = s.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS
                        .FirstOrDefault(c => c.EQUITYHOLDERID == equityHolderId
                                             && c.DISABLE == "N")
                        .PARTICIPANTATTRIBUTEVALUE,
                    AsOfDate = s.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS
                        .FirstOrDefault(c => c.EQUITYHOLDERID == equityHolderId
                                             && c.DISABLE == "N")
                        .ASOFDATE
                })
                .ToList();

            return attributes;
        }

        /// <inheritdoc cref="IParticipantAttributeMappingRepository.UpdateParticipantAttribute"/>
        [Transaction]
        public void UpdateParticipantAttribute(EquityHolder equityHolder, int userId, int companyId)
        {
            var equityHolderId = equityHolder.Id;

            foreach (var pa in equityHolder.ParticipantAttributes)
            {
                var paData = context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
                    .FirstOrDefault(f => f.EQUITYHOLDERID == equityHolderId
                                         && f.COMPANYID == companyId
                                         && f.PARTICIPANTATTRIBUTEID == pa.AttributeId);

                if (paData == null)
                {
                    //Ignoring PA mapping date when mapping value is not available for creating new mapping.
                    //Ignoring PA mapping data for invalid PA & participant for a given company.
                    if (string.IsNullOrWhiteSpace(pa.Value) ||
                        !context.EMS_PARTICIPANT_ATTRIBUTE.Any(a => a.ID == pa.AttributeId && a.COMPANYID == companyId) ||
                        !context.EMS_EQUITYHOLDERS.Any(a => a.EQUITYHOLDERID == equityHolderId && a.COMPANYID == companyId))
                        continue;

                    //creating new PA mapping when already not exists.
                    paData = new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING()
                    {
                        COMPANYID = companyId,
                        EQUITYHOLDERID = equityHolderId,
                        PARTICIPANTATTRIBUTEID = pa.AttributeId,
                        DISABLE = "N"

                    };
                    context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.Add(paData);
                }

                paData.DISABLE = "N";

                //Disabling PA mapping entry when no value is provided in update flow.
                if (!string.IsNullOrWhiteSpace(paData.PARTICIPANTATTRIBUTEVALUE) && string.IsNullOrWhiteSpace(pa.Value))
                {
                    paData.DISABLE = "Y";
                }
                else
                {
                    paData.PARTICIPANTATTRIBUTEVALUE = pa.Value;
                }

                //Adding PA history data for tracked entity.
                ParticipantAttributeMappingHistory(userId, paData);

                //Updating PA value.
                paData.ASOFDATE = pa.AsOfDate;
                paData.LASTMODDATETIME = DateTime.Now;
                paData.LASTMODUSERID = userId;
            }
        }

        /// <inheritdoc cref="IParticipantAttributeMappingRepository.GetParticipantAttributeMappingByParticipantIdAsync"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeMappingResult>> GetParticipantAttributeMappingByParticipantIdAsync(decimal participantAttributeId)
        {
            var paMapping = await context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.AsNoTracking().AsExpandable().
                Where(x => x.PARTICIPANTATTRIBUTEID == participantAttributeId && x.DISABLE == "N")
                .Select(x => new ParticipantAttributeMappingResult
                {
                    AttributeId = x.PARTICIPANTATTRIBUTEID,
                    AsOfDate = x.ASOFDATE
                }).ToListAsync();
            return paMapping;
        }

        /// <inheritdoc cref="IParticipantAttributeMappingRepository.GetAllPaMappingForHistoryAsync"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeMappingHistoryResult>> GetAllPaMappingForHistoryAsync(int companyId, int equityHolderId, decimal attributeId)
        {
            var query = await context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
                .Where(c => c.COMPANYID == companyId
                            && c.PARTICIPANTATTRIBUTEID == attributeId && c.EQUITYHOLDERID == equityHolderId
                            && c.EMS_PARTICIPANT_ATTRIBUTE.DISABLE == "N" &&
                            c.EMS_PARTICIPANT_ATTRIBUTE.ISTRACKED == "Y")
                .Select(s => new ParticipantAttributeMappingHistoryResult
                {
                    Id = 0,
                    MappingId = s.ID,
                    Value = s.PARTICIPANTATTRIBUTEVALUE,
                    AsOfDate = s.ASOFDATE.Value
                })
                .FirstOrDefaultAsync();

            var query2 = context.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                .Where(c => c.PARTICIPANTATTRIBUTEMAPPINGID == query.MappingId)
                .Select(s => new ParticipantAttributeMappingHistoryResult
                {
                    Id = s.ID,
                    MappingId = s.PARTICIPANTATTRIBUTEMAPPINGID,
                    Value = s.PARTICIPANTATTRIBUTEVALUE,
                    AsOfDate = s.ASOFDATE
                })
                .ToListAsync();

            var paMappingHistoryQuery = context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
                .Where(c => c.COMPANYID == companyId
                            && c.PARTICIPANTATTRIBUTEID == attributeId && c.EQUITYHOLDERID == equityHolderId
                            && c.EMS_PARTICIPANT_ATTRIBUTE.DISABLE == "N" &&
                            c.EMS_PARTICIPANT_ATTRIBUTE.ISTRACKED == "Y")
                .Select(s => new ParticipantAttributeMappingHistoryResult
                {
                    Id = 0,
                    MappingId = s.ID,
                    Value = s.PARTICIPANTATTRIBUTEVALUE,
                    AsOfDate = s.ASOFDATE.Value
                })
                .Union(context.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                    .Where(c => c.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.COMPANYID == companyId
                                && c.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.PARTICIPANTATTRIBUTEID == attributeId
                                && c.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.EQUITYHOLDERID == equityHolderId
                                && c.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.EMS_PARTICIPANT_ATTRIBUTE.DISABLE == "N"
                               && c.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.EMS_PARTICIPANT_ATTRIBUTE.ISTRACKED == "Y")
                    .Select(s => new ParticipantAttributeMappingHistoryResult
                    {
                        Id = s.ID,
                        MappingId = s.PARTICIPANTATTRIBUTEMAPPINGID,
                        Value = s.PARTICIPANTATTRIBUTEVALUE,
                        AsOfDate = s.ASOFDATE
                    }))
                .OrderBy(o => o.AsOfDate);

            var query3 = paMappingHistoryQuery.ToString();

            var materializedData = await paMappingHistoryQuery.ToListAsync();

            return materializedData;
        }

        /// <inheritdoc cref="IParticipantAttributeMappingRepository.UpdatePaMappingHistoricalDataAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdatePaMappingHistoricalDataAsync(ParticipantAttributeMappingHistoryToUpdate historyToUpdate)
        {
            var result = new SaveResult();
            var query2 = await context.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                 .FindAsync(historyToUpdate.Id);

            query2.PARTICIPANTATTRIBUTEVALUE = historyToUpdate.Value;

            result.RecordsChanged = await context.SaveChangesAsync();
            return result;
        }

        /// <inheritdoc cref="IParticipantAttributeMappingRepository.DeletePaMappingHistoryAsync"/>
        [Transaction]
        public async Task<ISaveResult> DeletePaMappingHistoryAsync(decimal historyId)
        {
            var result = new SaveResult();
            var query2 = await context.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                .FindAsync(historyId);

            context.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY.Remove(query2);
            await context.SaveChangesAsync();
            return result;
        }

        [Trace]
        private static void ParticipantAttributeMappingHistory(int userId, EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING paData)
        {
            var paMappingId = paData.ID;

            if (paMappingId == 0 || !paData.ASOFDATE.HasValue ||
                paData.EMS_PARTICIPANT_ATTRIBUTE.ISTRACKED.Equals("N", StringComparison.OrdinalIgnoreCase))
                return;

            var paHistory = paData.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORIES
                .FirstOrDefault(c => c.PARTICIPANTATTRIBUTEMAPPINGID == paMappingId
                                     && c.ASOFDATE == paData.ASOFDATE.Value
                                     && c.PARTICIPANTATTRIBUTEVALUE == paData.PARTICIPANTATTRIBUTEVALUE);

            if (paHistory == null)
            {
                //creating new PA mapping history when already not exists.
                paHistory = new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                {
                    PARTICIPANTATTRIBUTEMAPPINGID = paMappingId,
                    ASOFDATE = paData.ASOFDATE.Value,
                };

                paData.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORIES.Add(paHistory);
            }

            paHistory.PARTICIPANTATTRIBUTEVALUE = paData.PARTICIPANTATTRIBUTEVALUE;
            paHistory.LASTMODDATETIME = DateTime.Now;
            paHistory.LASTMODUSERID = userId;
            paHistory.DISABLE = "N";
        }

    }
}
