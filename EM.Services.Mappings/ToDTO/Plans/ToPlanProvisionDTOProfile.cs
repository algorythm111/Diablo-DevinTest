using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;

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
        protected override void Configure()
        {
            Mapper.CreateMap<PlanProvision, PlanProvisionDTO>();
        }
    }
}