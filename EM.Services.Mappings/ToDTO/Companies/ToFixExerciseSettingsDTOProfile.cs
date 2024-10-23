using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Companies
{
    /// <summary>
    /// Fix Exercise Settings
    /// </summary>
    public class ToFixExerciseSettingsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FixExerciseSettings, FixExerciseSettingsDTO>();
        }
    }
}