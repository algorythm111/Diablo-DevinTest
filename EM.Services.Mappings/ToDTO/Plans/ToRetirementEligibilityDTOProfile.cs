using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Plans
{
    /// <summary>
    /// RetirementEligibility to RetirementEligibilityDTO
    /// </summary>
    public class ToRetirementEligibilityDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RetirementEligibility, RetirementEligibilityDTO>();
        }
    }
}
