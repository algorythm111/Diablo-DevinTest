using AutoMapper;
using EM.BusinessLogic.GrantAttribute;
using EM.DTO.GrantAttribute;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.GrantAttribute
{
    public class ToGrantAttributeMappingDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            CreateMap<GrantAttributeMappingResult, GrantAttributeMappingDto>()
            .ForMember(dest => dest.ListOfValues, opt => opt.MapFrom(src => src.ListOfValues.Select(v => new GrantAttributeListValueDto
            {
                Id = v.Id,
                Value = v.Value
            })));

            CreateMap<GrantAttributeListValueResult, GrantAttributeListValueDto>();

        }
    }
}
