using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using EM.Utilities.Extensions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<PricingTermExpectedLifeDTO, PricingTermExpectedLife>().IgnoreAllNonExisting();
        }
    }
}