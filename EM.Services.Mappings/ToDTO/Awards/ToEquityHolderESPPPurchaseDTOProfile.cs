using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// ESPPPurchase to ESPPPurchaseDTO
    /// </summary>
    public class ToEquityHolderESPPPurchaseDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderESPPPurchase, EquityHolderESPPPurchaseDTO>();
        }
    }
}
