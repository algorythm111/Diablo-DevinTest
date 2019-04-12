using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// PricingTermExpectedLife to PricingTermExpectedLifeDTO
    /// </summary>
    public class ToPricingTermExpectedLifeDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PricingTermExpectedLife, PricingTermExpectedLifeDTO>();
        }
    }
}