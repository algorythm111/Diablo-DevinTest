using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPElectionDTO to ESPPElection
    /// </summary>
    public class FromESPPElectionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPElectionDTO, ESPPElection>().ForMember(dest => dest.EsppContributionStatus,
                src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapESPPElectionStatus(x.EsppContributionStatus)))
                .ForMember(x => x.ElectionTypes, opt => opt.Ignore()).ForMember(x => x.ElectionSource, opt => opt.Ignore());
        }
    }
}