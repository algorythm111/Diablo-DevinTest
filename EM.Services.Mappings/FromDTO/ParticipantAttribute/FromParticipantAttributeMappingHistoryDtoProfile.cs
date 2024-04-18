using AutoMapper;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.ParticipantAttribute;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.ParticipantAttribute
{
    /// <summary>
    /// This will map participant attribute create dto to participant attribute business object.
    /// </summary>
    public class FromParticipantAttributeMappingHistoryDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantAttributeHistoryUpdateDto, ParticipantAttributeHistoryToUpdate>();
            Mapper.CreateMap<ParticipantAttributeHistoryUpdateDto.History, ParticipantAttributeHistoryToUpdate.History>();
        }
    }
}
