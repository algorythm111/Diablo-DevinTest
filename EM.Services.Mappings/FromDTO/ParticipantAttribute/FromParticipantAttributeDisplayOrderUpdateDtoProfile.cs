using AutoMapper;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.ParticipantAttribute;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.ParticipantAttribute
{
    public class FromParticipantAttributeDisplayOrderUpdateDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantAttributeDisplayOrderUpdateDTO, ParticipantAttributeDisplayOrderToUpdate>();
        }
    }
}


