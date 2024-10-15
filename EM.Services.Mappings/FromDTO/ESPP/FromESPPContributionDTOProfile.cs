using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPContributionDTO to ESPPContribution
    /// </summary>
    public class FromESPPContributionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPContributionDTO, ESPPContribution>()
                .ForMember(dest => dest.EsppContributionType,
                    src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapESPPContributionType(x.EsppContributionType)))
                .ForMember(dest => dest.TransactionType,
                    src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapESPPEmployeeTransactionType(x.TransactionType))); 
        }
    }
}