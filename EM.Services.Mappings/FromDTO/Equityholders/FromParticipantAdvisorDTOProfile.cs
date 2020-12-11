using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantAdvisorDTO, ParticipantAdvisor>().IgnoreAllNonExisting();
        }
    }
}