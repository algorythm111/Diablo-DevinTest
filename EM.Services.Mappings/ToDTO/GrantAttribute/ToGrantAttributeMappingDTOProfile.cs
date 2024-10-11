using AutoMapper;
using EM.BusinessLogic.GrantAttribute;
using EM.DTO.GrantAttribute;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.GrantAttribute
{
    public class ToGrantAttributeMappingDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            CreateMap<GrantAttributeListValueResult, GrantAttributeListValueDto>();
            CreateMap<GrantAttributeMappingResult, GrantAttributeMappingDto>();            
        }
    }
}
