using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// VestingTemplateSegment to VestingTemplateSegmentDTO
    /// </summary>
    public class ToVestingTemplateSegmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<VestingTemplateSegment, VestingTemplateSegmentDTO>();
        }
    }
}