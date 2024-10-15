using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPOfferingPeriodElectionSettings to ESPPOfferingPeriodElectionSettingsDTO
    /// </summary>
    public class ToESPPOfferingPeriodElectionSettingsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ElectionSettings, ElectionSettingsDTO>();
        }
    }
}