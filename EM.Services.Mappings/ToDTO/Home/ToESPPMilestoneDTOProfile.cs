using AutoMapper;
using EM.BusinessLogic.Home;
using EM.DTO.Home;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Home
{
    /// <summary>
    /// 
    /// </summary>
    public class ToESPPMilestoneDTOProfile : Profile
    {
        /// <summary>
        /// 
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPMilestone, ESPPMilestoneDTO>();
        }
    }
}