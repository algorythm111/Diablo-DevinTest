using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;
using EM.Services.Helpers;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// OptionFairValueOverrideDTO to OptionFairValueOverride
    /// </summary>
    public class FromOptionFairValueOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<OptionFairValueOverrideDTO, OptionFairValueOverride>()
                .ForMember(dest => dest.AccountingStandard, opt =>
                    opt.MapFrom(src => MappingResolver.MapAccountingStandardToChar(src.AccountingStandard)));
        }
    }
}