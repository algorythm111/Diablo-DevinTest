using AutoMapper;
using EM.BusinessLogic.Integrations;
using EM.DTO.Integrations;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Integrations
{
    /// <summary>
    /// IssuerIntegrationTransferStatus to IssuerIntegrationTransferStatusDTO
    /// </summary>
    public class ToIssuerIntegrationTransferStatusDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<IssuerIntegrationTransferStatus, IssuerIntegrationTransferStatusDTO>();
        }
    }
}