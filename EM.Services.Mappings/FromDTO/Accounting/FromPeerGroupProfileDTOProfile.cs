using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// From PeerGroupProfileDTO to PeerGroupProfile
    /// </summary>
    public class FromPeerGroupProfileDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PeerGroupProfileDTO, PeerGroupProfile>();
        }
    }
}