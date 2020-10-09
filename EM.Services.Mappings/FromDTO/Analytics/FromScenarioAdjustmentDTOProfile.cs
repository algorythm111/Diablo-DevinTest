using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.Enums;
using EM.DTO.Analytics;
using EM.Utilities.Extensions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ScenarioAdjustmentDTO, ScenarioAdjustment>();
        }
    }
}
