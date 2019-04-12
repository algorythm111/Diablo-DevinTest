using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPPurchaseShallow to ESPPPurchaseShallowDTO
    /// </summary>
    public class ToESPPPurchaseShallowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPurchaseShallow, ESPPPurchaseShallowDTO>();
        }
    }
}