using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// performanceCycleParameterDTO to performanceCycleParameter
    /// </summary>
    public class FromPerformanceCycleParameterDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceCycleParameterDTO, PerformanceCycleParameter>()
                .ForMember(dest => dest.PerformanceAwardType,
                    src =>
                        src.ResolveUsing(
                            x => ReverseAwardEnumMapping.MapPerformanceAwardType(x.PerformanceAwardType)))
                            .IgnoreAllNonExisting();
        }
    }
}