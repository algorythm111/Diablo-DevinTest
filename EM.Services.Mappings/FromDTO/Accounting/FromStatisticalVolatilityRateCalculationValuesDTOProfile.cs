using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using EM.Utilities.Extensions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<StatisticalVolatilityRateCalculationValuesDTO, StatisticalVolatilityRateCalculationValues>().IgnoreAllNonExisting();
        }
    }
}