using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// PSUM to PSUMDTO
    /// </summary>
    public class ToPSUMDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PSUM, PSUMDTO>();
        }
    }
}