using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

namespace EM.Services.Mappings.FromDTO.Communications
{
    /// <summary>
    /// OgcNotificationDTO to OgcNotification
    /// </summary>
    public class FromOgcNotificationDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<OgcNotificationDTO, OgcNotification>();
        }
    }
}