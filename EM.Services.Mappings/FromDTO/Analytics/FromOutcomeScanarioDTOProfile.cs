using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.Enums;
using EM.DTO.Analytics;
using EM.Utilities.Extensions;


namespace EM.Services.Mappings.FromDTO.Analytics
{
    /// <summary>
    /// <see cref="OutcomeScenarioDTO"/> to <see cref="OutcomeScenario"/> 
    /// </summary>
    public class FromOutcomeScanarioDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<OutcomeScenarioDTO, OutcomeScenario>();
        }
    }
}
