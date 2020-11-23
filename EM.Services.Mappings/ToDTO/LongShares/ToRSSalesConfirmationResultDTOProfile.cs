using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    /// <summary>
    /// RSSalesConfirmationResult to RSSalesConfirmationResultDTO
    /// </summary
    public class ToRSSalesConfirmationResultDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RSSalesConfirmationResult, RSSalesConfirmationResultDTO>();
        }
    }
}
