using AutoMapper;
using EM.BusinessLogic.Workflow;
using EM.DTO.Workflow;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Workflow
{
    /// <summary>
    /// WorkflowEmail to WorkflowEmailDTO
    /// </summary>
    public class ToWorkflowEmailDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<WorkflowEmail, WorkflowEmailDTO>();
        }
    }
}