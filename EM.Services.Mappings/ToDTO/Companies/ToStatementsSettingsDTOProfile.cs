using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;

namespace EM.Services.Mappings.ToDTO.Companies
{
    /// <summary>
    /// Statements Settings
    /// </summary>
    public class ToStatementsSettingsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<StatementsSettings, StatementsSettingsDTO>();
        }
    }
}