using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPForfeitureExpPercent to ESPPForfeitureExpPercentDTO
    /// </summary>
    public class ToESPPForfeitureExpPercentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPForfeitureExpPercent, ESPPForfeitureExpPercentDTO>();
        }
    }
}