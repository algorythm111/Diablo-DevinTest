using AutoMapper;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.ParticipantAttribute;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ParticipantAttribute
{
    public class ToParticipantAttributeParticipantValuesGetDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantAttributeParticipantMappingResult, ParticipantAttributeParticipantMappingGetDto>();
        }
    }
}
