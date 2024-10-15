using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// PeerGroupVolatilityDTO to PeerGroupVolatility
    /// </summary>
    public class FromPeerGroupVolatilityDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PeerGroupVolatilityDTO, PeerGroupVolatility>()
                .ForMember(dest => dest.Frequency, src => src.ResolveUsing(x => ReverseAccountingEnumMapping.MapVolatilityCalculationFrequency(x.Frequency))).IgnoreAllNonExisting();
        }
    }
}