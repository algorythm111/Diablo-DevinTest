using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;
using NewRelic.Api.Agent;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<OutcomeScenarioDTO, OutcomeScenario>();
        }
    }
}
