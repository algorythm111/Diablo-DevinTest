using AutoMapper;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.ParticipantAttribute;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.ParticipantAttribute
{
    public class ToParticipantAttributeNameGetDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantAttributeNameResult, ParticipantAttributeNameGetDto>();
        }
    }
}
