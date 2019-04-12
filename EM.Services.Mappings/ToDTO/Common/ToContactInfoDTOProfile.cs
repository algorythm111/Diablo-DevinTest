using AutoMapper;
using EM.BusinessLogic.Common;
using EM.DTO.Common;

namespace EM.Services.Mappings.ToDTO.Common
{
    /// <summary>
    /// 
    /// </summary>
    public class ToContactInfoDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ContactInfo, ContactInfoDTO>();
        }
    }
}