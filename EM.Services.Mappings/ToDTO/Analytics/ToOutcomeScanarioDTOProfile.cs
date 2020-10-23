using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.Enums;
using EM.DTO.Analytics;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// <see cref="OutcomeScenario"/> to <see cref="OutcomeScenarioDTO"/> 
    /// </summary>
    public class ToOutcomeScanarioDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<OutcomeScenario, OutcomeScenarioDTO>();
        }
    }
}
