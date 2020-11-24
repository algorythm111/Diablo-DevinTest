using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Securities
{
    /// <summary>
    /// BlackoutAssignmentDTO to BlackoutAssignmentDTO
    /// </summary>
    public class FromBlackoutAssignmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BlackoutAssignmentDTO, BlackoutAssignment>();
        }
    }
}