using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPPurchasePeriodDTO to ESPPPurchasePeriod
    /// </summary>
    public class FromESPPPurchasePeriodDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPurchasePeriodDTO, ESPPPurchasePeriod>();
        }
    }
}