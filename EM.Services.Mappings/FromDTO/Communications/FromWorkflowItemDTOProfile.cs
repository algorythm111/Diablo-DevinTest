using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Communications
{
    /// <summary>
    /// WorkflowItemDTO to WorkflowItem
    /// </summary>
    public class FromWorkflowItemDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<WorkflowItemDTO, WorkflowItem>();
        }
    }
}