using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;
using EM.Services.Helpers;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// AwardFairValueOverride to AwardFairValueOverrideDTO
    /// </summary>
    public class ToAwardFairValueOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AwardFairValueOverride, AwardFairValueOverrideDTO>()
                .ForMember(dest => dest.AccountingStandard, opt =>
                    opt.MapFrom(src => MappingResolver.MapAccountingStandardCharToString(src.AccountingStandard)));
        }
    }
}