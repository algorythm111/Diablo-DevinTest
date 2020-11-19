using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// PricingTermExpectedLifeDTO to PricingTermExpectedLife
    /// </summary>
    public class FromPricingTermExpectedLifeDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PricingTermExpectedLifeDTO, PricingTermExpectedLife>().IgnoreAllNonExisting();
        }
    }
}