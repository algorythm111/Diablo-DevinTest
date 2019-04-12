using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// PSUB to PSUBDTO
    /// </summary>
    public class ToPSUBDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PSUB, PSUBDTO>();
        }
    }
}