using AutoMapper;
using EM.BusinessLogic.Workflow;
using EM.DTO.Workflow;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Workflow
{
    /// <summary>
    /// ImportError to ImportErrorDTO
    /// </summary>
    public class ToImportErrorDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ImportError, ImportErrorDTO>();
        }
    }
}