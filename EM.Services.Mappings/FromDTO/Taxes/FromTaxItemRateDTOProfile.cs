using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Taxes
{
    /// <summary>
    /// TaxItemRateDTO to TaxItem
    /// </summary>
    public class FromTaxItemRateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TaxItemRateDTO, TaxItemRate>()
                .ForMember(dest => dest.RateOrAmountCode,
                    src => src.ResolveUsing(x => ReverseTaxEnumMapping.MapTaxItemType(x.RateOrAmountCode)))
                    .IgnoreAllNonExisting();
        }
    }
}