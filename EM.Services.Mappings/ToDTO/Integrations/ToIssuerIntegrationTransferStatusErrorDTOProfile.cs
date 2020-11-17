using AutoMapper;
using EM.BusinessLogic.Integrations;
using EM.DTO.Integrations;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Integrations
{
    /// <summary>
    /// IssuerIntegrationTransferStatusError to IssuerIntegrationTransferStatusErrorDTO 
    /// </summary>
    public class ToIssuerIntegrationTransferStatusErrorDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<IssuerIntegrationTransferStatusError, IssuerIntegrationTransferStatusErrorDTO>();
        }
    }
}