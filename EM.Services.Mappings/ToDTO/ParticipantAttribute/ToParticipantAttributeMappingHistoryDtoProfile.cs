using AutoMapper;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.ParticipantAttribute;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.ParticipantAttribute
{
    public class ToParticipantAttributeMappingHistoryDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantAttributeHistoryResult, ParticipantAttributeHistoryDto>()
                .ForMember(dest => dest.ValueType, src => src.MapFrom(opt => opt.ValueType));
        }
    }
}
