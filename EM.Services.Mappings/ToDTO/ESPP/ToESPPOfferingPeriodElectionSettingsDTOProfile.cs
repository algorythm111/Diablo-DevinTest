using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ElectionSettings, ElectionSettingsDTO>();
        }
    }
}