using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Connectors
{
    /// <summary>
    /// ExportFileDefinition to ExportFileDefinitionDTO
    /// </summary>
    public class ToExportFileDefinitionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Config
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ExportFileDefinition, ExportFileDefinitionDTO>().IgnoreAllNonExisting();
        }
    }
}