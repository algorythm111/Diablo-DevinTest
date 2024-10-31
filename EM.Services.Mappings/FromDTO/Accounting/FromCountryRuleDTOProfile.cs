using AutoMapper;
using EM.BusinessLogic.Accounting.RechargeDetails;
using EM.DTO.Accounting.RechargeDetails;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// CountryRuleDTO to CountryRule
    /// </summary>
    public class FromCountryRuleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CountryRuleDTO, CountryRule>();
        }
    }
}