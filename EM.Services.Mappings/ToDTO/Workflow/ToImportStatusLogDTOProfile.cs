using AutoMapper;
using EM.BusinessLogic.Workflow;
using EM.DTO.Workflow;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Workflow
{
    /// <summary>
    /// ImportStatusQueryLog to ImportStatusLogDTO
    /// </summary>
    public class ToImportStatusLogDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ImportStatusQueryLog, ImportStatusLogDTO>();
        }
    }
}