using AutoMapper;
using EM.DTO.Securities;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Securities
{
    /// <summary>
    /// SecurityDTO to Security
    /// </summary>
    public class FromSecurityDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SecurityDTO, BusinessLogic.Securities.Security>()
                .ForMember(dest => dest.DividendsAccrualFrequency,
                    src => src.ResolveUsing(x => x.DividendsAccrualFrequency.ToDividendsAccrualFrequencyType()))
                .ForMember(dest => dest.DividendsPaidConvertible,
                    src => src.ResolveUsing(x => x.DividendsPaidConvertible.ToDividendsPaidUponType()))
                .ForMember(dest => dest.SecurityType, src => src.ResolveUsing(x => ReverseSecurityEnumMapping.MapSecurityType(x.SecurityType)))
                .ForMember(dest => dest.GeneralBasis, src => src.ResolveUsing(x => ReverseSecurityEnumMapping.MapGeneralBasis(x.GeneralBasis)))
                .ForMember(dest => dest.ParticipationCapBasis, src => src.ResolveUsing(x => ReverseSecurityEnumMapping.MapParticipationCapBasis(x.ParticipationCapBasis)))
                .ForMember(dest => dest.DividendPayout, src => src.ResolveUsing(x => ReverseSecurityEnumMapping.MapDividendPayout(x.DividendPayout)))
                .ForMember(dest => dest.DividendAccuralDays, src => src.ResolveUsing(x => ReverseSecurityEnumMapping.MapAccrualDaysType(x.DividendAccuralDays)))
                .ForMember(dest => dest.DividendsPaidIn, src => src.ResolveUsing(x => ReverseSecurityEnumMapping.MapDividendsPaidIn(x.DividendsPaidIn)))
                .IgnoreAllNonExisting();
        }
    }
}