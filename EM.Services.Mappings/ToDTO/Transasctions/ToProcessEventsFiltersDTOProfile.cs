using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// ProcessEventsFilters to ProcessEventsFiltersDTO
    /// </summary>
    public class ToProcessEventsFiltersDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configurationProcessEventsFilters
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessEventsFilters, ProcessEventsFiltersDTO>();
        }
    }
}