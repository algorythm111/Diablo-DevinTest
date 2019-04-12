using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPEligibilityShallow to ESPPEligibilityShallowDTO
    /// </summary>
    public class ToESPPEligibilityShallowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEligibilityShallow, ESPPEligibilityShallowDTO>();
        }
    }
}