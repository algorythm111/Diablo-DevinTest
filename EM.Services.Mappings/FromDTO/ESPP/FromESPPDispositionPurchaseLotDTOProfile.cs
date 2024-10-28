using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPDispositionPurchaseLotDTO to ESPPDispositionPurchaseLot
    /// </summary>
    public class FromESPPDispositionPurchaseLotDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPDispositionPurchaseLotDTO, ESPPDispositionPurchaseLot>();
        }
    }
}