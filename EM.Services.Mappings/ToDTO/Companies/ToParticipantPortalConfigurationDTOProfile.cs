using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Companies
{
    /// <summary>
    /// PortalConfiguration to PortalConfigurationDTO
    /// </summary>
    public class ToParticipantPortalConfigurationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantPortalConfiguration, ParticipantPortalConfigurationDTO>();
        }
    }
}