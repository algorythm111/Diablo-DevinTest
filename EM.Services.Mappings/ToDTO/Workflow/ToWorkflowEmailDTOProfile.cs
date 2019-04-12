using AutoMapper;
using EM.BusinessLogic.Workflow;
using EM.DTO.Workflow;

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
        protected override void Configure()
        {
            Mapper.CreateMap<WorkflowEmail, WorkflowEmailDTO>();
        }
    }
}