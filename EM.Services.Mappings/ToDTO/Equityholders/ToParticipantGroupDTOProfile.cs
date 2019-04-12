using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantGroup, ParticipantGroupDTO>();
        }
    }
}