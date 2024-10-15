using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    /// <summary>
    /// ParticipantLongSharesDataDTO to ParticipantLongSharesData
    /// </summary>
    public class FromParticipantLongSharesDataDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantLongSharesDataDTO, ParticipantLongSharesData>().IgnoreAllNonExisting();
        }
    }
}