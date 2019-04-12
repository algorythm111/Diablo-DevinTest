using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// BrokerCodesDTO to BrokerCodes
    /// </summary>
    public class FromGeneralCodesDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<GeneralCodesDTO, GeneralCodes>();
        }
    }
}