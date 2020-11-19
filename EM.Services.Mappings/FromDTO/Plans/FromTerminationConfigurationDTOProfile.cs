using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Plans
{
    /// <summary>
    /// TerminationConfigurationDTO to TerminationConfiguration
    /// </summary>
    public class FromTerminationConfigurationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationConfigurationDTO, TerminationConfiguration>()
                .ForMember(dest => dest.TerminationType, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapTerminationType(x.TerminationType)))
                .ForMember(dest => dest.TerminationAction, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapTerminationAction(x.TerminationAction)))
                .ForMember(dest => dest.TerminationExercisePeriod, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapTerminationExercisePeriod(x.TerminationExercisePeriod)));
        }
    }
}