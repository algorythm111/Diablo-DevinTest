using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.GrantAttribute;
using EM.DTO.EquityHolderAttribute;
using EM.DTO.GrantAttribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.GrantAttribute
{
    public class ToGrantAttributeValuesGetDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantAttributeValuesMappingResult, GrantAttributeValuesMappingGetDto>();
        }
    }
}
