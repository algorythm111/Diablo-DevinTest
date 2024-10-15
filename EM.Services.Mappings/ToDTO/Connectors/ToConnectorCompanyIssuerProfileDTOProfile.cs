using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Connectors
{
    /// <summary>
    /// ConnectorCompanyProfile to ConnectorCompanyIssuerProfileDTO
    /// </summary>
    public class ToConnectorCompanyIssuerProfileDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ConnectorCompanyProfile, ConnectorCompanyIssuerProfileDTO>();
        }
    }
}