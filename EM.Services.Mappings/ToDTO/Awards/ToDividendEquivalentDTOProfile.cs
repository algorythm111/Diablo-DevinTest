using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// DividendEquivalent to DividendEquivalentDTO
    /// </summary>
    public class ToDividendEquivalentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<DividendEquivalent, DividendEquivalentDTO>();
        }
    }
}