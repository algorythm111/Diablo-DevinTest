using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RestrictedAwardCancellation, RestrictedAwardCancellationDTO>();
        }
    }
}