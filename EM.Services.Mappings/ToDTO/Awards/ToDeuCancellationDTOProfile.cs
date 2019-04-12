using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// DeuCancellation to DeuCancellationDTO
    /// </summary>
    public class ToDeuCancellationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<DeuCancellation, DeuCancellationDTO>();
        }
    }
}