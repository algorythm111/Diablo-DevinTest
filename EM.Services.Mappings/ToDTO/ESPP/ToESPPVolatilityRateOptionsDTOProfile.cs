using AutoMapper;
using EM.BusinessLogic.Accounting;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;


namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPForfeitureOptions to ESPPForfeitureOptionsDTO
    /// </summary>
    public class ToESPPVolatilityRateOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPVolatilityRateOptions, ESPPVolatilityRateOptionsDTO>();
        }
    }
}