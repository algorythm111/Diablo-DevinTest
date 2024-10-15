using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Companies
{
    public class ToParticipantPortalSettingsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantPortalSettings, ParticipantPortalSettingsDTO>();
        }
    }
}
