using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ActivationNoticeRecipients, ActivationNoticeRecipientsDTO>();
        }

    }
}