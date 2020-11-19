using AutoMapper;
using EM.BusinessLogic.Home;
using EM.DTO.Home;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Home
{  
    /// <summary>
   /// 
   /// </summary>
    public class FromESPPMilestoneDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPMilestoneDTO, ESPPMilestone>();
        }
}
}