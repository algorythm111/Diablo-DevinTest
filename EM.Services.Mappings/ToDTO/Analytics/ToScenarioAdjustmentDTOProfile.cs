using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// <see cref="ScenarioAdjustment"/> to <see cref="ScenarioAdjustmentDTO"/> 
    /// </summary>
    public class ToScenarioAdjustmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ScenarioAdjustment, ScenarioAdjustmentDTO>();
        }
    }
}
