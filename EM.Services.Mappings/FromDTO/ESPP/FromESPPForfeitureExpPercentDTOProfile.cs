using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPForfeitureExpPercentDTO to ESPPForfeitureExpPercent
    /// </summary>
    public class FromESPPForfeitureExpPercentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPForfeitureExpPercentDTO, ESPPForfeitureExpPercent>();
        }
    }
}