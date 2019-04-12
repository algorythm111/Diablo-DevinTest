using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPVolatilityRateDTO to ESPPVolatilityRate
    /// </summary>
    public class FromESPPVolatilityRateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPVolatilityRateDTO, ESPPVolatilityRate>();
        }
    }
}