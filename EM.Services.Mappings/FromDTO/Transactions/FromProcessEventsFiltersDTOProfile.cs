using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// ProcessEventsFiltersDTO to ProcessEventsFilters
    /// </summary>
    public class FromProcessEventsFiltersDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configurationProcessEventsFilters
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessEventsFiltersDTO, ProcessEventsFilters>();
        }
    }
}