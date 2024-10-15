using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPEligibilityDTO to ESPPEligibility
    /// </summary>
    public class FromESPPEligibilityDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEligibilityDTO, ESPPEligibility>()
                .ForMember(dest => dest.EligibilityStatus,
                    src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapESPPEligibilityStatus(x.EligibilityStatus)))
                .ForMember(dest => dest.RelationshiptoCompanyCode,
                    src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapESPPEligibilityRelationshiptoCompany(x.RelationshiptoCompanyCode)))
                .ForMember(dest => dest.ExerciseTaxTreatment,
                    src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapESPPEligibilityExerciseTax(x.ExerciseTaxTreatment)))
                    ;
        }
    }
}