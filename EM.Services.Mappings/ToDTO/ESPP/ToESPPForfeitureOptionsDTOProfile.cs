using AutoMapper;
using EM.BusinessLogic.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPForfeitureOptions to ESPPForfeitureOptionsDTO
    /// </summary>
    public class ToESPPForfeitureOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPForfeitureOptions, ESPPForfeitureOptionsDTO>();
        }
    }
}