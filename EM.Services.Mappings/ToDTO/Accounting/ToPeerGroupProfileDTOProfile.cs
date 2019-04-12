using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<PeerGroupProfile, PeerGroupProfileDTO>();
        }
    }
}