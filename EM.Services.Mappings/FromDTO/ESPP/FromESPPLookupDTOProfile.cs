
using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.FromDTO.ESPP
{    /// <summary>
    /// ESPPLookipDTO to ESPPLookup
    /// </summary>
    public class FromESPPLookupDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPLookupDTO, ESPPLookup>();
        }
    }
}