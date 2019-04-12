using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessedBankingEvent, ProcessedBankingEventDTO>();
        }
    }
}