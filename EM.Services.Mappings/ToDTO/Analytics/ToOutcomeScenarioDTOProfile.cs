using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// <see cref="OutcomeScenario"/> to <see cref="OutcomeScenarioDTO"/> 
    /// </summary>
    public class ToOutcomeScenarioDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<OutcomeScenario, OutcomeScenarioDTO>();
        }
    }
}
