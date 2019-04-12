using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPForfeitureOptionsDTO to ESPPForfeitureOptions
    /// </summary>
    public class FromESPPVolatilityRateOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPVolatilityRateOptionsDTO, ESPPVolatilityRateOptions>();
        }
    }
}