using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// RestrictedAwardRepurchaseDTO to RestrictedAwardRepurchase
    /// </summary>
    public class FromRestrictedAwardRepurchaseDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RestrictedAwardRepurchaseDTO, RestrictedAwardRepurchase>();
        }
    }
}
