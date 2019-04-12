using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPDispositionPurchaseLot to ESPPDispositionPurchaseLotDTO
    /// </summary>
    public class ToESPPDispositionPurchaseLotDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPDispositionPurchaseLot, ESPPDispositionPurchaseLotDTO>();
        }
    }
}