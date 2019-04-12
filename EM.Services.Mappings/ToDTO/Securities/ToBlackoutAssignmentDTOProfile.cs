using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// BlackoutAssignment to BlackoutAssignmentDTO
    /// </summary>
    public class ToBlackoutAssignmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<BlackoutAssignment, BlackoutAssignmentDTO>();
        }
    }
}