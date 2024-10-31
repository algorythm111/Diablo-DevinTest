using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Plans
{
    /// <summary>
    /// StockIncentivePlanDTO to StockIncentivePlan
    /// </summary>
    public class FromStockIncentivePlanDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<StockIncentivePlanDTO, StockIncentivePlan>()
                .ForMember(dest => dest.PricingModel, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapPricingModel(x.PricingModel)))
                .ForMember(dest => dest.PreAdoptionExpenseAllocation, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapExpenseAllocation(x.PreAdoptionExpenseAllocation)))
                .ForMember(dest => dest.PostAdoptionExpenseAllocationNonPerformanceAwards, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapExpenseAllocation(x.PostAdoptionExpenseAllocationNonPerformanceAwards)))
                .ForMember(dest => dest.PostAdoptionExpenseAllocationPerformanceAwards, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapExpenseAllocation(x.PostAdoptionExpenseAllocationPerformanceAwards)))
                .ForMember(dest => dest.GrantLifeModel, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapGrantLifeModel(x.GrantLifeModel)))
                .ForMember(dest => dest.StraightLineExpensingMethod, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapStraightLineExpensingMethod(x.StraightLineExpensingMethod)))
                .ForMember(dest => dest.GrantNumberLevel, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapGrantNumberLevel(x.GrantNumberLevel)))
                .ForMember(dest => dest.GrantNumberPrefixLevel, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapGrantNumberLevel(x.GrantNumberPrefixLevel)))
                .ForMember(dest => dest.GrantNumberSuffixLevel, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapGrantNumberLevel(x.GrantNumberSuffixLevel)))
                .ForMember(dest => dest.ComputeFairValueForPerformanceAwardsAsOf, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapExpenseStartType(x.ComputeFairValueForPerformanceAwardsAsOf)))
                .ForMember(dest => dest.AmortizeExpenseAsOf, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapExpenseStartType(x.AmortizeExpenseAsOf)))
                .ForMember(dest => dest.GrantDateMarketPriceType, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapGrantDateMarketPriceType(x.GrantDateMarketPriceType)))
                .ForMember(dest => dest.DefaultGrantActionSetup, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapGrantActionSetup(x.DefaultGrantActionSetup)))
                .ForMember(dest => dest.WhenToApplyDefaultRSTaxPaymentMethod, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapRSTaxPaymentMethodTiming(x.WhenToApplyDefaultRSTaxPaymentMethod)))
                .ForMember(dest => dest.PiuVestingType, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapPiuVestingMethod(x.PiuVestingType)))
                .ForMember(dest => dest.PiuDistributionMethod, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapPiuDistributionMethod(x.PiuDistributionMethod)))
                .ForMember(dest => dest.PiuCashDistAccountingType, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapPiuDistributionAccountingType(x.PiuCashDistAccountingType)))
                .ForMember(dest => dest.PiuCashDistAccountingMethod, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapPiuDistributionAccountingMethod(x.PiuCashDistAccountingMethod)))
                .ForMember(dest => dest.PiuStockDistAccountingType, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapPiuDistributionAccountingType(x.PiuStockDistAccountingType)))
                .ForMember(dest => dest.PiuStockDistAccountingMethod, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapPiuDistributionAccountingMethod(x.PiuStockDistAccountingMethod)))
                .Ignore(dest => dest.LinkedAwardTypes)
                .IgnoreAllNonExisting();
        }
    }
}