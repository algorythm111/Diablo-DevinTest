using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    /// <summary>
    /// ParticipantAdvisorDTO to ParticipantAdvisor
    /// </summary>
    public class FromParticipantAdvisorDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantAdvisorDTO, ParticipantAdvisor>().IgnoreAllNonExisting();
        }
    }
}