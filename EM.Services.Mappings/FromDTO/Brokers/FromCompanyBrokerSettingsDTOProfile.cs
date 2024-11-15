using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Brokers
{
    /// <summary>
    /// 
    /// </summary>
    public class FromCompanyBrokerSettingsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyBrokerSettingsDTO, CompanyBrokerSettings>().IgnoreAllNonExisting();
        }
    }
}