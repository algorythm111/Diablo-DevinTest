using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// PeerGroupCalcTickerDTO to PeerGroupCalcTicker
    /// </summary>
    public class FromPeerGroupCalcTickerDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PeerGroupCalcTickerDTO, PeerGroupCalcTicker>().IgnoreAllNonExisting();
        }
    }
}