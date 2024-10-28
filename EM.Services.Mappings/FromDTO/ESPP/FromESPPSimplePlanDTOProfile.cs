using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPVolatilityRateDTO to ESPPVolatilityRate
    /// </summary>
    public class FromESPPSimplePlanDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPSimplePlanDTO, ESPPSimplePlan>()
                .ForMember(dest => dest.EsppPurchasePriceBasis, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPurchasePriceBasis(x.EsppPurchasePriceBasis)))
                .ForMember(dest => dest.FractionRefund, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPlanPostPurchaseResidualHandling(x.FractionRefund)))
                .ForMember(dest => dest.OverlimitRefund, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPlanPostPurchaseResidualHandling(x.OverlimitRefund)))
                .IgnoreAllNonExisting();
        }
    }
}