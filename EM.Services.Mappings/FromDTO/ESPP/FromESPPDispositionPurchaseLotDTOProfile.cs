using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPDispositionPurchaseLotDTO, ESPPDispositionPurchaseLot>();
        }
    }
}