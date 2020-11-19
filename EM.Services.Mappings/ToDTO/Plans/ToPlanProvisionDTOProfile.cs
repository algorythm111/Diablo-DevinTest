using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Plans
{
    /// <summary>
    /// PlanProvision to PlanProvisionDTO
    /// </summary>
    public class ToPlanProvisionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PlanProvision, PlanProvisionDTO>();
        }
    }
}