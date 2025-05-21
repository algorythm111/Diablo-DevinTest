using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;

namespace EM.Services.Mappings.FromDTO.Plans
{
    /// <summary>
    /// PlanRetirementEligibilitySettingDTO to PlanRetirementEligibilitySetting
    /// </summary>
    public class FromPlanRetirementEligibilitySettingDTO : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PlanRetirementEligibilitySettingDTO, PlanRetirementEligibilitySetting>()
                .ForMember(dest => dest.ProrationType, opt =>
                {
                    opt.PreCondition(src => !string.IsNullOrWhiteSpace(src.ProrationType));
                    opt.MapFrom(src => ReversePlanEnumMapping.MapProrationType(src.ProrationType));
                })
                .ForMember(dest => dest.TranchesProRate, opt =>
                {
                    opt.MapFrom(src => src.TranchesProRate.ToUpper().Equals("PRORATED")
                        ? ReversePlanEnumMapping.MapTranchesProRate(src.TranchesProRateType)
                        : ReversePlanEnumMapping.MapTranchesProRate(src.TranchesProRate));
                });
        }
    }
}
