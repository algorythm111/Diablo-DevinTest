using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ConnectorCompanyProfile, ConnectorCompanyIssuerProfileDTO>();
        }
    }
}