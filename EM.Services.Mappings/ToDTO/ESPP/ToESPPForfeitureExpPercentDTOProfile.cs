using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPForfeitureExpPercent to ESPPForfeitureExpPercentDTO
    /// </summary>
    public class ToESPPForfeitureExpPercentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPForfeitureExpPercent, ESPPForfeitureExpPercentDTO>();
        }
    }
}