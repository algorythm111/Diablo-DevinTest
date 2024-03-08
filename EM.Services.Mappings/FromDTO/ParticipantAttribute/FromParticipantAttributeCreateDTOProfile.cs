using AutoMapper;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.ParticipantAttribute;
using EM.Services.Helpers;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.ParticipantAttribute
{
    /// <summary>
    /// This will map participant attribute create dto to participant attribute business object.
    /// </summary>
    public class FromParticipantAttributeCreateDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantAttributeCreateDTO, ParticipantAttributeToCreate>()
                .ForMember(dest => dest.Name, src => src.ResolveUsing(x => MappingResolver.SanitizeInput(x.Name)))
                .ForMember(dest => dest.Description, src => src.ResolveUsing(x => MappingResolver.SanitizeInput(x.Description)));
        }
    }
}
