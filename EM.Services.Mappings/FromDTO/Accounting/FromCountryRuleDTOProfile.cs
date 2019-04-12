using AutoMapper;
using EM.BusinessLogic.Accounting.RechargeDetails;
using EM.DTO.Accounting.RechargeDetails;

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
        protected override void Configure()
        {
            Mapper.CreateMap<CountryRuleDTO, CountryRule>();
        }
    }
}