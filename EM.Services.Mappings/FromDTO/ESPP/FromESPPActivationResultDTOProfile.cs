using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;


namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// From ESPPActivationResultDTO to ESPPActivationResult
    /// </summary>
    public class FromESPPActivationResultDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPActivationResultDTO, ESPPActivationResult>();
        }
    }
}