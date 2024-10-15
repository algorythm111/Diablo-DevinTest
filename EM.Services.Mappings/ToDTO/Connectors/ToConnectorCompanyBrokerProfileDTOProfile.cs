using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Connectors
{
    /// <summary>
    /// ConnectorCompanyProfile to ConnectorCompanyProfileDTO
    /// </summary>
    public class ToConnectorCompanyBrokerProfileDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ConnectorCompanyProfile, ConnectorCompanyBrokerProfileDTO>();
        }
    }
}