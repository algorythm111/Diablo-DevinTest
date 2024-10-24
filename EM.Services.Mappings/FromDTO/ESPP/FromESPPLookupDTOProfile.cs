
using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{    /// <summary>
    /// ESPPLookipDTO to ESPPLookup
    /// </summary>
    public class FromESPPLookupDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPLookupDTO, ESPPLookup>();
        }
    }
}