using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;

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
        protected override void Configure()
        {
            Mapper.CreateMap<FixExerciseSettings, FixExerciseSettingsDTO>();
        }
    }
}