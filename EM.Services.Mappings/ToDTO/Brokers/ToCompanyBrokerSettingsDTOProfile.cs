using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using Datadog.Trace.Annotations;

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