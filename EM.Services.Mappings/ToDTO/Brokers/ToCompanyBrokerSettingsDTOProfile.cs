using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Brokers
{
    /// <summary>
    /// 
    /// </summary>
    public class ToCompanyBrokerSettingsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyBrokerSettings, CompanyBrokerSettingsDTO>();
        }
    }
}