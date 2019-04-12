using AutoMapper;
using EM.BusinessLogic.Accounting;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPEligibilityOptions to ESPPEligibilityOptionsDTO
    /// </summary>
    public class ToESPPEligibilityOptionsDTOProfile: Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEligibilityOptions, ESPPEligibilityOptionsDTO>();
        }
    }
}