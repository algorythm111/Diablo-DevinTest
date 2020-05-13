using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using EM.Services.Mappings.FromDTO.Awards;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessPerfAwardFiltersDTO, ProcessPerfAwardFilters>();
        }
    }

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