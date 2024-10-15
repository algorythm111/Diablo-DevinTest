using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPEligibilityOptions to ESPPEligibilityOptionsDTO
    /// </summary>
    public class ToESPPEligibilityOptionsDTOProfile: Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEligibilityOptions, ESPPEligibilityOptionsDTO>();
        }
    }
}