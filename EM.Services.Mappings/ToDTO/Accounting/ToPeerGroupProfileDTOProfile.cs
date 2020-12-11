using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// PeerGroupProfile to PeerGroupProfileDTO
    /// </summary>
    public class ToPeerGroupProfileDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PeerGroupProfile, PeerGroupProfileDTO>();
        }
    }
}