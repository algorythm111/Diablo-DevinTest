using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    /// <summary>
    /// ParticipantAdvisor to ParticipantAdvisorDTO
    /// </summary>
    public class ToParticipantAdvisorDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantAdvisor, ParticipantAdvisorDTO>().IgnoreAllNonExisting();
        }
    }
}