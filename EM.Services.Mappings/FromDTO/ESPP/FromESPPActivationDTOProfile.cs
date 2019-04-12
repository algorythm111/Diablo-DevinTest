using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;


namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// From ESPPActivationDTO to FromESPPActivation
    /// </summary>
    public class FromESPPActivationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPActivationDTO, ESPPActivation>();
        }
    }
}