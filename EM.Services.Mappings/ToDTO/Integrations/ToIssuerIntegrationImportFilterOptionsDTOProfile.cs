using AutoMapper;
using EM.BusinessLogic.Integrations;
using EM.DTO.Integrations;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Integrations
{
    /// <summary>
    /// IssuerIntegrationImportFilterOptions to IssuerIntegrationImportFilterOptionsDTO
    /// </summary>
    public class ToIssuerIntegrationImportFilterOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<IssuerIntegrationImportFilterOptions, IssuerIntegrationImportFilterOptionsDTO>();
        }
    }
}