using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// ProcessPerfAwardFilters to ProcessPerfAwardFiltersDTO
    /// </summary>
    public class ToProcessPerfAwardFiltersDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configurationProcessEventsFilters
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessPerfAwardFilters, ProcessPerfAwardFiltersDTO>();
        }
    }
}