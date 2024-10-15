using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Analytics
{
    /// <summary>
    /// <see cref="ScenarioAdjustmentDTO"/> to <see cref="ScenarioAdjustment"/> 
    /// </summary>
    public class FromScenarioAdjustmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ScenarioAdjustmentDTO, ScenarioAdjustment>();
        }
    }
}
