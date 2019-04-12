using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;

namespace EM.Services.Mappings.ToDTO.Companies
{
    /// <summary>
    /// Dashboard Settings
    /// </summary>
    public class ToDashboardSettingsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<DashboardSettings, DashboardSettingsDTO>();
        }
    }
}