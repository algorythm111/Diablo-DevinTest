using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using EM.Utilities.Extensions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<PeerGroupProfileDTO, PeerGroupProfile>();
        }
    }
}