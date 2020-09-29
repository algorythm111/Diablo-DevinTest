using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    public class ToProcessedBankingTrueUpEventDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessedPerformanceTrueUpEvent, ProcessedPerformanceTrueUpEventDTO>();
        }
    }
}
