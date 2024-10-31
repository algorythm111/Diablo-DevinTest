using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Plans
{
    /// <summary>
    /// ReserveSharesParameterDTO to ReserveSharesParameter
    /// </summary>
    public class FromReserveSharesParameterDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReserveSharesParameterDTO, ReserveSharesParameter>()
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)))
                .ForMember(dest => dest.RoundingRule, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapRoundingRule(x.RoundingRule)))
                .IgnoreAllNonExisting();
        }
    }
}