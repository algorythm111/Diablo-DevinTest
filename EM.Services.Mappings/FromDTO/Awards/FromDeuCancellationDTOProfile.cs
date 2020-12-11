using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// DeuCancellationDTO to DeuCancellation
    /// </summary>
    public class FromDeuCancellationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DeuCancellationDTO, DeuCancellation>()
                .IgnoreAllNonExisting();
        }
    }
}