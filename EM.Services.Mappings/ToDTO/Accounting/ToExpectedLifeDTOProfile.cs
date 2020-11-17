using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using NewRelic.Api.Agent;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PricingTermExpectedLife, PricingTermExpectedLifeDTO>();
        }
    }
}