using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using EM.Services.Mappings.FromDTO.Plans;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Taxes
{
    /// <summary>
    /// TaxItemDTO to TaxItem
    /// </summary>
    public class FromTaxItemDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TaxItemDTO, TaxItem>()
                .ForMember(dest => dest.RoundingRule,
                    src =>
                    {
                        src.ResolveUsing(x => ReversePlanEnumMapping.MapRoundingRule(x.RoundingRule));
                        src.Condition(x => !string.IsNullOrEmpty(x.RoundingRule));
                    })
                .ForMember(dest => dest.ApplyTo,
                    src =>
                    {
                        src.ResolveUsing(x => ReverseTaxEnumMapping.MapTaxAddressApplication(x.ApplyTo));
                        src.Condition(x => !string.IsNullOrEmpty(x.ApplyTo));
                    })
                    .IgnoreAllNonExisting();
        }
    }
}