using AutoMapper;
using EM.DTO.Common;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// From object to PrimitiveDTO
    /// </summary>
    public class ToPrimitiveDTOProfile: Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<object, PrimitiveDTO>()
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src));
        }
    }
}
