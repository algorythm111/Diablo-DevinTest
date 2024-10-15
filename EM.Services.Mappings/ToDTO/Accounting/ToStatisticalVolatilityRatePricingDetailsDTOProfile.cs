using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// StatisticalVolatilityRatePricingDetails TO StatisticalVolatilityRatePricingDetailsDTO
    /// </summary>
    public class ToStatisticalVolatilityRatePricingDetailsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<StatisticalVolatilityRatePricingDetails, StatisticalVolatilityRatePricingDetailsDTO>();
        }
    }
}