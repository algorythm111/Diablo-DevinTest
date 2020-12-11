using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// PlanProvisionOverrideDTO to PlanProvisionOverride
    /// </summary>
    public class FromPlanProvisionOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PlanProvisionOverrideDTO, PlanProvisionOverride>();
        }
    }
}