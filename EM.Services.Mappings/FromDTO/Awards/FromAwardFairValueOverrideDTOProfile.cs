using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;
using EM.Services.Helpers;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// AwardFairValueOverrideDTO to AwardFairValueOverride
    /// </summary>
    public class FromAwardFairValueOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AwardFairValueOverrideDTO, AwardFairValueOverride>()
                .ForMember(dest => dest.AccountingStandard, opt =>
                    opt.MapFrom(src => MappingResolver.MapAccountingStandardToChar(src.AccountingStandard)));
        }
    }
}