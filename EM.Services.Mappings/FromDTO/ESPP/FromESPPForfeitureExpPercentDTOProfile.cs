using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPForfeitureExpPercentDTO to ESPPForfeitureExpPercent
    /// </summary>
    public class FromESPPForfeitureExpPercentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPForfeitureExpPercentDTO, ESPPForfeitureExpPercent>();
        }
    }
}