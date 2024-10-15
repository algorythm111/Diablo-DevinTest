using AutoMapper;
using EM.BusinessLogic.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPForfeitureOptionsDTO to ESPPForfeitureOptions
    /// </summary>
    public class FromESPPForfeitureOptionsDTOProfile: Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPForfeitureOptionsDTO, ESPPForfeitureOptions>();
        }
}
}