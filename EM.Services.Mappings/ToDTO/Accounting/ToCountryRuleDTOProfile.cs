using System.Collections.Generic;
using AutoMapper;
using EM.BusinessLogic.Accounting.RechargeDetails;
using EM.DTO.Accounting.RechargeDetails;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// CountryRule to CountryRuleDTO
    /// </summary>
    public class ToCountryRuleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<CountryRule, CountryRuleDTO>();
        }
    }
}