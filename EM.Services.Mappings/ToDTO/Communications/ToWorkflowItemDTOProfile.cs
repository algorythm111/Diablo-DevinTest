using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// WorkflowItem to WorkflowItemDTO
    /// </summary>
    public class ToWorkflowItemDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<WorkflowItem, WorkflowItemDTO>();
        }
    }
}