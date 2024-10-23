using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// DividendEquivalentConfigurationDTO to DividendEquivalentConfiguration
    /// </summary>
    public class FromDividendEquivalentConfigurationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DividendEquivalentConfigurationDTO, DividendEquivalentConfiguration>()
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)))
                .ForMember(dest => dest.DividendEquivalentType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapDividendEquivalentType(x.DividendEquivalentType)))
                .ForMember(dest => dest.DividendEquivalentVestingMethod, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapDividendEquivalentVestingMethod(x.DividendEquivalentVestingMethod)));
        }
    }
}