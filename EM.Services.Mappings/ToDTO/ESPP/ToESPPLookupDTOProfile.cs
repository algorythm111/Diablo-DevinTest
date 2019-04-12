using AutoMapper;
using EM.BusinessLogic.Accounting;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;


namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPLookup to ESPPLookup
    /// DTO
    /// </summary>
    public class ToESPPLookupDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPLookup, ESPPLookupDTO>();
        }
    }
}