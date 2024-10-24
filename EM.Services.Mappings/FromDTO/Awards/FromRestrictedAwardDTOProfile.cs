using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// RestrictedAwardDTO to RestrictedAward
    /// </summary>
    public class FromRestrictedAwardDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RestrictedAwardDTO, RestrictedAward>()
                .IncludeBase<BaseAwardDTO, BaseAward>()
                .IgnoreAllNonExisting();
        }
    }
}