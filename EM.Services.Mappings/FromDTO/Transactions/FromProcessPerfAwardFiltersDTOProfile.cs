using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// ProcessPerfAwardFiltersDTO to ProcessPerfAwardFilters
    /// </summary>
    public class FromProcessPerfAwardFiltersDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessPerfAwardFiltersDTO, ProcessPerfAwardFilters>();
        }
    }
}