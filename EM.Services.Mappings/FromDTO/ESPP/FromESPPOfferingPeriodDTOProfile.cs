using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPOfferingPeriodDTO to ESPPOfferingPeriod
    /// </summary>
    public class FromESPPOfferingPeriodDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPOfferingPeriodDTO, ESPPOfferingPeriod>()
                .ForMember(dest => dest.Status, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppOfferingPeriodStatus(x.Status)));
        }
    }
}