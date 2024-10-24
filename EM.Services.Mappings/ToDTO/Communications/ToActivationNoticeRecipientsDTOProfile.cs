using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// 
    /// </summary>
    public class ToActivationNoticeRecipientsDTOProfile : Profile
    {
        /// <summary>
        /// automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ActivationNoticeRecipients, ActivationNoticeRecipientsDTO>();
        }

    }
}