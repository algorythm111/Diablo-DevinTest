using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// PlanProvisionOverride to PlanProvisionOverrideDTO
    /// </summary>
    public class ToPlanProvisionOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PlanProvisionOverride, PlanProvisionOverrideDTO>();
        }
    }
}