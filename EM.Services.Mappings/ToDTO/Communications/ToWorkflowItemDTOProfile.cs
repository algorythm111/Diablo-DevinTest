using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// WorkflowItem to WorkflowItemDTO
    /// </summary>
    public class ToWorkflowItemDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<WorkflowItem, WorkflowItemDTO>();
        }
    }
}