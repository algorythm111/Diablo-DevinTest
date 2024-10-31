using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Communications
{
    /// <summary>
    /// OgcNotificationDTO to OgcNotification
    /// </summary>
    public class FromOgcNotificationDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<OgcNotificationDTO, OgcNotification>();
        }
    }
}