using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ExportFileDefinitionDTO, ExportFileDefinition>().IgnoreAllNonExisting();
        }
    }
}