using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPDispositionShallow to ESPPDispositionShallowDTO
    /// </summary>
    public class ToESPPDispositionShallowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPDispositionShallow, ESPPDispositionShallowDTO>();
        }
    }
}