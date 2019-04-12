using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPActivationResult to ESPPActivationResultDTO
    /// </summary>
    public class ToESPPActivationResultDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPActivationResult, ESPPActivationResultDTO>();
        }
      }
}