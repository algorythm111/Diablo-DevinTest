using AutoMapper;
using EM.DTO.Dividend;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Dividend
{
    /// <summary>
    /// DividendEquivalentDTO to DividendEquivalent
    /// </summary>
    public class FromDEUDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DEUDTO, BusinessLogic.Dividends.DEU>()
                .ForMember(dest => dest.GrantType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapNullableAwardType(x.GrantType)))
                .ForMember(dest => dest.PaymentMethod, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapDividendEquivalentType(x.PaymentMethod)))
                .ForMember(dest => dest.DividendOrDividendEquivalent, src => src.ResolveUsing(x => ReverseDividendEnumMapping.MapDividendOrDividendEquivalent(x.DividendOrDividendEquivalent)))
                .IgnoreAllNonExisting();
        }
    }
}