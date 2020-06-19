using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<BaseProcessPerfAwardFiltersDTO, BaseProcessPerfAwardFilters>();
        }
    }
}