using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<StatisticalVolatilityRatePricingDetails, StatisticalVolatilityRatePricingDetailsDTO>();
        }
    }
}