using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using Datadog.Trace.Annotations;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<StockIncentivePlan, StockIncentivePlanDTO>();
        }
    }
}