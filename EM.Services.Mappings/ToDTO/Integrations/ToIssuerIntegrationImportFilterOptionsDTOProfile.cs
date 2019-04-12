using AutoMapper;
using EM.BusinessLogic.Integrations;
using EM.DTO.Integrations;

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
        protected override void Configure()
        {
            Mapper.CreateMap<IssuerIntegrationImportFilterOptions, IssuerIntegrationImportFilterOptionsDTO>();
        }
    }
}