using AutoMapper;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.GrantAttribute;
using EM.DTO.EquityHolderAttribute;
using EM.DTO.GrantAttribute;
using EM.Services.Mappings.FromDTO.Awards;
using NewRelic.Api.Agent;
using System.Linq;

namespace EM.Services.Mappings.FromDTO.GrantAttribute
{
    public class FromGrantAttributeMappingDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            CreateMap<GrantAttributeMappingDto, GrantAttributeMappingResult>()
            .ForMember(dest => dest.ListOfValues, opt => opt.MapFrom(src => src.ListOfValues.Select(v => new GrantAttributeListValueDto
            {
                Id = v.Id,
                Value = v.Value
            })));

            CreateMap<GrantAttributeListValueDto, GrantAttributeListValueResult>();
            
        }
    }
}
