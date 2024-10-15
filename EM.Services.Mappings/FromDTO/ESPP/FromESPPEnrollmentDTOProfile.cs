using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPEnrollmentDTO to ESPPEnrollment
    /// </summary>
    public class FromESPPEnrollmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEnrollmentDTO, ESPPEnrollment>()
                .ForMember(dest => dest.FractionRefund, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPlanPostPurchaseResidualHandling(x.FractionRefund)))
                .ForMember(dest => dest.OverlimitRefund, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPlanPostPurchaseResidualHandling(x.OverlimitRefund)))
                .ForMember(dest => dest.Status,
                    src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapESPPEnrollmentStatus(x.Status)));
        }
    }
}