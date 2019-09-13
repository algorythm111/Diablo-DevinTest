using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// 
    /// </summary>
    public class ToActivationNoticeOptionsDTOProfile : Profile
    {
        /// <summary>
        /// automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ActivationNoticeOptions, ActivationNoticeOptionsDTO>();
        }

    }
}