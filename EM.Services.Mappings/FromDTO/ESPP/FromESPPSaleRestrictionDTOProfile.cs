using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPSaleRestrictionDTO to ESPPSaleRestriction
    /// </summary>
    public class FromESPPSaleRestrictionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPSaleRestrictionDTO, ESPPSaleRestriction>();
        }
    }
}
