using AutoMapper;
using EM.BusinessLogic.Users;
using EM.DTO.Users;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Users
{
    /// <summary>
    /// SiteSessionConfig to SiteSessionConfigDTO
    /// </summary>
    public class ToSiteSessionConfigDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SiteSessionConfig, SiteSessionConfigDTO>();
        }
    }
}