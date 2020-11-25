using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using NewRelic.Api.Agent;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<StatementsSettings, StatementsSettingsDTO>();
        }
    }
}