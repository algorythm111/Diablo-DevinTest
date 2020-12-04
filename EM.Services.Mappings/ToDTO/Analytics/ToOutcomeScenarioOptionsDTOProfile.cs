using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;
namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// <see cref="OutcomeScenarioOptions"/> to <see cref="OutcomeScenarioOptionsDTO"/>
    /// </summary>
    public class ToOutcomeScenarioOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<OutcomeScenarioOptions, OutcomeScenarioOptionsDTO>();
        }
    }
}