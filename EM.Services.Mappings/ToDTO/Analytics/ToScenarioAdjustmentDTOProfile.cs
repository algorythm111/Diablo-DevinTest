using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.Enums;
using EM.DTO.Analytics;
using EM.Utilities.Extensions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ScenarioAdjustment, ScenarioAdjustmentDTO>();
        }
    }
}
