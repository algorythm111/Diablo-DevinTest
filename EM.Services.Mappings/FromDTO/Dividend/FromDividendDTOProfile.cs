using AutoMapper;
using EM.DTO.Dividend;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Services.Mappings.FromDTO.Plans;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Dividend
{
    /// <summary>
    /// DividendDTO to Dividend
    /// </summary>
    public class FromDividendDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DividendDTO, BusinessLogic.Dividends.Dividend>()
                .ForMember(dest => dest.RestrictedStockTypeCode, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapNullableAwardType(x.RestrictedStockTypeCode)))
                .ForMember(dest => dest.PaymentMethod, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapDividendEquivalentType(x.PaymentMethod)))
                .ForMember(dest => dest.DividendOrDividendEquivalent, src => src.ResolveUsing(x => ReverseDividendEnumMapping.MapDividendOrDividendEquivalent(x.DividendOrDividendEquivalent)))
                .ForMember(dest => dest.AppliesTo, src => src.ResolveUsing(x => ReverseDividendEnumMapping.MapDividendAppliesTo(x.AppliesTo)))
                .ForMember(dest => dest.CalculationMethod, src => src.ResolveUsing(x => ReverseDividendEnumMapping.MapCalculationMethod(x.CalculationMethod)))
                .ForMember(dest => dest.CalculationPrice, src => src.ResolveUsing(x => ReverseDividendEnumMapping.MapCalculationPrice(x.CalculationPrice)))
                .ForMember(dest => dest.DividendRoundingRule, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapRoundingRule(x.DividendRoundingRule)))


                .IgnoreAllNonExisting();

        }
    }
}