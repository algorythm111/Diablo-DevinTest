using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    /// <summary>
    /// ParticipantGroupDTO to ParticipantGroup
    /// </summary>
    public class FromParticipantGroupDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantGroupDTO, ParticipantGroup>().IgnoreAllNonExisting();
        }
    }
}