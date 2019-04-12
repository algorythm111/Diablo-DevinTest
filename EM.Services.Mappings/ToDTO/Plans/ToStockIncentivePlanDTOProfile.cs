using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;

namespace EM.Services.Mappings.ToDTO.Plans
{
    /// <summary>
    /// StockIncentivePlan to StockIncentivePlanDTO
    /// </summary>
    public class ToStockIncentivePlanDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<StockIncentivePlan, StockIncentivePlanDTO>();
        }
    }
}