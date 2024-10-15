using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Services.Mappings.FromDTO.Common;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// VestingTemplateSegmentDTO to VestingTemplateSegment
    /// </summary>
    public class FromVestingTemplateSegmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<VestingTemplateSegmentDTO, VestingTemplateSegment>()
                .ForMember(dest => dest.PeriodicUnitType, src => src.ResolveUsing(x => ReverseCommonEnumMapping.MapPeriodicUnitType(x.PeriodicUnitType)))
                .ForMember(dest => dest.VestFrequency, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapVestFrequency(x.VestFrequency)))
                .IgnoreAllNonExisting();
        }
    }
}