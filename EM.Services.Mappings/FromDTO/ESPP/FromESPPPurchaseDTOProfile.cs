using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPPurchaseDTO to ESPPPurchase
    /// </summary>
    public class FromESPPPurchaseDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPurchaseDTO, ESPPPurchase>();
        }
    }
}