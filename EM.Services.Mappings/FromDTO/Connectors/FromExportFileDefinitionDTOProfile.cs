using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Connectors
{
    /// <summary>
    /// ExportFileDefinitionDTO to ExportFileDefinition
    /// </summary>
    public class FromExportFileDefinitionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ExportFileDefinitionDTO, ExportFileDefinition>().IgnoreAllNonExisting();
        }
    }
}