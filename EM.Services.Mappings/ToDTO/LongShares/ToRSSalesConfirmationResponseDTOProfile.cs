using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    /// <summary>
    /// RSSalesConfirmationResponse to RSSalesConfirmationResponseDTO
    /// </summary
    public class ToRSSalesConfirmationResponseDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RSSalesConfirmationResponse, RSSalesConfirmationResponseDTO>();
        }
    }
}
