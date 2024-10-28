using AutoMapper;
using EM.BusinessLogic.Common;
using EM.DTO.Common;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Common
{
    /// <summary>
    /// Automapper configuration for FtpProfile
    /// </summary>
    public class FromFtpProfileDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FtpProfileDTO, FtpProfile>();
        }
    }
}