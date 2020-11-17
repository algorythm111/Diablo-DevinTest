using AutoMapper;
using EM.DTO.Securities;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// Security to SecurityDTO
    /// </summary>
    public class ToSecurityDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BusinessLogic.Securities.Security, SecurityDTO>()
                .ForMember(dest => dest.DividendsAccrualFrequency,
                    src => src.ResolveUsing(security => security.DividendsAccrualFrequency.GetDescription()))
                .ForMember(dest => dest.DividendsPaidConvertible,
                    src => src.ResolveUsing(security => security.DividendsPaidConvertible.GetDescription()))
                .ForMember(dest => dest.ParticipationCapBasis,
                    src => src.ResolveUsing(security => security.ParticipationCapBasis.HasValue ? security.ParticipationCapBasis.GetDescription() : null))
                .ForMember(dest => dest.DividendPayout,
                    src => src.ResolveUsing(security => security.DividendPayout.HasValue ? security.DividendPayout.GetDescription() : null))
                .ForMember(dest => dest.DividendAccuralDays,
                    src => src.ResolveUsing(security => security.DividendAccuralDays.HasValue ? security.DividendAccuralDays.GetDescription() : null))
                .ForMember(dest => dest.DividendsPaidIn,
                    src => src.ResolveUsing(security => security.DividendsPaidIn.HasValue ? security.DividendsPaidIn.GetDescription() : null));
        }
    }
}