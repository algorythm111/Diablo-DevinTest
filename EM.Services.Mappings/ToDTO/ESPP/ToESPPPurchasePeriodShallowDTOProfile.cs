using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPPurchasePeriodShallow to ESPPPurchasePeriodShallowDTO
    /// </summary>
    public class ToESPPPurchasePeriodShallowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPurchasePeriodShallow, ESPPPurchasePeriodShallowDTO>();
        }
    }
}