using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// SecurityOptions to SecurityOptionsDTO
    /// </summary>
    public class ToSecurityOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<SecurityOptions, SecurityOptionsDTO>();
        }
    }
}