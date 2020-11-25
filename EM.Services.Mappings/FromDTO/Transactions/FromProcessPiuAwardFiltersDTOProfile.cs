using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// ProcessPiuAwardFiltersDTO to ProcessPiuAwardFilters
    /// </summary>
    public class FromProcessPiuAwardFiltersDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessPiuAwardFiltersDTO, ProcessPiuAwardFilters>();
        }
    }
}