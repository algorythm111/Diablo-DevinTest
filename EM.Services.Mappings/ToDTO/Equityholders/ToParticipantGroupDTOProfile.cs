using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    /// <summary>
    /// ParticipantGroup to ParticipantGroupDTO
    /// </summary>
    public class ToParticipantGroupDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantGroup, ParticipantGroupDTO>();
        }
    }
}