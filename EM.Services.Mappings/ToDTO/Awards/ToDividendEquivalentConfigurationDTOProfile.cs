using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// DividendEquivalentConfiguration to DividendEquivalentConfigurationDTO
    /// </summary>
    public class ToDividendEquivalentConfigurationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<DividendEquivalentConfiguration, DividendEquivalentConfigurationDTO>();
        }
    }
}