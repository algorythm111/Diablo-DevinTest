using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessPiuAwardFiltersDTO, ProcessPiuAwardFilters>();
        }
    }
}