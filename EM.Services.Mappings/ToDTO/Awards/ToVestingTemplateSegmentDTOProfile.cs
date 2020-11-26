using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using NewRelic.Api.Agent;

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