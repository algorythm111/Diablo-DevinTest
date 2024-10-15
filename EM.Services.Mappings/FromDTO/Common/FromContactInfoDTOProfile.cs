using AutoMapper;
using EM.BusinessLogic.Common;
using EM.DTO.Common;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Common
{
    /// <summary>
    /// 
    /// </summary>
    public class FromContactInfoDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ContactInfoDTO, ContactInfo>().IgnoreAllNonExisting();
        }
    }
}