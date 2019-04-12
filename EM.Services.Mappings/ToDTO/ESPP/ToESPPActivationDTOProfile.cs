using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPActivation to ESPPActivationDTO
    /// </summary>
    public class ToESPPActivationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPActivation, ESPPActivationDTO>();
        }
    }
}