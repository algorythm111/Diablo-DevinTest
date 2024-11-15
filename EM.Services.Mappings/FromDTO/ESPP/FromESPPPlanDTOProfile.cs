using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPPlanDTO to ESPPPlan
    /// </summary>
    public class FromESPPPlanDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPlanDTO, ESPPPlan>()
                .ForMember(dest => dest.BlackScholesCalcType,src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppBlackScholesCalcType(x.BlackScholesCalcType)))
                .ForMember(dest => dest.EsppPurchasePriceBasis, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPurchasePriceBasis(x.EsppPurchasePriceBasis)))
                .ForMember(dest => dest.ESPPPlanGrantDateDefiniton, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPlanGrantDateDefinition(x.ESPPPlanGrantDateDefiniton)))
                .ForMember(dest => dest.FractionRefund, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPlanPostPurchaseResidualHandling(x.FractionRefund)))
                .ForMember(dest => dest.OverlimitRefund, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPlanPostPurchaseResidualHandling(x.OverlimitRefund)))
                .ForMember(dest => dest.MidcycleDecreases, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPlanMidCycleDecrease(x.MidcycleDecreases)))
                .ForMember(dest => dest.MidcycleIncreases, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPlanMidCycleIncrease(x.MidcycleIncreases)))
                .ForMember(dest => dest.MidcycleChanges, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapESPPMidCycleChange(x.MidcycleChanges)))
                .ForMember(dest => dest.AccountingChoice, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPlanAccounting(x.AccountingChoice)))
                .IgnoreAllNonExisting();
        }
    }
}
