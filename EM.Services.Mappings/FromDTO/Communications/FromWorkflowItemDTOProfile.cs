using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

namespace EM.Services.Mappings.FromDTO.Communications
{
    /// <summary>
    /// WorkflowItemDTO to WorkflowItem
    /// </summary>
    public class FromWorkflowItemDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<WorkflowItemDTO, WorkflowItem>();
        }
    }
}