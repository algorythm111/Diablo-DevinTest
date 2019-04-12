using AutoMapper;
using EM.BusinessLogic.Integrations;
using EM.DTO.Integrations;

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
        protected override void Configure()
        {
            Mapper.CreateMap<IssuerIntegrationTransferStatus, IssuerIntegrationTransferStatusDTO>();
        }
    }
}