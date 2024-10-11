using AutoMapper;
using EM.BusinessLogic.GrantAttribute;
using EM.DTO.GrantAttribute;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.GrantAttribute
{
    public class FromGrantAttributeListValueProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantAttributeListValueDto, GrantAttributeListValueResult>();
        }
    }
}
