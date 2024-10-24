using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPEligibilityOptionsDTO to ESPPEligibilityOptions
    /// </summary>
    public class FromESPPEligibilityOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEligibilityOptionsDTO, ESPPEligibilityOptions>();
        }
    }
}