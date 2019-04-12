using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// PeerGroupVolatility to PeerGroupVolatilityDTO
    /// </summary>
    public class ToPeerGroupVolatilityDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PeerGroupVolatility, PeerGroupVolatilityDTO>();
        }
    }
}