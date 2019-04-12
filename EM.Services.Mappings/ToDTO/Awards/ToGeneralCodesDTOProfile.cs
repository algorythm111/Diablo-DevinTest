using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// GeneralCodes to GeneralCodesDTO
    /// </summary>
    public class ToGeneralCodesDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<GeneralCodes, GeneralCodesDTO>();
        }
    }
}