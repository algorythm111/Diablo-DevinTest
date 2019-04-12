using AutoMapper;
using EM.BusinessLogic.Integrations;
using EM.DTO.Integrations;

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
        protected override void Configure()
        {
            Mapper.CreateMap<IssuerIntegrationTransferStatusError, IssuerIntegrationTransferStatusErrorDTO>();
        }
    }
}