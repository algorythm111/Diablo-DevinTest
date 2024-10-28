using AutoMapper;
using EM.BusinessLogic.Workflow;
using EM.DTO.Workflow;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Workflow
{
    /// <summary>
    /// WorkflowEmailDTO to WorkflowEmail
    /// </summary>
    public class FromWorkflowEmailDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<WorkflowEmailDTO, WorkflowEmail>();
        }
    }
}