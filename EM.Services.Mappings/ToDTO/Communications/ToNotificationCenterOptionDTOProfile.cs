using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// NotificationCenterOption to NotificationCenterOptionDTO
    /// </summary>
    public class ToNotificationCenterOptionDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<NotificationCenterOption, NotificationCenterOptionDTO>();
        }
    }
}