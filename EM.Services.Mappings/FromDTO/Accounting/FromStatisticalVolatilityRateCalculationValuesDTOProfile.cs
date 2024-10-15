using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// StatisticalVolatilityRateCalculationValuesDTO to StatisticalVolatilityRateCalculationValues
    /// </summary>
    public class FromStatisticalVolatilityRateCalculationValuesDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<StatisticalVolatilityRateCalculationValuesDTO, StatisticalVolatilityRateCalculationValues>().IgnoreAllNonExisting();
        }
    }
}