using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.LongShares
{
    /// <summary>
    /// RSSalesConfirmationRequestsDTO to RSSalesConfirmationRequests
    /// </summary>
    public class FromRSSalesConfirmationRequestsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RSSalesConfirmationRequestsDTO, RSSalesConfirmationRequests>();
        }
    }
}
