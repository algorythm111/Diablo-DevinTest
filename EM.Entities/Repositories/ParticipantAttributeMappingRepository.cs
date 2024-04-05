using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.ParticipantAttribute;
using EM.Entities.ParticipantAttribute;
using FluentValidation;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;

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
                    //Ignoring PA mapping data for invalid PA & participant for a given company.
                    if (!context.EMS_PARTICIPANT_ATTRIBUTE.Any(a => a.ID == pa.AttributeId && a.COMPANYID == companyId) ||
                        !context.EMS_EQUITYHOLDERS.Any(a => a.EQUITYHOLDERID == equityHolderId && a.COMPANYID == companyId))
                        continue;

                    //creating new PA mapping when already not exists.
                    paData = new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING()
                    {
                        COMPANYID = companyId,
                        EQUITYHOLDERID = equityHolderId,
                        PARTICIPANTATTRIBUTEID = pa.AttributeId

                    };
                    context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.Add(paData);
                }

                //Disabling PA mapping entry when no value is provided in update flow.
                if (!string.IsNullOrWhiteSpace(paData.PARTICIPANTATTRIBUTEVALUE) && string.IsNullOrWhiteSpace(pa.Value))
                    paData.DISABLE = "Y";

                //Adding PA history data for tracked entity.
                ParticipantAttributeMappingHistory(userId, paData);

                //Updating PA value.
                paData.PARTICIPANTATTRIBUTEVALUE = pa.Value;
                paData.ASOFDATE = pa.AsOfDate;
                paData.LASTMODDATETIME = DateTime.Now;
                paData.LASTMODUSERID = userId;
            }
        }

        private void ParticipantAttributeMappingHistory(int userId, EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING paData)
        {
            var paMappingId = paData.ID;

            if (paMappingId == 0 || !paData.ASOFDATE.HasValue ||
                paData.EMS_PARTICIPANT_ATTRIBUTE.ISTRACKED.Equals("N", StringComparison.OrdinalIgnoreCase))
                return;

            //var q = paData.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORIES.ToString();

            var paHistoryQuery = context.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                .Where(c => c.PARTICIPANTATTRIBUTEMAPPINGID == paMappingId
                                     && c.ASOFDATE == paData.ASOFDATE.Value
                                     && c.PARTICIPANTATTRIBUTEVALUE.Equals(paData.PARTICIPANTATTRIBUTEVALUE));

            var query = paHistoryQuery.ToString();
            var paHistory = paHistoryQuery.FirstOrDefault();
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
        }
    }
}
