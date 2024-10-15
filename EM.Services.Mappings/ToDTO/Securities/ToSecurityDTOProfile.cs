using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// <see cref="Security"/> to <see cref="SecurityDTO"/>
    /// </summary>
    public class ToSecurityDTOProfile : Profile
    {
        /// <summary>
        /// AutoMapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<Security, SecurityDTO>()
                .ForMember(dest => dest.DividendsAccrualFrequency,
                    src => src.ResolveUsing(security => security.DividendsAccrualFrequency.GetDescription()))
                .ForMember(dest => dest.DividendsPaidConvertible,
                    src => src.ResolveUsing(security => security.DividendsPaidConvertible.GetDescription()))
                .ForMember(dest => dest.ParticipationCapBasis,
                    src => src.ResolveUsing(security => security.ParticipationCapBasis.HasValue ? security.ParticipationCapBasis.GetDescription() : null))
                .ForMember(dest => dest.DividendPayout,
                    src => src.ResolveUsing(security => security.DividendPayout.HasValue ? security.DividendPayout.GetDescription() : null))
                .ForMember(dest => dest.DividendAccrualDays,
                    src => src.ResolveUsing(security => security.DividendAccrualDays.HasValue ? security.DividendAccrualDays.GetDescription() : null))
                .ForMember(dest => dest.DividendsPaidIn,
                    src => src.ResolveUsing(security => security.DividendsPaidIn.HasValue ? security.DividendsPaidIn.GetDescription() : null))
                .ForMember(dest => dest.DividendPaymentPriceCalc,
                    src => src.ResolveUsing(security => security.DividendPaymentPriceCalc.HasValue ? security.DividendPaymentPriceCalc.GetDescription() : null))
                .ForMember(dest => dest.LiquidationRightsPreference,
                    src => src.ResolveUsing(security => security.LiquidationRightsPreference.HasValue ? security.LiquidationRightsPreference.GetDescription() : null));
        }
    }
}