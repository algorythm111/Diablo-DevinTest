using AutoMapper;
using EM.BusinessLogic.Accounting.RechargeDetails;
using EM.DTO.Accounting.RechargeDetails;
using Datadog.Trace.Annotations;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CountryRule, CountryRuleDTO>();
        }
    }
}