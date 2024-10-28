using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// ProcessedBankingEventDTO to ProcessedBankingEvent
    /// </summary>
    public class FromProcessedBankingEventDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessedBankingEventDTO, ProcessedBankingEvent>().ForMember(dest => dest.AwardType,
                src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)));
        }
    }
}