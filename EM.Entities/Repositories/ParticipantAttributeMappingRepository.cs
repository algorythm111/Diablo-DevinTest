using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.ParticipantAttribute;
using FluentValidation;
using NewRelic.Api.Agent;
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
    }
}
