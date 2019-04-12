using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// RestrictedAwardCancellation to RestrictedAwardCancellationDTO
    /// </summary>
    public class ToRestrictedAwardCancellationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<RestrictedAwardCancellation, RestrictedAwardCancellationDTO>();
        }
    }
}