using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Analytics
{
    /// <summary>
    /// <see cref="OutcomeScenarioDTO"/> to <see cref="OutcomeScenario"/> 
    /// </summary>
    public class FromOutcomeScenarioDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<OutcomeScenarioDTO, OutcomeScenario>();
        }
    }
}
