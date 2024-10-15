using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// ProcessedBankingEvent to ProcessedBankingEventDTO
    /// </summary>
    public class ToProcessedBankingEventDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessedBankingEvent, ProcessedBankingEventDTO>();
        }
    }
}