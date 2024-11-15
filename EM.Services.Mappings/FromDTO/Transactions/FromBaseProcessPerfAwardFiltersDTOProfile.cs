using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// BaseProcessPerfAwardFiltersDTO to BaseProcessPerfAwardFilters
    /// </summary>
    public class FromBaseProcessPerfAwardFiltersDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BaseProcessPerfAwardFiltersDTO, BaseProcessPerfAwardFilters>();
        }
    }
}