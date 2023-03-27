using AutoMapper;
using EM.BusinessLogic.Documents.DocPackages;
using EM.DTO.Documents;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Documents
{
    /// <summary>
    /// ReleaseQueueItem to ReleaseQueueItemDTO
    /// </summary>
    public class ToReleaseQueueItemDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReleaseQueueItem, ReleaseQueueItemDTO>();
        }
    }
}
