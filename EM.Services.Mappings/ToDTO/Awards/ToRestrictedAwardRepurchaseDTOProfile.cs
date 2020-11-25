using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// RestrictedAwardRepurchase to RestrictedAwardRepurchaseDTO
    /// </summary>
    public class ToRestrictedAwardRepurchaseDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RestrictedAwardRepurchase, RestrictedAwardRepurchaseDTO>();
        }
    }
}
