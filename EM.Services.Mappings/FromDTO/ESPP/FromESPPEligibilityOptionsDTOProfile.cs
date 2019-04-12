using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPEligibilityOptionsDTO to ESPPEligibilityOptions
    /// </summary>
    public class FromESPPEligibilityOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEligibilityOptionsDTO, ESPPEligibilityOptions>();
        }
    }
}